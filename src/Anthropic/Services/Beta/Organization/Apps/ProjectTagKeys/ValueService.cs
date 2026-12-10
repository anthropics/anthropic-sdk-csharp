using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys.Values;

namespace Anthropic.Services.Beta.Organization.Apps.ProjectTagKeys;

/// <inheritdoc/>
public sealed class ValueService : IValueService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-project-tags-2026-10-09");
    }

    readonly Lazy<ValueServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IValueServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IValueService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ValueService(this._client.WithOptions(modifier));
    }

    public ValueService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new ValueServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaProjectTagValue> Create(
        ValueCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaProjectTagValue> Create(
        string projectTagKeyID,
        ValueCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(
            parameters with
            {
                ProjectTagKeyID = projectTagKeyID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<ValueListPage> List(
        ValueListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<ValueListPage> List(
        string projectTagKeyID,
        ValueListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { ProjectTagKeyID = projectTagKeyID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class ValueServiceWithRawResponse : IValueServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IValueServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ValueServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ValueServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaProjectTagValue>> Create(
        ValueCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ValueCreateParams, BetaProjectTagValue> CreateCall(
        ValueCreateParams parameters
    )
    {
        if (parameters.ProjectTagKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ProjectTagKeyID' cannot be null");
        }

        HttpRequest<ValueCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.apps.project_tag_keys.values.create",
            SpanResourceIds =
            [
                new("anthropic.organization.app.project_tag_key.id", parameters.ProjectTagKeyID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaProjectTagValue = await response
                    .Deserialize<BetaProjectTagValue>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaProjectTagValue.Validate();
                }
                return betaProjectTagValue;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaProjectTagValue>> Create(
        string projectTagKeyID,
        ValueCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(
            parameters with
            {
                ProjectTagKeyID = projectTagKeyID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ValueListPage>> List(
        ValueListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ValueListParams, ValueListPage> ListCall(ValueListParams parameters)
    {
        if (parameters.ProjectTagKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ProjectTagKeyID' cannot be null");
        }

        HttpRequest<ValueListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.apps.project_tag_keys.values.list",
            SpanResourceIds =
            [
                new("anthropic.organization.app.project_tag_key.id", parameters.ProjectTagKeyID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<ValueListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new ValueListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ValueListPage>> List(
        string projectTagKeyID,
        ValueListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { ProjectTagKeyID = projectTagKeyID }, cancellationToken);
    }
}
