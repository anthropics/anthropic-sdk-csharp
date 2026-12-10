using System;
using Anthropic.Core;
using Anthropic.Services.Beta.Bedrock;

namespace Anthropic.Services.Beta;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBedrockService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBedrockServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IBedrockAgentService Agents { get; }

    IBedrockSessionService Sessions { get; }

    IBedrockMemoryStoreService MemoryStores { get; }
}

/// <summary>
/// A view of <see cref="IBedrockService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBedrockServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IBedrockAgentServiceWithRawResponse Agents { get; }

    IBedrockSessionServiceWithRawResponse Sessions { get; }

    IBedrockMemoryStoreServiceWithRawResponse MemoryStores { get; }
}
