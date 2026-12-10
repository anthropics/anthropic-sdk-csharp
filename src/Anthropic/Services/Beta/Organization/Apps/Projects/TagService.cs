using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Apps.Projects.Tags;

namespace Anthropic.Services.Beta.Organization.Apps.Projects;

/// <inheritdoc/>
public sealed class TagService : ITagService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-project-tags-2026-10-09");
    }

    readonly Lazy<TagServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ITagServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public ITagService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new TagService(this._client.WithOptions(modifier));
    }

    public TagService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new TagServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaProjectTags> Retrieve(
        TagRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaProjectTags> Retrieve(
        string claudeProjectID,
        TagRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                ClaudeProjectID = claudeProjectID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BetaProjectTags> Update(
        TagUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaProjectTags> Update(
        string claudeProjectID,
        TagUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(
            parameters with
            {
                ClaudeProjectID = claudeProjectID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class TagServiceWithRawResponse : ITagServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public ITagServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new TagServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public TagServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaProjectTags>> Retrieve(
        TagRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<TagRetrieveParams, BetaProjectTags> RetrieveCall(TagRetrieveParams parameters)
    {
        if (parameters.ClaudeProjectID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ClaudeProjectID' cannot be null");
        }

        HttpRequest<TagRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.apps.projects.tags.retrieve",
            SpanResourceIds =
            [
                new("anthropic.organization.app.project.id", parameters.ClaudeProjectID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaProjectTags = await response
                    .Deserialize<BetaProjectTags>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaProjectTags.Validate();
                }
                return betaProjectTags;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaProjectTags>> Retrieve(
        string claudeProjectID,
        TagRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                ClaudeProjectID = claudeProjectID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaProjectTags>> Update(
        TagUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<TagUpdateParams, BetaProjectTags> UpdateCall(TagUpdateParams parameters)
    {
        if (parameters.ClaudeProjectID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ClaudeProjectID' cannot be null");
        }

        HttpRequest<TagUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.apps.projects.tags.update",
            SpanResourceIds =
            [
                new("anthropic.organization.app.project.id", parameters.ClaudeProjectID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaProjectTags = await response
                    .Deserialize<BetaProjectTags>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaProjectTags.Validate();
                }
                return betaProjectTags;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaProjectTags>> Update(
        string claudeProjectID,
        TagUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(
            parameters with
            {
                ClaudeProjectID = claudeProjectID,
            },
            cancellationToken
        );
    }
}
