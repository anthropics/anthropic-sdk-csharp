using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace Anthropic.Tests.Credentials;

/// <summary>
/// A response body whose connection drops before any of it arrives.
/// </summary>
internal sealed class DroppedContent : HttpContent
{
    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
        Task.FromException(new IOException("reset"));

    protected override bool TryComputeLength(out long length)
    {
        length = 0;
        return false;
    }
}
