using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Bedrock;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services;
using Anthropic.Services.Beta;
using static Anthropic.Tests.TestHelpers.ReflectionTripwire;
using MessageCreateParams = Anthropic.Models.Messages.MessageCreateParams;
using Status = Anthropic.Models.Beta.Bedrock.Sessions.Status;
using UserMessageParam = Anthropic.Models.Messages.UserMessageParam;

namespace Anthropic.Tests.Bedrock;

[Collection("EnvVarMutating")]
public class AnthropicBedrockClientTests : IDisposable
{
    const string BaseUrlVariable = "ANTHROPIC_BEDROCK_BASE_URL";

    const string SecretKey = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY";

    static readonly AnthropicBedrockPrivateKeyCredentials s_credentials = new()
    {
        ApiAccessKey = "AKIAIOSFODNN7EXAMPLE",
        ApiSecret = SecretKey,
        Region = "us-east-1",
    };

    static CancellationToken Ct => TestContext.Current.CancellationToken;

    readonly string? _origBaseUrl = Environment.GetEnvironmentVariable(BaseUrlVariable);

    public AnthropicBedrockClientTests()
    {
        Environment.SetEnvironmentVariable(BaseUrlVariable, null);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        Environment.SetEnvironmentVariable(BaseUrlVariable, _origBaseUrl);
    }

    /// <summary>
    /// Answers 403, which the client throws on, unless the signature covers the request as sent.
    /// </summary>
    static WireRecordingHandler SigV4Gateway(string successBody = "{}") =>
        new(new SigV4VerifyingHandler(SecretKey, successBody));

    // A resource that fails here needs a member on the interfaces of IBedrockBetaService.cs and on
    // their implementations in AnthropicBedrockClient.cs.
    [Theory]
    [InlineData(typeof(IBedrockService), typeof(IBedrockBetaService))]
    [InlineData(typeof(IBedrockServiceWithRawResponse), typeof(IBedrockBetaServiceWithRawResponse))]
    public void Beta_HasEveryGeneratedBedrockResource(Type generated, Type mounted)
    {
        Assert.Equal(DeclaredPropertyNames(generated), DeclaredPropertyNames(mounted));
    }

    // An app can run this package with a newer Anthropic package. A first-party resource that this
    // package implemented itself would be missing there, and the type would fail to load.
    [Fact]
    public void Beta_InheritsTheFirstPartyResourcesFromTheCorePackage()
    {
        var beta = new AnthropicBedrockClient(s_credentials).Beta;

        Assert.Empty(ResourcesImplementedOutsideCore(beta, typeof(IBetaService)));
        Assert.Empty(
            ResourcesImplementedOutsideCore(
                beta.WithRawResponse,
                typeof(IBetaServiceWithRawResponse)
            )
        );
    }

    static IEnumerable<string> ResourcesImplementedOutsideCore(object service, Type contract) =>
        service
            .GetType()
            .GetInterfaceMap(contract)
            .TargetMethods.Where(method => method.DeclaringType!.Assembly != contract.Assembly)
            .Select(method => method.Name)
            .Where(name => name is not ("WithOptions" or "get_WithRawResponse"));

    [Fact]
    public async Task BedrockRoutes_AreSignedForTheControlPlaneHost()
    {
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };

        await client.Beta.Sessions.List(new() { Statuses = [Status.Running, Status.Idle] }, Ct);

        var sent = Assert.Single(wire.Requests);
        Assert.Equal(
            "https://bedrock.us-east-1.amazonaws.com/anthropic/v1/sessions?statuses%5B%5D=running&statuses%5B%5D=idle",
            sent.Uri.AbsoluteUri
        );
        Assert.Contains("/us-east-1/bedrock/aws4_request,", sent.Headers["Authorization"]);
    }

    static DelegatingHandler EmptyObjectGateway() =>
        Handler.Create(
            static (_, _, _) =>
                Task.FromResult(new HttpResponseMessage { Content = new StringContent("{}") })
        );

    [Fact]
    public async Task BedrockRoutes_SendTheBearerToken()
    {
        var wire = new WireRecordingHandler(EmptyObjectGateway());
        var credentials = new AnthropicBedrockApiTokenCredentials
        {
            BearerToken = "test-key",
            Region = "eu-west-1",
        };
        var client = new AnthropicBedrockClient(credentials) { HttpClient = new(wire) };

        await client.Beta.Agents.Retrieve("agent_1", cancellationToken: Ct);

        var sent = Assert.Single(wire.Requests);
        Assert.Equal(
            "https://bedrock.eu-west-1.amazonaws.com/anthropic/v1/agents/agent_1",
            sent.Uri.ToString()
        );
        Assert.Equal("Bearer test-key", sent.Headers["Authorization"]);
    }

    // The adaptation of Messages requests moves the version header into the body, so this also pins
    // that Bedrock routes skip it.
    [Fact]
    public async Task BedrockRoutes_OnTheDerivedUrl_SignThePrefixedPath()
    {
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };

        await client.Beta.Agents.List(new(), Ct);

        var sent = Assert.Single(wire.Requests);
        Assert.Equal("/anthropic/v1/agents", sent.Uri.AbsolutePath);
        Assert.Equal("bedrock.us-east-1.amazonaws.com", sent.Headers["Host"]);
        Assert.Contains("anthropic-version", sent.Headers.Keys);
        Assert.Contains("/us-east-1/bedrock/aws4_request,", sent.Headers["Authorization"]);
    }

    // A base URL is the caller's whole address, so one ending in /anthropic isn't doubled.
    [Theory]
    [InlineData("https://example.com", "https://example.com/v1/agents")]
    [InlineData("https://example.com/anthropic", "https://example.com/anthropic/v1/agents")]
    [InlineData(
        "https://bedrock.us-east-1.amazonaws.com",
        "https://bedrock.us-east-1.amazonaws.com/v1/agents"
    )]
    [InlineData(
        "https://bedrock.us-east-1.amazonaws.com/anthropic",
        "https://bedrock.us-east-1.amazonaws.com/anthropic/v1/agents"
    )]
    public async Task BaseUrl_OfTheClient_IsUsedAsGiven(string baseUrl, string expected)
    {
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials)
        {
            BaseUrl = baseUrl,
            HttpClient = new(wire),
        };

        await client.Beta.Agents.List(new(), Ct);

        Assert.Equal(expected, Assert.Single(wire.Requests).Uri.AbsoluteUri);
    }

    [Fact]
    public async Task WithOptions_WithABaseUrl_IsUsedAsGiven()
    {
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };

        await client
            .Beta.WithOptions(options => options with { BaseUrl = "https://example.com" })
            .Agents.List(new(), Ct);

        Assert.Equal("https://example.com/v1/agents", Assert.Single(wire.Requests).Uri.AbsoluteUri);
    }

    [Fact]
    public async Task Messages_StayOnTheRuntimeRoute()
    {
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };

        await CreateMessage(client);

        Assert.Equal(
            "https://bedrock-runtime.us-east-1.amazonaws.com/model/claude-sonnet-4-5/invoke",
            Assert.Single(wire.Requests).Uri.AbsoluteUri
        );
    }

    [Theory]
    [InlineData("https://example.com", "https://example.com/v1/agents")]
    [InlineData("https://example.com/anthropic", "https://example.com/anthropic/v1/agents")]
    public async Task BaseUrlVariable_IsUsedAsGiven(string baseUrl, string expected)
    {
        Environment.SetEnvironmentVariable(BaseUrlVariable, baseUrl);
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };

        await client.Beta.Agents.List(new(), Ct);

        Assert.Equal(expected, Assert.Single(wire.Requests).Uri.AbsoluteUri);
    }

    [Fact]
    public async Task BaseUrlVariable_TakesEveryRoute()
    {
        Environment.SetEnvironmentVariable(BaseUrlVariable, "https://example.com");
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };

        await CreateMessage(client);
        await ListThroughEveryCopy(client, options => options with { MaxRetries = 0 });

        Assert.Equal(
            [
                "https://example.com/model/claude-sonnet-4-5/invoke",
                "https://example.com/v1/agents",
                "https://example.com/v1/sessions",
                "https://example.com/v1/memory_stores",
            ],
            wire.Requests.Select(sent => sent.Uri.AbsoluteUri)
        );
    }

    [Fact]
    public async Task BaseUrl_OfTheClient_WinsOverTheVariable()
    {
        Environment.SetEnvironmentVariable(BaseUrlVariable, "https://variable.example.com");
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials)
        {
            BaseUrl = "https://option.example.com",
            HttpClient = new(wire),
        };

        await CreateMessage(client);
        await ListThroughEveryCopy(client, options => options with { MaxRetries = 0 });

        Assert.Equal(
            ["option.example.com"],
            wire.Requests.Select(sent => sent.Uri.Host).Distinct()
        );
    }

    [Fact]
    public async Task WithOptions_WithABaseUrl_WinsOverTheVariable()
    {
        Environment.SetEnvironmentVariable(BaseUrlVariable, "https://variable.example.com");
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };

        await ListThroughEveryCopy(
            client,
            options => options with { BaseUrl = "https://option.example.com" }
        );

        Assert.Equal(
            ["option.example.com"],
            wire.Requests.Select(sent => sent.Uri.Host).Distinct()
        );
    }

    [Theory]
    [InlineData("https://example.com:8443/proxy/bedrock", true, false)]
    [InlineData("https://example.com:8443/proxy/bedrock", true, true)]
    [InlineData("https://example.com:8443/proxy/bedrock", false, false)]
    [InlineData("https://example.com:8443/proxy/bedrock", false, true)]
    [InlineData("https://example.com/v1", false, false)]
    public async Task BaseUrl_WithAPath_KeepsItOnMessages(
        string baseUrl,
        bool fromVariable,
        bool stream
    )
    {
        Environment.SetEnvironmentVariable(BaseUrlVariable, fromVariable ? baseUrl : null);
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };
        if (!fromVariable)
        {
            client = (AnthropicBedrockClient)
                client.WithOptions(options => options with { BaseUrl = baseUrl });
        }

        await CreateMessage(client, stream);

        var sent = Assert.Single(wire.Requests);
        Assert.Equal(
            $"{baseUrl}/model/claude-sonnet-4-5/{(stream ? "invoke-with-response-stream" : "invoke")}",
            sent.Uri.AbsoluteUri
        );
        Assert.DoesNotContain("model", sent.JsonBody.Select(property => property.Key));
        Assert.DoesNotContain("stream", sent.JsonBody.Select(property => property.Key));
    }

    [Theory]
    [InlineData("https://example.com:8443/proxy/bedrock", true)]
    [InlineData("https://example.com:8443/proxy/bedrock", false)]
    [InlineData("https://example.com/v1", false)]
    public async Task BaseUrl_WithAPath_KeepsItOnCountTokens(string baseUrl, bool fromVariable)
    {
        Environment.SetEnvironmentVariable(BaseUrlVariable, fromVariable ? baseUrl : null);
        var wire = SigV4Gateway("{\"inputTokens\":42}");
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };
        if (!fromVariable)
        {
            client = (AnthropicBedrockClient)
                client.WithOptions(options => options with { BaseUrl = baseUrl });
        }

        var count = await client.Messages.CountTokens(
            new()
            {
                Messages = [new UserMessageParam { Content = "hello" }],
                Model = "anthropic.claude-haiku-4-5-20251001-v1:0",
            },
            Ct
        );

        Assert.Equal(42, count.InputTokens);
        Assert.Equal(
            $"{baseUrl}/model/anthropic.claude-haiku-4-5-20251001-v1:0/count-tokens",
            Assert.Single(wire.Requests).Uri.AbsoluteUri
        );
    }

    [Fact]
    public async Task BedrockRoutes_AreNotAdaptedAsTokenCounts()
    {
        var wire = SigV4Gateway("{\"inputTokens\":42}");
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };

        using var response = await client.Beta.WithRawResponse.Agents.Update(
            "agent_1",
            new() { Name = "agent", Version = 1 },
            Ct
        );

        Assert.Equal("{\"name\":\"agent\",\"version\":1}", Assert.Single(wire.Requests).Body);
        Assert.Equal("{\"inputTokens\":42}", await response.ReadAsString(Ct));
    }

    [Fact]
    public async Task BedrockRoutes_WithAnIDThatDecodesToTheMessagesPath_AreSentAsBuilt()
    {
        var wire = new WireRecordingHandler(EmptyObjectGateway());
        var credentials = new AnthropicBedrockApiTokenCredentials
        {
            BearerToken = "test-key",
            Region = "us-east-1",
        };
        var client = new AnthropicBedrockClient(credentials)
        {
            BaseUrl = "https://example.com/proxy",
            HttpClient = new(wire),
        };

        using var response = await client.Beta.WithRawResponse.Agents.Update(
            "x/v1/messages",
            new() { Name = "agent", Version = 1 },
            Ct
        );

        var sent = Assert.Single(wire.Requests);
        Assert.Equal("https://example.com/proxy/v1/agents/x%2Fv1%2Fmessages", sent.Uri.AbsoluteUri);
        Assert.Equal("{\"name\":\"agent\",\"version\":1}", sent.Body);
    }

    [Fact]
    public async Task BaseUrl_WithAPath_StillRefusesWhatBedrockLacks()
    {
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials)
        {
            BaseUrl = "https://example.com/proxy",
            HttpClient = new(wire),
        };

        var batches = await Assert.ThrowsAsync<AnthropicInvalidDataException>(() =>
            client.Messages.Batches.List(cancellationToken: Ct)
        );
        await Assert.ThrowsAsync<NotSupportedException>(() =>
            client.Beta.UserProfiles.Retrieve("uprof_test", cancellationToken: Ct)
        );

        Assert.Contains("batches", batches.Message);
        Assert.Empty(wire.Requests);
    }

    [Theory]
    [InlineData("example.com")]
    [InlineData("bedrock-runtime.us-east-1.amazonaws.com")]
    public async Task BaseUrl_OfTheClient_TakesBedrockRoutes(string host)
    {
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials)
        {
            BaseUrl = $"https://{host}",
            HttpClient = new(wire),
        };

        await ListThroughEveryCopy(client, options => options with { MaxRetries = 0 });

        Assert.Equal([host], wire.Requests.Select(sent => sent.Uri.Host).Distinct());
    }

    [Fact]
    public async Task WithOptions_WithABaseUrl_TakesBedrockRoutes()
    {
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };

        await ListThroughEveryCopy(
            client,
            options => options with { BaseUrl = "https://example.com" }
        );

        Assert.Equal(["example.com"], wire.Requests.Select(sent => sent.Uri.Host).Distinct());
    }

    [Fact]
    public async Task WithOptions_WithoutABaseUrl_KeepsTheControlPlaneHost()
    {
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };

        await ListThroughEveryCopy(client, options => options with { MaxRetries = 0 });

        Assert.Equal(
            ["bedrock.us-east-1.amazonaws.com"],
            wire.Requests.Select(sent => sent.Uri.Host).Distinct()
        );
        Assert.All(
            wire.Requests,
            sent => Assert.StartsWith("/anthropic/v1/", sent.Uri.AbsolutePath)
        );
    }

    [Fact]
    public async Task BetaWithOptions_SendsEveryRouteThroughOneHandlerChain()
    {
        var wire = SigV4Gateway();
        var client = new AnthropicBedrockClient(s_credentials) { HttpClient = new(wire) };

        var beta = client.Beta.WithOptions(AttachAHandler());
        await beta.Agents.List(new(), Ct);
        await beta.Models.List(new(), Ct);
        var raw = client.Beta.WithRawResponse.WithOptions(AttachAHandler());
        using var agents = await raw.Agents.List(new(), Ct);
        using var models = await raw.Models.List(new(), Ct);

        Assert.Equal(
            [
                "bedrock.us-east-1.amazonaws.com",
                "bedrock-runtime.us-east-1.amazonaws.com",
                "bedrock.us-east-1.amazonaws.com",
                "bedrock-runtime.us-east-1.amazonaws.com",
            ],
            wire.Requests.Select(sent => sent.Uri.Host)
        );
    }

    sealed class PassThroughHandler : DelegatingHandler;

    /// <summary>A handler can be attached to one chain only, so a second one throws.</summary>
    static Func<ClientOptions, ClientOptions> AttachAHandler()
    {
        var handler = new PassThroughHandler();
        return options => options with { Handlers = [handler] };
    }

    static async Task CreateMessage(AnthropicBedrockClient client, bool stream = false)
    {
        var messages = client.WithRawResponse.Messages;
        MessageCreateParams parameters = new()
        {
            MaxTokens = 16,
            Messages = [new UserMessageParam { Content = "hello" }],
            Model = "claude-sonnet-4-5",
        };
        using IDisposable response = stream
            ? await messages.CreateStreaming(parameters, Ct)
            : await messages.Create(parameters, Ct);
    }

    static async Task ListThroughEveryCopy(
        AnthropicBedrockClient client,
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        await ((AnthropicBedrockClient)client.WithOptions(modifier)).Beta.Agents.List(new(), Ct);
        await client.Beta.WithOptions(modifier).Sessions.List(new(), Ct);
        var raw = client.Beta.WithRawResponse.WithOptions(modifier);
        using var response = await raw.MemoryStores.List(new(), Ct);
    }
}
