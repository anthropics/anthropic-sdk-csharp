using Anthropic.Core;
using Anthropic.Services;
using Anthropic.Services.Beta.Bedrock;

namespace Anthropic.Bedrock;

/// <summary>
/// The beta resources of <see cref="AnthropicBedrockClient"/>. The ones declared here take and
/// return the types of Amazon Bedrock, and every other one is the first-party service.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.</para>
/// </summary>
public interface IBedrockBetaService : IBetaService
{
    /// <inheritdoc cref="IBetaService.WithRawResponse"/>
    new IBedrockBetaServiceWithRawResponse WithRawResponse { get; }

    /// <inheritdoc cref="IBetaService.WithOptions"/>
    new IBedrockBetaService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    new IBedrockAgentService Agents { get; }

    new IBedrockSessionService Sessions { get; }

    new IBedrockMemoryStoreService MemoryStores { get; }
}

/// <summary>
/// A view of <see cref="IBedrockBetaService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBedrockBetaServiceWithRawResponse : IBetaServiceWithRawResponse
{
    /// <inheritdoc cref="IBetaServiceWithRawResponse.WithOptions"/>
    new IBedrockBetaServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    new IBedrockAgentServiceWithRawResponse Agents { get; }

    new IBedrockSessionServiceWithRawResponse Sessions { get; }

    new IBedrockMemoryStoreServiceWithRawResponse MemoryStores { get; }
}
