using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads.Events;

namespace Anthropic.Services.Beta.Bedrock.Sessions.Threads;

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
        string threadID,
        BedrockEventListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.List(parameters with { ThreadID = threadID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionThreadEvents> StreamStreaming(
        BedrockEventStreamParams parameters,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.StreamStreaming(parameters, cancellationToken)
            .ConfigureAwait(false);
        await foreach (
            var betaManagedAgentsStreamBedrockSessionThreadEvents in response.Enumerate(
                cancellationToken
            )
        )
        {
            yield return betaManagedAgentsStreamBedrockSessionThreadEvents;
        }
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionThreadEvents> StreamStreaming(
        string threadID,
        BedrockEventStreamParams parameters,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        await foreach (
            var item in this.StreamStreaming(
                parameters with
                {
                    ThreadID = threadID,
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
        if (parameters.ThreadID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ThreadID' cannot be null");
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
            SpanName = "anthropic.sessions.threads.events.list",
            SpanResourceIds =
            [
                new("anthropic.session.id", parameters.SessionID),
                new("anthropic.session.thread.id", parameters.ThreadID),
            ],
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
        string threadID,
        BedrockEventListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.List(parameters with { ThreadID = threadID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<
        StreamingHttpResponse<BetaManagedAgentsStreamBedrockSessionThreadEvents>
    > StreamStreaming(
        BedrockEventStreamParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ThreadID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ThreadID' cannot be null");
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
            SpanName = "anthropic.sessions.threads.events.stream",
            SpanResourceIds =
            [
                new("anthropic.session.id", parameters.SessionID),
                new("anthropic.session.thread.id", parameters.ThreadID),
            ],
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);

        async IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionThreadEvents> Enumerate(
            [EnumeratorCancellation] CancellationToken token
        )
        {
            await foreach (
                var betaManagedAgentsStreamBedrockSessionThreadEvents in Sse.Enumerate<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                    response.RawMessage,
                    this._client.StreamIdleTimeout,
                    token
                )
            )
            {
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsStreamBedrockSessionThreadEvents.Validate();
                }
                yield return betaManagedAgentsStreamBedrockSessionThreadEvents;
            }
        }
        return new(response, Enumerate);
    }

    /// <inheritdoc/>
    public Task<
        StreamingHttpResponse<BetaManagedAgentsStreamBedrockSessionThreadEvents>
    > StreamStreaming(
        string threadID,
        BedrockEventStreamParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.StreamStreaming(parameters with { ThreadID = threadID }, cancellationToken);
    }
}
