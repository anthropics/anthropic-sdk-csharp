using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;
using Anthropic.Services.Beta.Organization.Apps.ProjectTagKeys;

namespace Anthropic.Services.Beta.Organization.Apps;

/// <inheritdoc/>
public sealed class ProjectTagKeyService : IProjectTagKeyService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-project-tags-2026-10-09");
    }

    readonly Lazy<ProjectTagKeyServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IProjectTagKeyServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IProjectTagKeyService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ProjectTagKeyService(this._client.WithOptions(modifier));
    }

    public ProjectTagKeyService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new ProjectTagKeyServiceWithRawResponse(client.WithRawResponse)
        );
        _values = new(() => new ValueService(client));
    }

    readonly Lazy<IValueService> _values;
    public IValueService Values
    {
        get { return _values.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaProjectTagKey> Retrieve(
        ProjectTagKeyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaProjectTagKey> Retrieve(
        string projectTagKeyID,
        ProjectTagKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                ProjectTagKeyID = projectTagKeyID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<ProjectTagKeyListPage> List(
        ProjectTagKeyListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class ProjectTagKeyServiceWithRawResponse : IProjectTagKeyServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IProjectTagKeyServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new ProjectTagKeyServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ProjectTagKeyServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _values = new(() => new ValueServiceWithRawResponse(client));
    }

    readonly Lazy<IValueServiceWithRawResponse> _values;
    public IValueServiceWithRawResponse Values
    {
        get { return _values.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaProjectTagKey>> Retrieve(
        ProjectTagKeyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ProjectTagKeyRetrieveParams, BetaProjectTagKey> RetrieveCall(
        ProjectTagKeyRetrieveParams parameters
    )
    {
        if (parameters.ProjectTagKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ProjectTagKeyID' cannot be null");
        }

        HttpRequest<ProjectTagKeyRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.apps.project_tag_keys.retrieve",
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
                var betaProjectTagKey = await response
                    .Deserialize<BetaProjectTagKey>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaProjectTagKey.Validate();
                }
                return betaProjectTagKey;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaProjectTagKey>> Retrieve(
        string projectTagKeyID,
        ProjectTagKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                ProjectTagKeyID = projectTagKeyID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ProjectTagKeyListPage>> List(
        ProjectTagKeyListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ProjectTagKeyListParams, ProjectTagKeyListPage> ListCall(
        ProjectTagKeyListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<ProjectTagKeyListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.apps.project_tag_keys.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<ProjectTagKeyListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new ProjectTagKeyListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }
}
