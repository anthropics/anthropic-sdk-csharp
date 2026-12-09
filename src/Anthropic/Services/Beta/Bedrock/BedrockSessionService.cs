using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Sessions;
using Anthropic.Services.Beta.Bedrock.Sessions;

namespace Anthropic.Services.Beta.Bedrock;

/// <inheritdoc/>
public sealed class BedrockSessionService : IBedrockSessionService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "managed-agents-2026-04-01");
    }

    readonly Lazy<BedrockSessionServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBedrockSessionServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IBedrockSessionService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BedrockSessionService(this._client.WithOptions(modifier));
    }

    public BedrockSessionService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new BedrockSessionServiceWithRawResponse(client.WithRawResponse)
        );
        _events = new(() => new BedrockEventService(client));
        _threads = new(() => new BedrockThreadService(client));
    }

    readonly Lazy<IBedrockEventService> _events;
    public IBedrockEventService Events
    {
        get { return _events.Value; }
    }

    readonly Lazy<IBedrockThreadService> _threads;
    public IBedrockThreadService Threads
    {
        get { return _threads.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockSession> Create(
        BedrockSessionCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockSession> Retrieve(
        BedrockSessionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockSession> Retrieve(
        string sessionID,
        BedrockSessionRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockSession> Update(
        BedrockSessionUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockSession> Update(
        string sessionID,
        BedrockSessionUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BedrockSessionListPage> List(
        BedrockSessionListParams? parameters = null,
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
        BedrockSessionDeleteParams parameters,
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
        BedrockSessionDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockSession> Archive(
        BedrockSessionArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ArchiveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockSession> Archive(
        string sessionID,
        BedrockSessionArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { SessionID = sessionID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class BedrockSessionServiceWithRawResponse : IBedrockSessionServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBedrockSessionServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new BedrockSessionServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BedrockSessionServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _events = new(() => new BedrockEventServiceWithRawResponse(client));
        _threads = new(() => new BedrockThreadServiceWithRawResponse(client));
    }

    readonly Lazy<IBedrockEventServiceWithRawResponse> _events;
    public IBedrockEventServiceWithRawResponse Events
    {
        get { return _events.Value; }
    }

    readonly Lazy<IBedrockThreadServiceWithRawResponse> _threads;
    public IBedrockThreadServiceWithRawResponse Threads
    {
        get { return _threads.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockSession>> Create(
        BedrockSessionCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockSessionCreateParams, BetaManagedAgentsBedrockSession> CreateCall(
        BedrockSessionCreateParams parameters
    )
    {
        HttpRequest<BedrockSessionCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.sessions.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsBedrockSession = await response
                    .Deserialize<BetaManagedAgentsBedrockSession>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockSession.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.session.id",
                    betaManagedAgentsBedrockSession,
                    static created => created.ID
                );
                return betaManagedAgentsBedrockSession;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockSession>> Retrieve(
        BedrockSessionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockSessionRetrieveParams, BetaManagedAgentsBedrockSession> RetrieveCall(
        BedrockSessionRetrieveParams parameters
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<BedrockSessionRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.sessions.retrieve",
            SpanResourceIds = [new("anthropic.session.id", parameters.SessionID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsBedrockSession = await response
                    .Deserialize<BetaManagedAgentsBedrockSession>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockSession.Validate();
                }
                return betaManagedAgentsBedrockSession;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockSession>> Retrieve(
        string sessionID,
        BedrockSessionRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockSession>> Update(
        BedrockSessionUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockSessionUpdateParams, BetaManagedAgentsBedrockSession> UpdateCall(
        BedrockSessionUpdateParams parameters
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<BedrockSessionUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.sessions.update",
            SpanResourceIds = [new("anthropic.session.id", parameters.SessionID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsBedrockSession = await response
                    .Deserialize<BetaManagedAgentsBedrockSession>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockSession.Validate();
                }
                return betaManagedAgentsBedrockSession;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockSession>> Update(
        string sessionID,
        BedrockSessionUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BedrockSessionListPage>> List(
        BedrockSessionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockSessionListParams, BedrockSessionListPage> ListCall(
        BedrockSessionListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<BedrockSessionListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.sessions.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<BedrockSessionListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BedrockSessionListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsDeletedSession>> Delete(
        BedrockSessionDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockSessionDeleteParams, BetaManagedAgentsDeletedSession> DeleteCall(
        BedrockSessionDeleteParams parameters
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<BedrockSessionDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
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
        BedrockSessionDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { SessionID = sessionID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockSession>> Archive(
        BedrockSessionArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ArchiveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockSessionArchiveParams, BetaManagedAgentsBedrockSession> ArchiveCall(
        BedrockSessionArchiveParams parameters
    )
    {
        if (parameters.SessionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SessionID' cannot be null");
        }

        HttpRequest<BedrockSessionArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.sessions.archive",
            SpanResourceIds = [new("anthropic.session.id", parameters.SessionID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsBedrockSession = await response
                    .Deserialize<BetaManagedAgentsBedrockSession>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockSession.Validate();
                }
                return betaManagedAgentsBedrockSession;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockSession>> Archive(
        string sessionID,
        BedrockSessionArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { SessionID = sessionID }, cancellationToken);
    }
}
