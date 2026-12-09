using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Anthropic.Bedrock;
using Anthropic.Models.Messages;
using Anthropic.Tests.Helpers;
using Anthropic.Vertex;

namespace Anthropic.Tests;

/// <summary>
/// Checks the text that is sent in the request bodies that a platform client rewrites.
/// </summary>
public sealed class PlatformRequestBodyTest
{
    const string Text = "a+<é世";
    const string SigV4SecretKey = "test-secret-key";

    sealed class FakeVertexCredentials : IAnthropicVertexCredentials
    {
        public string Region => "us-east5";
        public string Project => "test-project";

        public ValueTask ApplyAsync(HttpRequestMessage requestMessage) => default;
    }

    /// <summary>Answers 403 unless the signature covers the request as sent.</summary>
    static WireRecordingHandler SigV4Wire() => new(new SigV4VerifyingHandler(SigV4SecretKey, "{}"));

    static Task<Message> Send(AnthropicClient client, string? userProfileID = null) =>
        client.Messages.Create(
            new()
            {
                MaxTokens = 16,
                Messages = [new UserMessageParam { Content = Text }],
                Model = "claude-test",
                UserProfileID = userProfileID,
            },
            TestContext.Current.CancellationToken
        );

    [Fact]
    public async Task Bedrock_SendsAndSignsTheTextUnescaped()
    {
        var wire = SigV4Wire();
        var credentials = new AnthropicBedrockPrivateKeyCredentials
        {
            Region = "us-east-1",
            ApiAccessKey = "AKIDEXAMPLE",
            ApiSecret = SigV4SecretKey,
        };

        await Send(new AnthropicBedrockClient(credentials) { HttpClient = new(wire) });

        Assert.Contains($"\"{Text}\"", wire.Requests.Single().Body);
    }

    [Fact]
    public async Task MantleWithUserProfile_SendsAndSignsTheTextUnescaped()
    {
        var wire = SigV4Wire();
        var client = new AnthropicBedrockMantleClient(
            new()
            {
                AwsAccessKey = "AKIDEXAMPLE",
                AwsSecretAccessKey = SigV4SecretKey,
                AwsRegion = "us-east-1",
                ClientOptions = new() { HttpClient = new(wire) },
            }
        );

        await Send(client, userProfileID: "uprof_test");

        Assert.Contains($"\"{Text}\"", wire.Requests.Single().Body);
    }

    [Fact]
    public async Task Vertex_SendsTheTextUnescaped()
    {
        var transport = new FakeTransport().EnqueueJson(200, "{}");

        await Send(
            new AnthropicVertexClient(new FakeVertexCredentials()) { HttpClient = new(transport) }
        );

        Assert.Contains($"\"{Text}\"", transport.RawBodies.Single());
    }
}
