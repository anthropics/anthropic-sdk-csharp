using System;
using Anthropic.Core.SecureFileSystem;

namespace Anthropic.Credentials;

internal static class ConfigPaths
{
    internal static TrustedPath GetConfigDirectory()
    {
        if (TrustedPath.FromEnv(CredentialsConstants.EnvConfigDir) is { } configDir)
        {
            return configDir;
        }

#if NET
        if (OperatingSystem.IsWindows())
#else
        if (Environment.OSVersion.Platform == PlatformID.Win32NT)
#endif
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return TrustedPath.Trust(appData).Child("Anthropic");
        }

        // Linux/macOS: use XDG_CONFIG_HOME or ~/.config
        try
        {
            var config =
                TrustedPath.FromEnv("XDG_CONFIG_HOME") ?? TrustedPath.Home().Child(".config");
            return config.Child("anthropic");
        }
        catch (SecureFsException ex)
        {
            throw new WorkloadIdentityException(
                $"Failed to find the config directory: {ex.Message}",
                ex
            );
        }
    }

    internal static string GetActiveProfile()
    {
        var envProfile = Environment.GetEnvironmentVariable(CredentialsConstants.EnvProfile);
        if (!string.IsNullOrEmpty(envProfile))
        {
            return envProfile;
        }

        return
            ReadConfigFile(GetConfigDirectory().Child("active_config"))?.Trim()
                is { Length: > 0 } profile
            ? profile
            : "default";
    }

    internal static TrustedPath GetConfigFilePath(string profile) =>
        GetProfileFilePath("configs", profile);

    internal static TrustedPath GetCredentialsFilePath(string profile) =>
        GetProfileFilePath("credentials", profile);

    /// <summary>The text of the file, or <c>null</c> if there is none.</summary>
    internal static string? ReadConfigFile(TrustedPath path)
    {
        try
        {
            return SecureFs.ReadConfigFile(path) is { } bytes
                ? SecurityHelpers.Decode(bytes)
                : null;
        }
        catch (SecureFsException ex) when (ex.Errno == "EACCES" && !CanReach(path))
        {
            return null;
        }
        catch (SecureFsException ex)
        {
            throw new WorkloadIdentityException($"Failed to read config file: {ex.Message}", ex);
        }
    }

    private static TrustedPath GetProfileFilePath(string directory, string profile)
    {
        if (profile.Length == 0)
        {
            throw new ArgumentException("Profile name cannot be empty.", nameof(profile));
        }

        var parent = GetConfigDirectory().Child(directory);
        try
        {
            return parent.Child(profile + ".json");
        }
        catch (SecureFsException ex)
        {
            throw new ArgumentException(
                "Profile name contains invalid characters.",
                nameof(profile),
                ex
            );
        }
    }

    /// <summary>
    /// Whether every directory on the way to a file can be entered. Then a path below the file is
    /// not found. Otherwise access to that path is denied too.
    /// </summary>
    private static bool CanReach(TrustedPath file)
    {
        try
        {
            return SecureFs.ReadConfigFile(file.Child("_")) == null;
        }
        catch (SecureFsException)
        {
            return false;
        }
    }
}
