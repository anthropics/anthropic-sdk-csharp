using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Services.Beta.Organization.ClaudeTag.Bundles;

/// <inheritdoc/>
public sealed class CredentialService : ICredentialService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "experimental-claude-tag-2026-10-21");
    }

    readonly Lazy<CredentialServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ICredentialServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public ICredentialService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new CredentialService(this._client.WithOptions(modifier));
    }

    public CredentialService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new CredentialServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagBundleCredential> Create(
        CredentialCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagBundleCredential> Create(
        string bundleID,
        CredentialCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagBundleCredential> Retrieve(
        CredentialRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagBundleCredential> Retrieve(
        string credentialID,
        CredentialRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { CredentialID = credentialID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagBundleCredential> Update(
        CredentialUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagBundleCredential> Update(
        string credentialID,
        CredentialUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { CredentialID = credentialID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<CredentialListPage> List(
        CredentialListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<CredentialListPage> List(
        string bundleID,
        CredentialListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagDeletedBundleCredential> Delete(
        CredentialDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagDeletedBundleCredential> Delete(
        string credentialID,
        CredentialDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Delete(parameters with { CredentialID = credentialID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class CredentialServiceWithRawResponse : ICredentialServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public ICredentialServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new CredentialServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public CredentialServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagBundleCredential>> Create(
        CredentialCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CredentialCreateParams, BetaClaudeTagBundleCredential> CreateCall(
        CredentialCreateParams parameters
    )
    {
        if (parameters.BundleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.BundleID' cannot be null");
        }

        HttpRequest<CredentialCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.credentials.create",
            SpanResourceIds =
            [
                new("anthropic.organization.claude_tag.bundle.id", parameters.BundleID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeTagBundleCredential = await response
                    .Deserialize<BetaClaudeTagBundleCredential>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagBundleCredential.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.claude_tag.bundle.credential.id",
                    betaClaudeTagBundleCredential,
                    static created => created.ID
                );
                return betaClaudeTagBundleCredential;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagBundleCredential>> Create(
        string bundleID,
        CredentialCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagBundleCredential>> Retrieve(
        CredentialRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CredentialRetrieveParams, BetaClaudeTagBundleCredential> RetrieveCall(
        CredentialRetrieveParams parameters
    )
    {
        if (parameters.CredentialID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.CredentialID' cannot be null");
        }

        HttpRequest<CredentialRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.credentials.retrieve",
            SpanResourceIds =
            [
                new("anthropic.organization.claude_tag.bundle.id", parameters.BundleID),
                new(
                    "anthropic.organization.claude_tag.bundle.credential.id",
                    parameters.CredentialID
                ),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeTagBundleCredential = await response
                    .Deserialize<BetaClaudeTagBundleCredential>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagBundleCredential.Validate();
                }
                return betaClaudeTagBundleCredential;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagBundleCredential>> Retrieve(
        string credentialID,
        CredentialRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { CredentialID = credentialID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagBundleCredential>> Update(
        CredentialUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CredentialUpdateParams, BetaClaudeTagBundleCredential> UpdateCall(
        CredentialUpdateParams parameters
    )
    {
        if (parameters.CredentialID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.CredentialID' cannot be null");
        }

        HttpRequest<CredentialUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.credentials.update",
            SpanResourceIds =
            [
                new("anthropic.organization.claude_tag.bundle.id", parameters.BundleID),
                new(
                    "anthropic.organization.claude_tag.bundle.credential.id",
                    parameters.CredentialID
                ),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeTagBundleCredential = await response
                    .Deserialize<BetaClaudeTagBundleCredential>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagBundleCredential.Validate();
                }
                return betaClaudeTagBundleCredential;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagBundleCredential>> Update(
        string credentialID,
        CredentialUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { CredentialID = credentialID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<CredentialListPage>> List(
        CredentialListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CredentialListParams, CredentialListPage> ListCall(
        CredentialListParams parameters
    )
    {
        if (parameters.BundleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.BundleID' cannot be null");
        }

        HttpRequest<CredentialListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.credentials.list",
            SpanResourceIds =
            [
                new("anthropic.organization.claude_tag.bundle.id", parameters.BundleID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<CredentialListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new CredentialListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<CredentialListPage>> List(
        string bundleID,
        CredentialListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagDeletedBundleCredential>> Delete(
        CredentialDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CredentialDeleteParams, BetaClaudeTagDeletedBundleCredential> DeleteCall(
        CredentialDeleteParams parameters
    )
    {
        if (parameters.CredentialID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.CredentialID' cannot be null");
        }

        HttpRequest<CredentialDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.credentials.delete",
            SpanResourceIds =
            [
                new("anthropic.organization.claude_tag.bundle.id", parameters.BundleID),
                new(
                    "anthropic.organization.claude_tag.bundle.credential.id",
                    parameters.CredentialID
                ),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeTagDeletedBundleCredential = await response
                    .Deserialize<BetaClaudeTagDeletedBundleCredential>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagDeletedBundleCredential.Validate();
                }
                return betaClaudeTagDeletedBundleCredential;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagDeletedBundleCredential>> Delete(
        string credentialID,
        CredentialDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Delete(parameters with { CredentialID = credentialID }, cancellationToken);
    }
}
