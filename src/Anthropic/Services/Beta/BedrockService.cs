using System;
using Anthropic.Core;
using Anthropic.Services.Beta.Bedrock;

namespace Anthropic.Services.Beta;

/// <inheritdoc/>
public sealed class BedrockService : IBedrockService
{
    readonly Lazy<IBedrockServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBedrockServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IBedrockService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BedrockService(this._client.WithOptions(modifier));
    }

    public BedrockService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new BedrockServiceWithRawResponse(client.WithRawResponse));
        _agents = new(() => new BedrockAgentService(client));
        _sessions = new(() => new BedrockSessionService(client));
        _memoryStores = new(() => new BedrockMemoryStoreService(client));
    }

    readonly Lazy<IBedrockAgentService> _agents;
    public IBedrockAgentService Agents
    {
        get { return _agents.Value; }
    }

    readonly Lazy<IBedrockSessionService> _sessions;
    public IBedrockSessionService Sessions
    {
        get { return _sessions.Value; }
    }

    readonly Lazy<IBedrockMemoryStoreService> _memoryStores;
    public IBedrockMemoryStoreService MemoryStores
    {
        get { return _memoryStores.Value; }
    }
}

/// <inheritdoc/>
public sealed class BedrockServiceWithRawResponse : IBedrockServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBedrockServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BedrockServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BedrockServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _agents = new(() => new BedrockAgentServiceWithRawResponse(client));
        _sessions = new(() => new BedrockSessionServiceWithRawResponse(client));
        _memoryStores = new(() => new BedrockMemoryStoreServiceWithRawResponse(client));
    }

    readonly Lazy<IBedrockAgentServiceWithRawResponse> _agents;
    public IBedrockAgentServiceWithRawResponse Agents
    {
        get { return _agents.Value; }
    }

    readonly Lazy<IBedrockSessionServiceWithRawResponse> _sessions;
    public IBedrockSessionServiceWithRawResponse Sessions
    {
        get { return _sessions.Value; }
    }

    readonly Lazy<IBedrockMemoryStoreServiceWithRawResponse> _memoryStores;
    public IBedrockMemoryStoreServiceWithRawResponse MemoryStores
    {
        get { return _memoryStores.Value; }
    }
}
