using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Organization;
using Anthropic.Services.Organization;

namespace Anthropic.Services;

/// <inheritdoc/>
public sealed class OrganizationService : IOrganizationService
{
    readonly Lazy<OrganizationServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IOrganizationServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IOrganizationService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new OrganizationService(this._client.WithOptions(modifier));
    }

    public OrganizationService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new OrganizationServiceWithRawResponse(client.WithRawResponse)
        );
        _apiKeys = new(() => new ApiKeyService(client));
        _externalKeys = new(() => new ExternalKeyService(client));
        _federation = new(() => new FederationService(client));
        _invites = new(() => new InviteService(client));
        _serviceAccounts = new(() => new ServiceAccountService(client));
        _users = new(() => new UserService(client));
        _workspaces = new(() => new WorkspaceService(client));
        _rateLimits = new(() => new RateLimitService(client));
        _complianceSettings = new(() => new ComplianceSettingService(client));
        _analytics = new(() => new AnalyticsService(client));
        _spendLimits = new(() => new SpendLimitService(client));
        _rbacGroups = new(() => new RbacGroupService(client));
        _rbacRoles = new(() => new RbacRoleService(client));
        _plugins = new(() => new PluginService(client));
        _pluginMarketplaces = new(() => new PluginMarketplaceService(client));
        _telemetryDestinations = new(() => new TelemetryDestinationService(client));
        _academy = new(() => new AcademyService(client));
    }

    readonly Lazy<IApiKeyService> _apiKeys;
    public IApiKeyService ApiKeys
    {
        get { return _apiKeys.Value; }
    }

    readonly Lazy<IExternalKeyService> _externalKeys;
    public IExternalKeyService ExternalKeys
    {
        get { return _externalKeys.Value; }
    }

    readonly Lazy<IFederationService> _federation;
    public IFederationService Federation
    {
        get { return _federation.Value; }
    }

    readonly Lazy<IInviteService> _invites;
    public IInviteService Invites
    {
        get { return _invites.Value; }
    }

    readonly Lazy<IServiceAccountService> _serviceAccounts;
    public IServiceAccountService ServiceAccounts
    {
        get { return _serviceAccounts.Value; }
    }

    readonly Lazy<IUserService> _users;
    public IUserService Users
    {
        get { return _users.Value; }
    }

    readonly Lazy<IWorkspaceService> _workspaces;
    public IWorkspaceService Workspaces
    {
        get { return _workspaces.Value; }
    }

    readonly Lazy<IRateLimitService> _rateLimits;
    public IRateLimitService RateLimits
    {
        get { return _rateLimits.Value; }
    }

    readonly Lazy<IComplianceSettingService> _complianceSettings;
    public IComplianceSettingService ComplianceSettings
    {
        get { return _complianceSettings.Value; }
    }

    readonly Lazy<IAnalyticsService> _analytics;
    public IAnalyticsService Analytics
    {
        get { return _analytics.Value; }
    }

    readonly Lazy<ISpendLimitService> _spendLimits;
    public ISpendLimitService SpendLimits
    {
        get { return _spendLimits.Value; }
    }

    readonly Lazy<IRbacGroupService> _rbacGroups;
    public IRbacGroupService RbacGroups
    {
        get { return _rbacGroups.Value; }
    }

    readonly Lazy<IRbacRoleService> _rbacRoles;
    public IRbacRoleService RbacRoles
    {
        get { return _rbacRoles.Value; }
    }

    readonly Lazy<IPluginService> _plugins;
    public IPluginService Plugins
    {
        get { return _plugins.Value; }
    }

    readonly Lazy<IPluginMarketplaceService> _pluginMarketplaces;
    public IPluginMarketplaceService PluginMarketplaces
    {
        get { return _pluginMarketplaces.Value; }
    }

    readonly Lazy<ITelemetryDestinationService> _telemetryDestinations;
    public ITelemetryDestinationService TelemetryDestinations
    {
        get { return _telemetryDestinations.Value; }
    }

    readonly Lazy<IAcademyService> _academy;
    public IAcademyService Academy
    {
        get { return _academy.Value; }
    }

    /// <inheritdoc/>
    public async Task<OrganizationInfo> Retrieve(
        OrganizationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class OrganizationServiceWithRawResponse : IOrganizationServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IOrganizationServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new OrganizationServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public OrganizationServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _apiKeys = new(() => new ApiKeyServiceWithRawResponse(client));
        _externalKeys = new(() => new ExternalKeyServiceWithRawResponse(client));
        _federation = new(() => new FederationServiceWithRawResponse(client));
        _invites = new(() => new InviteServiceWithRawResponse(client));
        _serviceAccounts = new(() => new ServiceAccountServiceWithRawResponse(client));
        _users = new(() => new UserServiceWithRawResponse(client));
        _workspaces = new(() => new WorkspaceServiceWithRawResponse(client));
        _rateLimits = new(() => new RateLimitServiceWithRawResponse(client));
        _complianceSettings = new(() => new ComplianceSettingServiceWithRawResponse(client));
        _analytics = new(() => new AnalyticsServiceWithRawResponse(client));
        _spendLimits = new(() => new SpendLimitServiceWithRawResponse(client));
        _rbacGroups = new(() => new RbacGroupServiceWithRawResponse(client));
        _rbacRoles = new(() => new RbacRoleServiceWithRawResponse(client));
        _plugins = new(() => new PluginServiceWithRawResponse(client));
        _pluginMarketplaces = new(() => new PluginMarketplaceServiceWithRawResponse(client));
        _telemetryDestinations = new(() => new TelemetryDestinationServiceWithRawResponse(client));
        _academy = new(() => new AcademyServiceWithRawResponse(client));
    }

    readonly Lazy<IApiKeyServiceWithRawResponse> _apiKeys;
    public IApiKeyServiceWithRawResponse ApiKeys
    {
        get { return _apiKeys.Value; }
    }

    readonly Lazy<IExternalKeyServiceWithRawResponse> _externalKeys;
    public IExternalKeyServiceWithRawResponse ExternalKeys
    {
        get { return _externalKeys.Value; }
    }

    readonly Lazy<IFederationServiceWithRawResponse> _federation;
    public IFederationServiceWithRawResponse Federation
    {
        get { return _federation.Value; }
    }

    readonly Lazy<IInviteServiceWithRawResponse> _invites;
    public IInviteServiceWithRawResponse Invites
    {
        get { return _invites.Value; }
    }

    readonly Lazy<IServiceAccountServiceWithRawResponse> _serviceAccounts;
    public IServiceAccountServiceWithRawResponse ServiceAccounts
    {
        get { return _serviceAccounts.Value; }
    }

    readonly Lazy<IUserServiceWithRawResponse> _users;
    public IUserServiceWithRawResponse Users
    {
        get { return _users.Value; }
    }

    readonly Lazy<IWorkspaceServiceWithRawResponse> _workspaces;
    public IWorkspaceServiceWithRawResponse Workspaces
    {
        get { return _workspaces.Value; }
    }

    readonly Lazy<IRateLimitServiceWithRawResponse> _rateLimits;
    public IRateLimitServiceWithRawResponse RateLimits
    {
        get { return _rateLimits.Value; }
    }

    readonly Lazy<IComplianceSettingServiceWithRawResponse> _complianceSettings;
    public IComplianceSettingServiceWithRawResponse ComplianceSettings
    {
        get { return _complianceSettings.Value; }
    }

    readonly Lazy<IAnalyticsServiceWithRawResponse> _analytics;
    public IAnalyticsServiceWithRawResponse Analytics
    {
        get { return _analytics.Value; }
    }

    readonly Lazy<ISpendLimitServiceWithRawResponse> _spendLimits;
    public ISpendLimitServiceWithRawResponse SpendLimits
    {
        get { return _spendLimits.Value; }
    }

    readonly Lazy<IRbacGroupServiceWithRawResponse> _rbacGroups;
    public IRbacGroupServiceWithRawResponse RbacGroups
    {
        get { return _rbacGroups.Value; }
    }

    readonly Lazy<IRbacRoleServiceWithRawResponse> _rbacRoles;
    public IRbacRoleServiceWithRawResponse RbacRoles
    {
        get { return _rbacRoles.Value; }
    }

    readonly Lazy<IPluginServiceWithRawResponse> _plugins;
    public IPluginServiceWithRawResponse Plugins
    {
        get { return _plugins.Value; }
    }

    readonly Lazy<IPluginMarketplaceServiceWithRawResponse> _pluginMarketplaces;
    public IPluginMarketplaceServiceWithRawResponse PluginMarketplaces
    {
        get { return _pluginMarketplaces.Value; }
    }

    readonly Lazy<ITelemetryDestinationServiceWithRawResponse> _telemetryDestinations;
    public ITelemetryDestinationServiceWithRawResponse TelemetryDestinations
    {
        get { return _telemetryDestinations.Value; }
    }

    readonly Lazy<IAcademyServiceWithRawResponse> _academy;
    public IAcademyServiceWithRawResponse Academy
    {
        get { return _academy.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<OrganizationInfo>> Retrieve(
        OrganizationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<OrganizationRetrieveParams, OrganizationInfo> RetrieveCall(
        OrganizationRetrieveParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<OrganizationRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.retrieve",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var organizationInfo = await response
                    .Deserialize<OrganizationInfo>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    organizationInfo.Validate();
                }
                return organizationInfo;
            }
        );
    }
}
