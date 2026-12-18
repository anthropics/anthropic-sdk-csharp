using System;
using System.Collections.Generic;
using System.IO;
using Anthropic.Credentials;

namespace Anthropic.Tests.Credentials;

[Collection("EnvVarMutating")]
public class ConfigPathsTests : IDisposable
{
    private readonly Dictionary<string, string?> _originalEnvVars = [];

    private void SetEnv(string name, string? value)
    {
        if (!_originalEnvVars.ContainsKey(name))
        {
            _originalEnvVars[name] = Environment.GetEnvironmentVariable(name);
        }
        Environment.SetEnvironmentVariable(name, value);
    }

    public void Dispose()
    {
        foreach (var kvp in _originalEnvVars)
        {
            Environment.SetEnvironmentVariable(kvp.Key, kvp.Value);
        }
        GC.SuppressFinalize(this);
    }

    [Fact]
    public void GetConfigDirectory_RespectsEnvOverride()
    {
        SetEnv("ANTHROPIC_CONFIG_DIR", "/custom/config");

        var dir = ConfigPaths.GetConfigDirectory();
        Assert.Equal(Path.GetFullPath("/custom/config"), dir.Value);
    }

    [Fact]
    public void GetConfigDirectory_FallsBackToDefault()
    {
        SetEnv("ANTHROPIC_CONFIG_DIR", null);

        var dir = ConfigPaths.GetConfigDirectory().Value;
        Assert.NotEmpty(dir);
        Assert.Contains("anthropic", dir, StringComparison.OrdinalIgnoreCase);
    }

#if NET
    [Fact]
    public void GetConfigDirectory_ThrowsWithoutHomeDirectory()
    {
        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS())
        {
            return;
        }

        SetEnv("ANTHROPIC_CONFIG_DIR", null);
        SetEnv("XDG_CONFIG_HOME", null);
        SetEnv("HOME", "relative");

        Assert.Throws<WorkloadIdentityException>(() => ConfigPaths.GetConfigDirectory());
    }
#endif

    [Fact]
    public void GetActiveProfile_RespectsEnvOverride()
    {
        SetEnv("ANTHROPIC_PROFILE", "my-profile");

        var profile = ConfigPaths.GetActiveProfile();
        Assert.Equal("my-profile", profile);
    }

    [Fact]
    public void GetActiveProfile_DefaultsToDefault()
    {
        SetEnv("ANTHROPIC_PROFILE", null);
        // Ensure no active_config file would be found
        SetEnv("ANTHROPIC_CONFIG_DIR", "/nonexistent/path");

        var profile = ConfigPaths.GetActiveProfile();
        Assert.Equal("default", profile);
    }

    [Theory]
    [InlineData("myprofile")]
    [InlineData(".my..profile")]
    public void GetConfigFilePath_ReturnsCorrectPath(string profile)
    {
        SetEnv("ANTHROPIC_CONFIG_DIR", "/custom/config");

        var path = ConfigPaths.GetConfigFilePath(profile).Value;
        Assert.EndsWith(Path.Combine("configs", profile + ".json"), path);
        Assert.StartsWith(Path.GetFullPath("/custom/config"), path);
    }

    [Fact]
    public void GetCredentialsFilePath_ReturnsCorrectPath()
    {
        SetEnv("ANTHROPIC_CONFIG_DIR", "/custom/config");

        var path = ConfigPaths.GetCredentialsFilePath("myprofile").Value;
        Assert.EndsWith(Path.Combine("credentials", "myprofile.json"), path);
        Assert.StartsWith(Path.GetFullPath("/custom/config"), path);
    }

    [Theory]
    [InlineData("")]
    [InlineData("../escape")]
    public void GetConfigFilePath_RejectsInvalidProfileName(string profile)
    {
        Assert.Throws<ArgumentException>(
            nameof(profile),
            () => ConfigPaths.GetConfigFilePath(profile)
        );
    }
}
