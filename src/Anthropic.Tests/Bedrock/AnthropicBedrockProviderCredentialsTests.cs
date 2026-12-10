using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Amazon.Runtime;
using Anthropic.Bedrock;
using Anthropic.Exceptions;
using Anthropic.Models.Messages;

namespace Anthropic.Tests.Bedrock;

public sealed class AnthropicBedrockProviderCredentialsTests
{
    private readonly StubProvider _provider = new();
    private readonly AnthropicBedrockProviderCredentials _credentials;

    public AnthropicBedrockProviderCredentialsTests()
    {
        _credentials = new(_provider, "us-east-1");
    }

    [Fact]
    public async Task Apply_ProviderThrows_ThrowsAnthropicException()
    {
        var failure = new AmazonClientException("The SSO session has expired.");
        _provider.Next = () => throw failure;

        var exception = await Assert.ThrowsAsync<AnthropicException>(() => Sign(_credentials, ""));

        Assert.Same(failure, exception.InnerException);
    }

    [Fact]
    public async Task Apply_ProviderThrows_MessageLeavesOutTheTextOfTheCause()
    {
        _provider.Next = () =>
            throw new AmazonClientException("The proxy http://user:password@proxy failed.");

        var exception = await Assert.ThrowsAsync<AnthropicException>(() => Sign(_credentials, ""));

        Assert.Contains(nameof(AmazonClientException), exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("password", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Apply_ProviderReturnsNoKeys_ThrowsAnthropicException()
    {
        _provider.Next = () => Task.FromResult<ImmutableCredentials>(null!);

        await Assert.ThrowsAsync<AnthropicException>(() => Sign(_credentials, ""));
    }

    [Fact]
    public async Task Apply_DuringACallToTheProvider_WaitsForThatCall()
    {
        var keys = new TaskCompletionSource<ImmutableCredentials>();
        var calls = 0;
        _provider.Next = () =>
        {
            Interlocked.Increment(ref calls);
            return keys.Task;
        };

        var requests = Task.WhenAll(
            Sign(_credentials, "first-secret"),
            Sign(_credentials, "first-secret")
        );
        keys.SetResult(await Keys("first"));
        await requests;

        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task Apply_AfterACallToTheProvider_CallsItAgain()
    {
        using var first = await Sign(_credentials, "first-secret");

        _provider.Next = () => Keys("second");
        using var second = await Sign(_credentials, "second-secret");

        Assert.Equal(["second-token"], second.Headers.GetValues("x-amz-security-token"));
    }

    [Fact]
    public async Task Request_ProviderThrowsHttpRequestException_IsRetried()
    {
        var gateway = new SigV4VerifyingHandler("first-secret", "{}");
        var client = new AnthropicBedrockClient(_credentials)
        {
            HttpClient = new(gateway),
            MaxRetries = 1,
        };
        _provider.Next = () =>
        {
            _provider.Next = () => Keys("first");
            throw new HttpRequestException("Connection refused.");
        };

        await client.Messages.Create(Parameters, TestContext.Current.CancellationToken);

        Assert.Single(gateway.VerifiedRequestUris);
    }

    [Fact]
    public async Task Request_ProviderCannotConnect_ErrorNamesTheProvider()
    {
        var client = new AnthropicBedrockClient(_credentials)
        {
            HttpClient = new(new SigV4VerifyingHandler("first-secret", "{}")),
            MaxRetries = 0,
        };
        var failure = new HttpRequestException("The proxy http://user:password@proxy failed.");
        _provider.Next = () => throw failure;

        var exception = await Assert.ThrowsAsync<AnthropicIOException>(() =>
            client.Messages.Create(Parameters, TestContext.Current.CancellationToken)
        );

        Assert.Contains(nameof(StubProvider), exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("amazonaws.com", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("password", exception.Message, StringComparison.Ordinal);
        Assert.Same(failure, exception.InnerException);
    }

    [Fact]
    public Task Request_ProviderBlocksItsThread_CanBeCanceled() =>
        AssertCanBeCanceled(
            _credentials,
            (client, token) => client.Messages.Create(Parameters, token)
        );

    [Fact]
    public Task BetaAgentsRequest_ProviderBlocksItsThread_CanBeCanceled() =>
        AssertCanBeCanceled(_credentials, (client, token) => client.Beta.Agents.List(new(), token));

    [Fact]
    public Task RequestWithWrappedCredentials_ProviderBlocksItsThread_CanBeCanceled() =>
        AssertCanBeCanceled(
            new WrappedCredentials(_credentials),
            (client, token) => client.Messages.Create(Parameters, token)
        );

    private async Task AssertCanBeCanceled(
        IAnthropicBedrockCredentials credentials,
        Func<AnthropicBedrockClient, CancellationToken, Task> request
    )
    {
        var client = new AnthropicBedrockClient(credentials)
        {
            HttpClient = new(new SigV4VerifyingHandler("first-secret", "{}")),
        };
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(
            TestContext.Current.CancellationToken
        );
        using var testEnded = new ManualResetEventSlim();
        var providerReturned = false;
        _provider.Next = () =>
        {
            cancellation.CancelAfter(100);
            testEnded.Wait(5_000, TestContext.Current.CancellationToken);
            providerReturned = true;
            return Keys("first");
        };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            request(client, cancellation.Token)
        );

        Assert.False(providerReturned);
        testEnded.Set();
    }

    private static MessageCreateParams Parameters =>
        new()
        {
            MaxTokens = 1,
            Messages = [new UserMessageParam { Content = "Hello" }],
            Model = "anthropic.claude-3",
        };

    /// <summary>
    /// A request signed with the credentials, whose signature a stand-in for the AWS gateway has
    /// verified against the secret key.
    /// </summary>
    internal static async Task<HttpRequestMessage> Sign(
        IAnthropicBedrockCredentials credentials,
        string secretKey
    )
    {
        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://bedrock-runtime.us-east-1.amazonaws.com/model/anthropic.claude-3/invoke"
        )
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json"),
        };

        await credentials.Apply(request);

        using var gateway = new HttpMessageInvoker(new SigV4VerifyingHandler(secretKey, "{}"));
        using var response = await gateway.SendAsync(
            request,
            TestContext.Current.CancellationToken
        );
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return request;
    }

    internal static Task<ImmutableCredentials> Keys(string name) =>
        Task.FromResult(new ImmutableCredentials($"{name}-key", $"{name}-secret", $"{name}-token"));

    private sealed class WrappedCredentials(IAnthropicBedrockCredentials inner)
        : IAnthropicBedrockCredentials
    {
        public string Region => inner.Region;

        public Task Apply(HttpRequestMessage requestMessage) => inner.Apply(requestMessage);
    }

    internal sealed class StubProvider : AWSCredentials
    {
        public Func<Task<ImmutableCredentials>> Next { get; set; } = () => Keys("first");

        public override Task<ImmutableCredentials> GetCredentialsAsync() => Next();

        public override ImmutableCredentials GetCredentials() => throw new NotSupportedException();
    }
}
