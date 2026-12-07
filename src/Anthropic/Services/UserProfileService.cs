using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.UserProfiles;
using Anthropic.Services.UserProfiles;

namespace Anthropic.Services;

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
    }

    readonly Lazy<IActionUrlService> _actionUrls;
    public IActionUrlService ActionUrls
    {
        get { return _actionUrls.Value; }
    }

    /// <inheritdoc/>
    public async Task<UserProfile> Create(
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
    public async Task<UserProfile> Retrieve(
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
    public Task<UserProfile> Retrieve(
        string userProfileID,
        UserProfileRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { UserProfileID = userProfileID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<UserProfile> Update(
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
    public Task<UserProfile> Update(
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
    public async Task<DeletedUserProfile> Delete(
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
    public Task<DeletedUserProfile> Delete(
        string userProfileID,
        UserProfileDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { UserProfileID = userProfileID }, cancellationToken);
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
    }

    readonly Lazy<IActionUrlServiceWithRawResponse> _actionUrls;
    public IActionUrlServiceWithRawResponse ActionUrls
    {
        get { return _actionUrls.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UserProfile>> Create(
        UserProfileCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<UserProfileCreateParams, UserProfile> CreateCall(
        UserProfileCreateParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<UserProfileCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.user_profiles.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var userProfile = await response
                    .Deserialize<UserProfile>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    userProfile.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.user_profile.id",
                    userProfile,
                    static created => created.ID
                );
                return userProfile;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UserProfile>> Retrieve(
        UserProfileRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<UserProfileRetrieveParams, UserProfile> RetrieveCall(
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
            SpanName = "anthropic.user_profiles.retrieve",
            SpanResourceIds = [new("anthropic.user_profile.id", parameters.UserProfileID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var userProfile = await response
                    .Deserialize<UserProfile>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    userProfile.Validate();
                }
                return userProfile;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<UserProfile>> Retrieve(
        string userProfileID,
        UserProfileRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { UserProfileID = userProfileID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UserProfile>> Update(
        UserProfileUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<UserProfileUpdateParams, UserProfile> UpdateCall(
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
            SpanName = "anthropic.user_profiles.update",
            SpanResourceIds = [new("anthropic.user_profile.id", parameters.UserProfileID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var userProfile = await response
                    .Deserialize<UserProfile>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    userProfile.Validate();
                }
                return userProfile;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<UserProfile>> Update(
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
    public async Task<HttpResponse<DeletedUserProfile>> Delete(
        UserProfileDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<UserProfileDeleteParams, DeletedUserProfile> DeleteCall(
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
            SpanName = "anthropic.user_profiles.delete",
            SpanResourceIds = [new("anthropic.user_profile.id", parameters.UserProfileID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var deletedUserProfile = await response
                    .Deserialize<DeletedUserProfile>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    deletedUserProfile.Validate();
                }
                return deletedUserProfile;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<DeletedUserProfile>> Delete(
        string userProfileID,
        UserProfileDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { UserProfileID = userProfileID }, cancellationToken);
    }
}
