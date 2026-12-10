using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Services.Beta.Bedrock.Sessions;

/// <inheritdoc/>
public sealed class BedrockEventService : IBedrockEventService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "managed-agents-2026-04-01");
    }

    readonly Lazy<BedrockEventServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBedrockEventServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IBedrockEventService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BedrockEventService(this._client.WithOptions(modifier));
    }

    public BedrockEventService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new BedrockEventServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BedrockEventListPage> List(
        BedrockEventListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BedrockEventListPage> List(
        string sessionID,
        BedrockEventListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsSendBedrockSessionEvents> Send(
        BedrockEventSendParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.SendCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsSendBedrockSessionEvents> Send(
        string sessionID,
        BedrockEventSendParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Send(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionEvents> StreamStreaming(
        BedrockEventStreamParams parameters,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.StreamStreaming(parameters, cancellationToken)
            .ConfigureAwait(false);
        await foreach (
            var betaManagedAgentsStreamBedrockSessionEvents in response.Enumerate(cancellationToken)
        )
        {
            yield return betaManagedAgentsStreamBedrockSessionEvents;
        }
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionEvents> StreamStreaming(
        string sessionID,
        BedrockEventStreamParams? parameters = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        await foreach (
            var item in this.StreamStreaming(
                parameters with
                {
                    SessionID = sessionID,
                },
                cancellationToken
            )
        )
        {
            yield return item;
        }
    }
}

/// <inheritdoc/>
public sealed class BedrockEventServiceWithRawResponse : IBedrockEventServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBedrockEventServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new BedrockEventServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BedrockEventServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BedrockEventListPage>> List(
        BedrockEventListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockEventListParams, BedrockEventListPage> ListCall(
        BedrockEventListParams parameters
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<BedrockEventListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.sessions.events.list",
            SpanResourceIds = [new("anthropic.session.id", parameters.SessionID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<BedrockEventListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BedrockEventListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BedrockEventListPage>> List(
        string sessionID,
        BedrockEventListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsSendBedrockSessionEvents>> Send(
        BedrockEventSendParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.SendCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockEventSendParams, BetaManagedAgentsSendBedrockSessionEvents> SendCall(
        BedrockEventSendParams parameters
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<BedrockEventSendParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.sessions.events.send",
            SpanResourceIds = [new("anthropic.session.id", parameters.SessionID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsSendBedrockSessionEvents = await response
                    .Deserialize<BetaManagedAgentsSendBedrockSessionEvents>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsSendBedrockSessionEvents.Validate();
                }
                return betaManagedAgentsSendBedrockSessionEvents;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsSendBedrockSessionEvents>> Send(
        string sessionID,
        BedrockEventSendParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Send(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<
        StreamingHttpResponse<BetaManagedAgentsStreamBedrockSessionEvents>
    > StreamStreaming(
        BedrockEventStreamParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<BedrockEventStreamParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.sessions.events.stream",
            SpanResourceIds = [new("anthropic.session.id", parameters.SessionID)],
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);

        async IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionEvents> Enumerate(
            [EnumeratorCancellation] CancellationToken token
        )
        {
            await foreach (
                var betaManagedAgentsStreamBedrockSessionEvents in Sse.Enumerate<BetaManagedAgentsStreamBedrockSessionEvents>(
                    response.RawMessage,
                    this._client.StreamIdleTimeout,
                    token
                )
            )
            {
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsStreamBedrockSessionEvents.Validate();
                }
                yield return betaManagedAgentsStreamBedrockSessionEvents;
            }
        }
        return new(response, Enumerate);
    }

    /// <inheritdoc/>
    public Task<StreamingHttpResponse<BetaManagedAgentsStreamBedrockSessionEvents>> StreamStreaming(
        string sessionID,
        BedrockEventStreamParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.StreamStreaming(parameters with { SessionID = sessionID }, cancellationToken);
    }
}
