using System;
using System.IO;

namespace Anthropic.Tests.Credentials;

internal static class OwnerOnlyFile
{
    /// <summary>
    /// Writes a file that the SDK accepts as a config or credentials file, whatever the umask is.
    /// </summary>
    internal static void Write(string path, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
#if NET
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        }
#endif
    }
}
