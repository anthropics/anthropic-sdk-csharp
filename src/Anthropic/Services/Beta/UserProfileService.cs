using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.UserProfiles;
using Anthropic.Services.Beta.UserProfiles;

namespace Anthropic.Services.Beta;

/// <inheritdoc/>
public sealed class UserProfileService : IUserProfileService
{
    readonly Lazy<UserProfileServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IUserProfileServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IUserProfileService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new UserProfileService(this._client.WithOptions(modifier));
    }

    public UserProfileService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new UserProfileServiceWithRawResponse(client.WithRawResponse));
        _actionUrls = new(() => new ActionUrlService(client));
        _eligibilityLists = new(() => new EligibilityListService(client));
        _providers = new(() => new ProviderService(client));
    }

    readonly Lazy<IActionUrlService> _actionUrls;
    public IActionUrlService ActionUrls
    {
        get { return _actionUrls.Value; }
    }

    readonly Lazy<IEligibilityListService> _eligibilityLists;
    public IEligibilityListService EligibilityLists
    {
        get { return _eligibilityLists.Value; }
    }

    readonly Lazy<IProviderService> _providers;
    public IProviderService Providers
    {
        get { return _providers.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaUserProfile> Create(
        UserProfileCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaUserProfile> Retrieve(
        UserProfileRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaUserProfile> Retrieve(
        string userProfileID,
        UserProfileRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { UserProfileID = userProfileID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaUserProfile> Update(
        UserProfileUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaUserProfile> Update(
        string userProfileID,
        UserProfileUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { UserProfileID = userProfileID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<UserProfileListPage> List(
        UserProfileListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaDeletedUserProfile> Delete(
        UserProfileDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaDeletedUserProfile> Delete(
        string userProfileID,
        UserProfileDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { UserProfileID = userProfileID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaUserProfileEnrollmentUrl> CreateEnrollmentUrl(
        UserProfileCreateEnrollmentUrlParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateEnrollmentUrlCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaUserProfileEnrollmentUrl> CreateEnrollmentUrl(
        string userProfileID,
        UserProfileCreateEnrollmentUrlParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.CreateEnrollmentUrl(
            parameters with
            {
                UserProfileID = userProfileID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class UserProfileServiceWithRawResponse : IUserProfileServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IUserProfileServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new UserProfileServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public UserProfileServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _actionUrls = new(() => new ActionUrlServiceWithRawResponse(client));
        _eligibilityLists = new(() => new EligibilityListServiceWithRawResponse(client));
        _providers = new(() => new ProviderServiceWithRawResponse(client));
    }

    readonly Lazy<IActionUrlServiceWithRawResponse> _actionUrls;
    public IActionUrlServiceWithRawResponse ActionUrls
    {
        get { return _actionUrls.Value; }
    }

    readonly Lazy<IEligibilityListServiceWithRawResponse> _eligibilityLists;
    public IEligibilityListServiceWithRawResponse EligibilityLists
    {
        get { return _eligibilityLists.Value; }
    }

    readonly Lazy<IProviderServiceWithRawResponse> _providers;
    public IProviderServiceWithRawResponse Providers
    {
        get { return _providers.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaUserProfile>> Create(
        UserProfileCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<UserProfileCreateParams, BetaUserProfile> CreateCall(
        UserProfileCreateParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<UserProfileCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.user_profiles.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaUserProfile = await response
                    .Deserialize<BetaUserProfile>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaUserProfile.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.user_profile.id",
                    betaUserProfile,
                    static created => created.ID
                );
                return betaUserProfile;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaUserProfile>> Retrieve(
        UserProfileRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<UserProfileRetrieveParams, BetaUserProfile> RetrieveCall(
        UserProfileRetrieveParams parameters
    )
    {
        if (parameters.UserProfileID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.UserProfileID' cannot be null");
        }

        HttpRequest<UserProfileRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.user_profiles.retrieve",
            SpanResourceIds = [new("anthropic.user_profile.id", parameters.UserProfileID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaUserProfile = await response
                    .Deserialize<BetaUserProfile>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaUserProfile.Validate();
                }
                return betaUserProfile;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaUserProfile>> Retrieve(
        string userProfileID,
        UserProfileRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { UserProfileID = userProfileID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaUserProfile>> Update(
        UserProfileUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<UserProfileUpdateParams, BetaUserProfile> UpdateCall(
        UserProfileUpdateParams parameters
    )
    {
        if (parameters.UserProfileID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.UserProfileID' cannot be null");
        }

        HttpRequest<UserProfileUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.user_profiles.update",
            SpanResourceIds = [new("anthropic.user_profile.id", parameters.UserProfileID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaUserProfile = await response
                    .Deserialize<BetaUserProfile>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaUserProfile.Validate();
                }
                return betaUserProfile;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaUserProfile>> Update(
        string userProfileID,
        UserProfileUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { UserProfileID = userProfileID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UserProfileListPage>> List(
        UserProfileListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<UserProfileListParams, UserProfileListPage> ListCall(
        UserProfileListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<UserProfileListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.user_profiles.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<UserProfileListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new UserProfileListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaDeletedUserProfile>> Delete(
        UserProfileDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<UserProfileDeleteParams, BetaDeletedUserProfile> DeleteCall(
        UserProfileDeleteParams parameters
    )
    {
        if (parameters.UserProfileID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.UserProfileID' cannot be null");
        }

        HttpRequest<UserProfileDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.user_profiles.delete",
            SpanResourceIds = [new("anthropic.user_profile.id", parameters.UserProfileID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaDeletedUserProfile = await response
                    .Deserialize<BetaDeletedUserProfile>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaDeletedUserProfile.Validate();
                }
                return betaDeletedUserProfile;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaDeletedUserProfile>> Delete(
        string userProfileID,
        UserProfileDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { UserProfileID = userProfileID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaUserProfileEnrollmentUrl>> CreateEnrollmentUrl(
        UserProfileCreateEnrollmentUrlParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateEnrollmentUrlCall(parameters)
            .Send(cancellationToken)
            .ConfigureAwait(false);
    }

    internal HttpCall<
        UserProfileCreateEnrollmentUrlParams,
        BetaUserProfileEnrollmentUrl
    > CreateEnrollmentUrlCall(UserProfileCreateEnrollmentUrlParams parameters)
    {
        if (parameters.UserProfileID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.UserProfileID' cannot be null");
        }

        HttpRequest<UserProfileCreateEnrollmentUrlParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.user_profiles.create_enrollment_url",
            SpanResourceIds = [new("anthropic.user_profile.id", parameters.UserProfileID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaUserProfileEnrollmentUrl = await response
                    .Deserialize<BetaUserProfileEnrollmentUrl>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaUserProfileEnrollmentUrl.Validate();
                }
                return betaUserProfileEnrollmentUrl;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaUserProfileEnrollmentUrl>> CreateEnrollmentUrl(
        string userProfileID,
        UserProfileCreateEnrollmentUrlParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.CreateEnrollmentUrl(
            parameters with
            {
                UserProfileID = userProfileID,
            },
            cancellationToken
        );
    }
}
