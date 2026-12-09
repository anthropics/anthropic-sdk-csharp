using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads;
using Threads = Anthropic.Services.Beta.Bedrock.Sessions.Threads;

namespace Anthropic.Services.Beta.Bedrock.Sessions;

/// <inheritdoc/>
public sealed class BedrockThreadService : IBedrockThreadService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "managed-agents-2026-04-01");
    }

    readonly Lazy<BedrockThreadServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBedrockThreadServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IBedrockThreadService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BedrockThreadService(this._client.WithOptions(modifier));
    }

    public BedrockThreadService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new BedrockThreadServiceWithRawResponse(client.WithRawResponse)
        );
        _events = new(() => new Threads::BedrockEventService(client));
    }

    readonly Lazy<Threads::IBedrockEventService> _events;
    public Threads::IBedrockEventService Events
    {
        get { return _events.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockSessionThread> Retrieve(
        BedrockThreadRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockSessionThread> Retrieve(
        string threadID,
        BedrockThreadRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { ThreadID = threadID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BedrockThreadListPage> List(
        BedrockThreadListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BedrockThreadListPage> List(
        string sessionID,
        BedrockThreadListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockSessionThread> Archive(
        BedrockThreadArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ArchiveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockSessionThread> Archive(
        string threadID,
        BedrockThreadArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Archive(parameters with { ThreadID = threadID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class BedrockThreadServiceWithRawResponse : IBedrockThreadServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBedrockThreadServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new BedrockThreadServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BedrockThreadServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _events = new(() => new Threads::BedrockEventServiceWithRawResponse(client));
    }

    readonly Lazy<Threads::IBedrockEventServiceWithRawResponse> _events;
    public Threads::IBedrockEventServiceWithRawResponse Events
    {
        get { return _events.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockSessionThread>> Retrieve(
        BedrockThreadRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        BedrockThreadRetrieveParams,
        BetaManagedAgentsBedrockSessionThread
    > RetrieveCall(BedrockThreadRetrieveParams parameters)
    {
        if (parameters.ThreadID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ThreadID' cannot be null");
        }

        HttpRequest<BedrockThreadRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.sessions.threads.retrieve",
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
                var betaManagedAgentsBedrockSessionThread = await response
                    .Deserialize<BetaManagedAgentsBedrockSessionThread>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockSessionThread.Validate();
                }
                return betaManagedAgentsBedrockSessionThread;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockSessionThread>> Retrieve(
        string threadID,
        BedrockThreadRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { ThreadID = threadID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BedrockThreadListPage>> List(
        BedrockThreadListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockThreadListParams, BedrockThreadListPage> ListCall(
        BedrockThreadListParams parameters
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<BedrockThreadListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.sessions.threads.list",
            SpanResourceIds = [new("anthropic.session.id", parameters.SessionID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<BedrockThreadListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BedrockThreadListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BedrockThreadListPage>> List(
        string sessionID,
        BedrockThreadListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockSessionThread>> Archive(
        BedrockThreadArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ArchiveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        BedrockThreadArchiveParams,
        BetaManagedAgentsBedrockSessionThread
    > ArchiveCall(BedrockThreadArchiveParams parameters)
    {
        if (parameters.ThreadID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ThreadID' cannot be null");
        }

        HttpRequest<BedrockThreadArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.sessions.threads.archive",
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
                var betaManagedAgentsBedrockSessionThread = await response
                    .Deserialize<BetaManagedAgentsBedrockSessionThread>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockSessionThread.Validate();
                }
                return betaManagedAgentsBedrockSessionThread;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockSessionThread>> Archive(
        string threadID,
        BedrockThreadArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Archive(parameters with { ThreadID = threadID }, cancellationToken);
    }
}
