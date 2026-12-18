using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core.SecureFileSystem;

namespace Anthropic.Credentials;

/// <summary>
/// Reads a JWT identity token from a file on each call.
/// The file is re-read every time to support token rotation by the platform.
/// </summary>
public sealed class FileIdentityTokenProvider : IIdentityTokenProvider
{
    private readonly string _filePath;

    public FileIdentityTokenProvider(string filePath)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
    }

    public async Task<string> GetIdentityTokenAsync(CancellationToken cancellationToken = default)
    {
        byte[]? bytes;
        try
        {
            bytes = await SecureFs
                .ReadUncheckedFileAsync(TrustedPath.Trust(_filePath))
                .ConfigureAwait(false);
        }
        catch (SecureFsException ex)
        {
            throw SecurityHelpers.ReadFailure("identity token file", ex);
        }
        if (bytes == null)
        {
            throw new FileNotFoundException(
                $"Identity token file not found: {_filePath}",
                _filePath
            );
        }

        return SecurityHelpers.Decode(bytes).Trim();
    }
}
