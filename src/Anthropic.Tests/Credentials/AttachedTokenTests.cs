using System.Net.Http;
using Anthropic.Credentials;

namespace Anthropic.Tests.Credentials;

public class AttachedTokenTests
{
    [Fact]
    public void Take_ReturnsTheTokenThatWasSet()
    {
        using var request = new HttpRequestMessage();
        AttachedToken.Set(request, "token-1");

        var token = AttachedToken.Take(request);

        Assert.Equal("token-1", token);
    }

    [Fact]
    public void Take_LeavesNothingOnTheRequest()
    {
        using var request = new HttpRequestMessage();
        AttachedToken.Set(request, "token-1");

        AttachedToken.Take(request);

#if NET
        Assert.Empty(request.Options);
#else
        Assert.Empty(request.Properties);
#endif
        Assert.Null(AttachedToken.Take(request));
    }

    [Fact]
    public void Take_NothingSet_ReturnsNull()
    {
        using var request = new HttpRequestMessage();

        var token = AttachedToken.Take(request);

        Assert.Null(token);
    }
}
