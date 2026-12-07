using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Core.Telemetry;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions;
using Anthropic.Services.Beta.Sessions;

namespace Anthropic.Services.Beta;

/// <inheritdoc/>
public sealed class SessionService : ISessionService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "managed-agents-2026-04-01");
    }

    readonly Lazy<SessionServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ISessionServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public ISessionService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new SessionService(this._client.WithOptions(modifier));
    }

    public SessionService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new SessionServiceWithRawResponse(client.WithRawResponse));
        _events = new(() => new EventService(client));
        _resources = new(() => new ResourceService(client));
        _threads = new(() => new ThreadService(client));
    }

    readonly Lazy<IEventService> _events;
    public IEventService Events
    {
        get { return _events.Value; }
    }

    readonly Lazy<IResourceService> _resources;
    public IResourceService Resources
    {
        get { return _resources.Value; }
    }

    readonly Lazy<IThreadService> _threads;
    public IThreadService Threads
    {
        get { return _threads.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsSession> Create(
        SessionCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsSession> Retrieve(
        SessionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsSession> Retrieve(
        string sessionID,
        SessionRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsSession> Update(
        SessionUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsSession> Update(
        string sessionID,
        SessionUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<SessionListPage> List(
        SessionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsDeletedSession> Delete(
        SessionDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsDeletedSession> Delete(
        string sessionID,
        SessionDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsSession> Archive(
        SessionArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ArchiveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsSession> Archive(
        string sessionID,
        SessionArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { SessionID = sessionID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class SessionServiceWithRawResponse : ISessionServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public ISessionServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new SessionServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public SessionServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _events = new(() => new EventServiceWithRawResponse(client));
        _resources = new(() => new ResourceServiceWithRawResponse(client));
        _threads = new(() => new ThreadServiceWithRawResponse(client));
    }

    readonly Lazy<IEventServiceWithRawResponse> _events;
    public IEventServiceWithRawResponse Events
    {
        get { return _events.Value; }
    }

    readonly Lazy<IResourceServiceWithRawResponse> _resources;
    public IResourceServiceWithRawResponse Resources
    {
        get { return _resources.Value; }
    }

    readonly Lazy<IThreadServiceWithRawResponse> _threads;
    public IThreadServiceWithRawResponse Threads
    {
        get { return _threads.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsSession>> Create(
        SessionCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<SessionCreateParams, BetaManagedAgentsSession> CreateCall(
        SessionCreateParams parameters
    )
    {
        HttpRequest<SessionCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.sessions.create",
            SpanResourceIds = ApiCallSpans.IsEnabled(this._client)
                ? ApiCallSpans.SessionsCreateIds(parameters.RawBodyData)
                : null,
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsSession = await response
                    .Deserialize<BetaManagedAgentsSession>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsSession.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.session.id",
                    betaManagedAgentsSession,
                    static created => created.ID
                );
                return betaManagedAgentsSession;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsSession>> Retrieve(
        SessionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<SessionRetrieveParams, BetaManagedAgentsSession> RetrieveCall(
        SessionRetrieveParams parameters
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<SessionRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.sessions.retrieve",
            SpanResourceIds = [new("anthropic.session.id", parameters.SessionID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsSession = await response
                    .Deserialize<BetaManagedAgentsSession>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsSession.Validate();
                }
                return betaManagedAgentsSession;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsSession>> Retrieve(
        string sessionID,
        SessionRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsSession>> Update(
        SessionUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<SessionUpdateParams, BetaManagedAgentsSession> UpdateCall(
        SessionUpdateParams parameters
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<SessionUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.sessions.update",
            SpanResourceIds = [new("anthropic.session.id", parameters.SessionID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsSession = await response
                    .Deserialize<BetaManagedAgentsSession>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsSession.Validate();
                }
                return betaManagedAgentsSession;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsSession>> Update(
        string sessionID,
        SessionUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<SessionListPage>> List(
        SessionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<SessionListParams, SessionListPage> ListCall(SessionListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<SessionListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.sessions.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<SessionListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new SessionListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsDeletedSession>> Delete(
        SessionDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<SessionDeleteParams, BetaManagedAgentsDeletedSession> DeleteCall(
        SessionDeleteParams parameters
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<SessionDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.sessions.delete",
            SpanResourceIds = [new("anthropic.session.id", parameters.SessionID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsDeletedSession = await response
                    .Deserialize<BetaManagedAgentsDeletedSession>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsDeletedSession.Validate();
                }
                return betaManagedAgentsDeletedSession;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsDeletedSession>> Delete(
        string sessionID,
        SessionDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsSession>> Archive(
        SessionArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ArchiveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<SessionArchiveParams, BetaManagedAgentsSession> ArchiveCall(
        SessionArchiveParams parameters
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<SessionArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.sessions.archive",
            SpanResourceIds = [new("anthropic.session.id", parameters.SessionID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsSession = await response
                    .Deserialize<BetaManagedAgentsSession>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsSession.Validate();
                }
                return betaManagedAgentsSession;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsSession>> Archive(
        string sessionID,
        SessionArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { SessionID = sessionID }, cancellationToken);
    }
}
