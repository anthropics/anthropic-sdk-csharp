using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Environments;
using Anthropic.Services.Beta.Environments;

namespace Anthropic.Services.Beta;

/// <inheritdoc/>
public sealed class EnvironmentService : IEnvironmentService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "managed-agents-2026-04-01");
    }

    readonly Lazy<EnvironmentServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IEnvironmentServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IEnvironmentService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new EnvironmentService(this._client.WithOptions(modifier));
    }

    public EnvironmentService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new EnvironmentServiceWithRawResponse(client.WithRawResponse));
        _work = new(() => new WorkService(client));
    }

    readonly Lazy<IWorkService> _work;
    public IWorkService Work
    {
        get { return _work.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaEnvironment> Create(
        EnvironmentCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaEnvironment> Retrieve(
        EnvironmentRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaEnvironment> Retrieve(
        string environmentID,
        EnvironmentRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { EnvironmentID = environmentID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaEnvironment> Update(
        EnvironmentUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaEnvironment> Update(
        string environmentID,
        EnvironmentUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { EnvironmentID = environmentID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<EnvironmentListPage> List(
        EnvironmentListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaEnvironmentDeleteResponse> Delete(
        EnvironmentDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaEnvironmentDeleteResponse> Delete(
        string environmentID,
        EnvironmentDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { EnvironmentID = environmentID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaEnvironment> Archive(
        EnvironmentArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ArchiveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaEnvironment> Archive(
        string environmentID,
        EnvironmentArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { EnvironmentID = environmentID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class EnvironmentServiceWithRawResponse : IEnvironmentServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IEnvironmentServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new EnvironmentServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public EnvironmentServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _work = new(() => new WorkServiceWithRawResponse(client));
    }

    readonly Lazy<IWorkServiceWithRawResponse> _work;
    public IWorkServiceWithRawResponse Work
    {
        get { return _work.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaEnvironment>> Create(
        EnvironmentCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<EnvironmentCreateParams, BetaEnvironment> CreateCall(
        EnvironmentCreateParams parameters
    )
    {
        HttpRequest<EnvironmentCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.environments.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaEnvironment = await response
                    .Deserialize<BetaEnvironment>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaEnvironment.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.environment.id",
                    betaEnvironment,
                    static created => created.ID
                );
                return betaEnvironment;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaEnvironment>> Retrieve(
        EnvironmentRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<EnvironmentRetrieveParams, BetaEnvironment> RetrieveCall(
        EnvironmentRetrieveParams parameters
    )
    {
        if (parameters.EnvironmentID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.EnvironmentID' cannot be null");
        }

        HttpRequest<EnvironmentRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.environments.retrieve",
            SpanResourceIds = [new("anthropic.environment.id", parameters.EnvironmentID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaEnvironment = await response
                    .Deserialize<BetaEnvironment>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaEnvironment.Validate();
                }
                return betaEnvironment;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaEnvironment>> Retrieve(
        string environmentID,
        EnvironmentRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { EnvironmentID = environmentID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaEnvironment>> Update(
        EnvironmentUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<EnvironmentUpdateParams, BetaEnvironment> UpdateCall(
        EnvironmentUpdateParams parameters
    )
    {
        if (parameters.EnvironmentID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.EnvironmentID' cannot be null");
        }

        HttpRequest<EnvironmentUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.environments.update",
            SpanResourceIds = [new("anthropic.environment.id", parameters.EnvironmentID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaEnvironment = await response
                    .Deserialize<BetaEnvironment>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaEnvironment.Validate();
                }
                return betaEnvironment;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaEnvironment>> Update(
        string environmentID,
        EnvironmentUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { EnvironmentID = environmentID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<EnvironmentListPage>> List(
        EnvironmentListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<EnvironmentListParams, EnvironmentListPage> ListCall(
        EnvironmentListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<EnvironmentListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.environments.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<EnvironmentListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new EnvironmentListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaEnvironmentDeleteResponse>> Delete(
        EnvironmentDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<EnvironmentDeleteParams, BetaEnvironmentDeleteResponse> DeleteCall(
        EnvironmentDeleteParams parameters
    )
    {
        if (parameters.EnvironmentID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.EnvironmentID' cannot be null");
        }

        HttpRequest<EnvironmentDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.environments.delete",
            SpanResourceIds = [new("anthropic.environment.id", parameters.EnvironmentID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaEnvironmentDeleteResponse = await response
                    .Deserialize<BetaEnvironmentDeleteResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaEnvironmentDeleteResponse.Validate();
                }
                return betaEnvironmentDeleteResponse;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaEnvironmentDeleteResponse>> Delete(
        string environmentID,
        EnvironmentDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { EnvironmentID = environmentID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaEnvironment>> Archive(
        EnvironmentArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ArchiveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<EnvironmentArchiveParams, BetaEnvironment> ArchiveCall(
        EnvironmentArchiveParams parameters
    )
    {
        if (parameters.EnvironmentID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.EnvironmentID' cannot be null");
        }

        HttpRequest<EnvironmentArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.environments.archive",
            SpanResourceIds = [new("anthropic.environment.id", parameters.EnvironmentID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaEnvironment = await response
                    .Deserialize<BetaEnvironment>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaEnvironment.Validate();
                }
                return betaEnvironment;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaEnvironment>> Archive(
        string environmentID,
        EnvironmentArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { EnvironmentID = environmentID }, cancellationToken);
    }
}
