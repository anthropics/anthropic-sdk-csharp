using System.Diagnostics;
using Anthropic.Core;
using Anthropic.Services;
using Anthropic.Services.Beta.Bedrock;
using Beta = Anthropic.Services.Beta;

namespace Anthropic.Bedrock;

/// <summary>
/// Provides an Anthropic client implementation for AWS Bedrock integration.
/// </summary>
/// <remarks>
/// Requests go to <c>https://bedrock-runtime.{region}.amazonaws.com</c>, except those of the
/// <c>Beta</c> resources with the types of Amazon Bedrock, which go to
/// <c>https://bedrock.{region}.amazonaws.com/anthropic</c>. Setting
/// <see cref="AnthropicClient.BaseUrl"/> sends every request there, with nothing added to it, and
/// so does the <c>ANTHROPIC_BEDROCK_BASE_URL</c> environment variable, which is read when the
/// client is created. The property wins over the variable.
/// </remarks>
public sealed class AnthropicBedrockClient : AnthropicClient
{
    /// <summary>
    /// The source of the spans of this package's clients.
    /// </summary>
    internal static readonly ActivitySource PackageActivitySource = Tracing.PlatformSource(
        "bedrock",
        typeof(AnthropicBedrockClient).Assembly
    );

    /// <inheritdoc/>
    protected override bool ShouldAutoResolveCredentials => false;

    private readonly IAnthropicBedrockCredentials _bedrockCredentials;

    /// <summary>
    /// Creates a new Instance of the <see cref="AnthropicBedrockClient"/>.
    /// </summary>
    /// <param name="bedrockCredentials">The credential Provider used to authenticate with the AWS Bedrock service.</param>
    public AnthropicBedrockClient(IAnthropicBedrockCredentials bedrockCredentials)
        : base(
            Environment.GetEnvironmentVariable("ANTHROPIC_BEDROCK_BASE_URL") is { } baseUrl
                ? new ClientOptions { BaseUrl = baseUrl }
                : new ClientOptions
                {
                    BaseUrl = $"https://bedrock-runtime.{bedrockCredentials.Region}.amazonaws.com",
                    // A URL derived from the region doesn't count as explicit.
                    BaseUrlExplicit = false,
                }
        )
    {
        _bedrockCredentials = bedrockCredentials;
        // Bedrock auth comes solely from the credentials provider. Suppress the base
        // client's ANTHROPIC_API_KEY / ANTHROPIC_AUTH_TOKEN env fallbacks so first-party
        // credentials are never signed and sent to AWS (mirrors the Mantle/AWS clients;
        // an ambient Bearer token would also conflict with the signed Authorization).
        ApiKey = null;
        AuthToken = null;
        BackendAdaptationHandler = () => new BedrockAdaptationHandler(bedrockCredentials);
        OpenTelemetryProviderName = "aws.bedrock";
        OpenTelemetrySource = PackageActivitySource;
    }

    private AnthropicBedrockClient(
        IAnthropicBedrockCredentials bedrockCredentials,
        ClientOptions clientOptions,
        ClientOptions parentOptions
    )
        : base(clientOptions, parentOptions)
    {
        _bedrockCredentials = bedrockCredentials;
        // The options normally carry the backend adaptation handler from the original
        // construction; restore it if a WithOptions modifier returned fresh options.
        BackendAdaptationHandler ??= () => new BedrockAdaptationHandler(bedrockCredentials);
        OpenTelemetryProviderName = "aws.bedrock";
        OpenTelemetrySource = PackageActivitySource;
    }

    /// <inheritdoc />
    public override IAnthropicClient WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return Copy(modifier);
    }

    private AnthropicBedrockClient Copy(Func<ClientOptions, ClientOptions> modifier) =>
        new(_bedrockCredentials, this._options.Apply(modifier), this._options);

    /// <summary>
    /// Beta resources. <c>Agents</c>, <c>Sessions</c> and <c>MemoryStores</c> take and return the
    /// types of Amazon Bedrock.
    /// </summary>
    public new IBedrockBetaService Beta
    {
        get
        {
            var controlPlane =
                $"https://bedrock.{_bedrockCredentials.Region}.amazonaws.com/anthropic";
            var client = _options.BaseUrlExplicit
                ? this
                : Copy(options => options with { BaseUrl = controlPlane });
            return new BedrockBetaService(this, base.Beta, new Beta::BedrockService(client));
        }
    }

    private sealed class BedrockBetaService(
        AnthropicBedrockClient client,
        IBetaService firstParty,
        Beta::IBedrockService bedrock
    ) : BetaServiceDecorator(firstParty), IBedrockBetaService
    {
        public override IBetaServiceWithRawResponse WithRawResponse =>
            ((IBedrockBetaService)this).WithRawResponse;

        IBedrockBetaServiceWithRawResponse IBedrockBetaService.WithRawResponse =>
            new BedrockBetaServiceWithRawResponse(
                client,
                InnerService.WithRawResponse,
                bedrock.WithRawResponse
            );

        public override IBetaService WithOptions(Func<ClientOptions, ClientOptions> modifier) =>
            client.Copy(modifier).Beta;

        IBedrockBetaService IBedrockBetaService.WithOptions(
            Func<ClientOptions, ClientOptions> modifier
        ) => client.Copy(modifier).Beta;

        IBedrockAgentService IBedrockBetaService.Agents => bedrock.Agents;

        IBedrockSessionService IBedrockBetaService.Sessions => bedrock.Sessions;

        IBedrockMemoryStoreService IBedrockBetaService.MemoryStores => bedrock.MemoryStores;
    }

    private sealed class BedrockBetaServiceWithRawResponse(
        AnthropicBedrockClient client,
        IBetaServiceWithRawResponse firstParty,
        Beta::IBedrockServiceWithRawResponse bedrock
    ) : BetaServiceWithRawResponseDecorator(firstParty), IBedrockBetaServiceWithRawResponse
    {
        public override IBetaServiceWithRawResponse WithOptions(
            Func<ClientOptions, ClientOptions> modifier
        ) => client.Copy(modifier).Beta.WithRawResponse;

        IBedrockBetaServiceWithRawResponse IBedrockBetaServiceWithRawResponse.WithOptions(
            Func<ClientOptions, ClientOptions> modifier
        ) => client.Copy(modifier).Beta.WithRawResponse;

        IBedrockAgentServiceWithRawResponse IBedrockBetaServiceWithRawResponse.Agents =>
            bedrock.Agents;

        IBedrockSessionServiceWithRawResponse IBedrockBetaServiceWithRawResponse.Sessions =>
            bedrock.Sessions;

        IBedrockMemoryStoreServiceWithRawResponse IBedrockBetaServiceWithRawResponse.MemoryStores =>
            bedrock.MemoryStores;
    }
}
