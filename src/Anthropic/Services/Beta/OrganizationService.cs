using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization;
using Organization = Anthropic.Services.Beta.Organization;

namespace Anthropic.Services.Beta;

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
        _apiKeys = new(() => new Organization::ApiKeyService(client));
        _externalKeys = new(() => new Organization::ExternalKeyService(client));
        _federation = new(() => new Organization::FederationService(client));
        _invites = new(() => new Organization::InviteService(client));
        _serviceAccounts = new(() => new Organization::ServiceAccountService(client));
        _externalStorage = new(() => new Organization::ExternalStorageService(client));
        _providers = new(() => new Organization::ProviderService(client));
        _users = new(() => new Organization::UserService(client));
        _workspaces = new(() => new Organization::WorkspaceService(client));
        _rateLimits = new(() => new Organization::RateLimitService(client));
        _complianceSettings = new(() => new Organization::ComplianceSettingService(client));
        _ipAllowlist = new(() => new Organization::IPAllowlistService(client));
        _analytics = new(() => new Organization::AnalyticsService(client));
        _spendLimits = new(() => new Organization::SpendLimitService(client));
        _rbacGroups = new(() => new Organization::RbacGroupService(client));
        _rbacRoles = new(() => new Organization::RbacRoleService(client));
        _plugins = new(() => new Organization::PluginService(client));
        _pluginMarketplaces = new(() => new Organization::PluginMarketplaceService(client));
        _academy = new(() => new Organization::AcademyService(client));
        _connectors = new(() => new Organization::ConnectorService(client));
        _connectorRequests = new(() => new Organization::ConnectorRequestService(client));
        _connectorRequestBlocks = new(() => new Organization::ConnectorRequestBlockService(client));
        _telemetryDestinations = new(() => new Organization::TelemetryDestinationService(client));
        _webhooks = new(() => new Organization::WebhookService(client));
        _apps = new(() => new Organization::AppService(client));
        _claudeCode = new(() => new Organization::ClaudeCodeService(client));
        _claudeTag = new(() => new Organization::ClaudeTagService(client));
    }

    readonly Lazy<Organization::IApiKeyService> _apiKeys;
    public Organization::IApiKeyService ApiKeys
    {
        get { return _apiKeys.Value; }
    }

    readonly Lazy<Organization::IExternalKeyService> _externalKeys;
    public Organization::IExternalKeyService ExternalKeys
    {
        get { return _externalKeys.Value; }
    }

    readonly Lazy<Organization::IFederationService> _federation;
    public Organization::IFederationService Federation
    {
        get { return _federation.Value; }
    }

    readonly Lazy<Organization::IInviteService> _invites;
    public Organization::IInviteService Invites
    {
        get { return _invites.Value; }
    }

    readonly Lazy<Organization::IServiceAccountService> _serviceAccounts;
    public Organization::IServiceAccountService ServiceAccounts
    {
        get { return _serviceAccounts.Value; }
    }

    readonly Lazy<Organization::IExternalStorageService> _externalStorage;
    public Organization::IExternalStorageService ExternalStorage
    {
        get { return _externalStorage.Value; }
    }

    readonly Lazy<Organization::IProviderService> _providers;
    public Organization::IProviderService Providers
    {
        get { return _providers.Value; }
    }

    readonly Lazy<Organization::IUserService> _users;
    public Organization::IUserService Users
    {
        get { return _users.Value; }
    }

    readonly Lazy<Organization::IWorkspaceService> _workspaces;
    public Organization::IWorkspaceService Workspaces
    {
        get { return _workspaces.Value; }
    }

    readonly Lazy<Organization::IRateLimitService> _rateLimits;
    public Organization::IRateLimitService RateLimits
    {
        get { return _rateLimits.Value; }
    }

    readonly Lazy<Organization::IComplianceSettingService> _complianceSettings;
    public Organization::IComplianceSettingService ComplianceSettings
    {
        get { return _complianceSettings.Value; }
    }

    readonly Lazy<Organization::IIPAllowlistService> _ipAllowlist;
    public Organization::IIPAllowlistService IPAllowlist
    {
        get { return _ipAllowlist.Value; }
    }

    readonly Lazy<Organization::IAnalyticsService> _analytics;
    public Organization::IAnalyticsService Analytics
    {
        get { return _analytics.Value; }
    }

    readonly Lazy<Organization::ISpendLimitService> _spendLimits;
    public Organization::ISpendLimitService SpendLimits
    {
        get { return _spendLimits.Value; }
    }

    readonly Lazy<Organization::IRbacGroupService> _rbacGroups;
    public Organization::IRbacGroupService RbacGroups
    {
        get { return _rbacGroups.Value; }
    }

    readonly Lazy<Organization::IRbacRoleService> _rbacRoles;
    public Organization::IRbacRoleService RbacRoles
    {
        get { return _rbacRoles.Value; }
    }

    readonly Lazy<Organization::IPluginService> _plugins;
    public Organization::IPluginService Plugins
    {
        get { return _plugins.Value; }
    }

    readonly Lazy<Organization::IPluginMarketplaceService> _pluginMarketplaces;
    public Organization::IPluginMarketplaceService PluginMarketplaces
    {
        get { return _pluginMarketplaces.Value; }
    }

    readonly Lazy<Organization::IAcademyService> _academy;
    public Organization::IAcademyService Academy
    {
        get { return _academy.Value; }
    }

    readonly Lazy<Organization::IConnectorService> _connectors;
    public Organization::IConnectorService Connectors
    {
        get { return _connectors.Value; }
    }

    readonly Lazy<Organization::IConnectorRequestService> _connectorRequests;
    public Organization::IConnectorRequestService ConnectorRequests
    {
        get { return _connectorRequests.Value; }
    }

    readonly Lazy<Organization::IConnectorRequestBlockService> _connectorRequestBlocks;
    public Organization::IConnectorRequestBlockService ConnectorRequestBlocks
    {
        get { return _connectorRequestBlocks.Value; }
    }

    readonly Lazy<Organization::ITelemetryDestinationService> _telemetryDestinations;
    public Organization::ITelemetryDestinationService TelemetryDestinations
    {
        get { return _telemetryDestinations.Value; }
    }

    readonly Lazy<Organization::IWebhookService> _webhooks;
    public Organization::IWebhookService Webhooks
    {
        get { return _webhooks.Value; }
    }

    readonly Lazy<Organization::IAppService> _apps;
    public Organization::IAppService Apps
    {
        get { return _apps.Value; }
    }

    readonly Lazy<Organization::IClaudeCodeService> _claudeCode;
    public Organization::IClaudeCodeService ClaudeCode
    {
        get { return _claudeCode.Value; }
    }

    readonly Lazy<Organization::IClaudeTagService> _claudeTag;
    public Organization::IClaudeTagService ClaudeTag
    {
        get { return _claudeTag.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaOrganization> Retrieve(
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

        _apiKeys = new(() => new Organization::ApiKeyServiceWithRawResponse(client));
        _externalKeys = new(() => new Organization::ExternalKeyServiceWithRawResponse(client));
        _federation = new(() => new Organization::FederationServiceWithRawResponse(client));
        _invites = new(() => new Organization::InviteServiceWithRawResponse(client));
        _serviceAccounts = new(() =>
            new Organization::ServiceAccountServiceWithRawResponse(client)
        );
        _externalStorage = new(() =>
            new Organization::ExternalStorageServiceWithRawResponse(client)
        );
        _providers = new(() => new Organization::ProviderServiceWithRawResponse(client));
        _users = new(() => new Organization::UserServiceWithRawResponse(client));
        _workspaces = new(() => new Organization::WorkspaceServiceWithRawResponse(client));
        _rateLimits = new(() => new Organization::RateLimitServiceWithRawResponse(client));
        _complianceSettings = new(() =>
            new Organization::ComplianceSettingServiceWithRawResponse(client)
        );
        _ipAllowlist = new(() => new Organization::IPAllowlistServiceWithRawResponse(client));
        _analytics = new(() => new Organization::AnalyticsServiceWithRawResponse(client));
        _spendLimits = new(() => new Organization::SpendLimitServiceWithRawResponse(client));
        _rbacGroups = new(() => new Organization::RbacGroupServiceWithRawResponse(client));
        _rbacRoles = new(() => new Organization::RbacRoleServiceWithRawResponse(client));
        _plugins = new(() => new Organization::PluginServiceWithRawResponse(client));
        _pluginMarketplaces = new(() =>
            new Organization::PluginMarketplaceServiceWithRawResponse(client)
        );
        _academy = new(() => new Organization::AcademyServiceWithRawResponse(client));
        _connectors = new(() => new Organization::ConnectorServiceWithRawResponse(client));
        _connectorRequests = new(() =>
            new Organization::ConnectorRequestServiceWithRawResponse(client)
        );
        _connectorRequestBlocks = new(() =>
            new Organization::ConnectorRequestBlockServiceWithRawResponse(client)
        );
        _telemetryDestinations = new(() =>
            new Organization::TelemetryDestinationServiceWithRawResponse(client)
        );
        _webhooks = new(() => new Organization::WebhookServiceWithRawResponse(client));
        _apps = new(() => new Organization::AppServiceWithRawResponse(client));
        _claudeCode = new(() => new Organization::ClaudeCodeServiceWithRawResponse(client));
        _claudeTag = new(() => new Organization::ClaudeTagServiceWithRawResponse(client));
    }

    readonly Lazy<Organization::IApiKeyServiceWithRawResponse> _apiKeys;
    public Organization::IApiKeyServiceWithRawResponse ApiKeys
    {
        get { return _apiKeys.Value; }
    }

    readonly Lazy<Organization::IExternalKeyServiceWithRawResponse> _externalKeys;
    public Organization::IExternalKeyServiceWithRawResponse ExternalKeys
    {
        get { return _externalKeys.Value; }
    }

    readonly Lazy<Organization::IFederationServiceWithRawResponse> _federation;
    public Organization::IFederationServiceWithRawResponse Federation
    {
        get { return _federation.Value; }
    }

    readonly Lazy<Organization::IInviteServiceWithRawResponse> _invites;
    public Organization::IInviteServiceWithRawResponse Invites
    {
        get { return _invites.Value; }
    }

    readonly Lazy<Organization::IServiceAccountServiceWithRawResponse> _serviceAccounts;
    public Organization::IServiceAccountServiceWithRawResponse ServiceAccounts
    {
        get { return _serviceAccounts.Value; }
    }

    readonly Lazy<Organization::IExternalStorageServiceWithRawResponse> _externalStorage;
    public Organization::IExternalStorageServiceWithRawResponse ExternalStorage
    {
        get { return _externalStorage.Value; }
    }

    readonly Lazy<Organization::IProviderServiceWithRawResponse> _providers;
    public Organization::IProviderServiceWithRawResponse Providers
    {
        get { return _providers.Value; }
    }

    readonly Lazy<Organization::IUserServiceWithRawResponse> _users;
    public Organization::IUserServiceWithRawResponse Users
    {
        get { return _users.Value; }
    }

    readonly Lazy<Organization::IWorkspaceServiceWithRawResponse> _workspaces;
    public Organization::IWorkspaceServiceWithRawResponse Workspaces
    {
        get { return _workspaces.Value; }
    }

    readonly Lazy<Organization::IRateLimitServiceWithRawResponse> _rateLimits;
    public Organization::IRateLimitServiceWithRawResponse RateLimits
    {
        get { return _rateLimits.Value; }
    }

    readonly Lazy<Organization::IComplianceSettingServiceWithRawResponse> _complianceSettings;
    public Organization::IComplianceSettingServiceWithRawResponse ComplianceSettings
    {
        get { return _complianceSettings.Value; }
    }

    readonly Lazy<Organization::IIPAllowlistServiceWithRawResponse> _ipAllowlist;
    public Organization::IIPAllowlistServiceWithRawResponse IPAllowlist
    {
        get { return _ipAllowlist.Value; }
    }

    readonly Lazy<Organization::IAnalyticsServiceWithRawResponse> _analytics;
    public Organization::IAnalyticsServiceWithRawResponse Analytics
    {
        get { return _analytics.Value; }
    }

    readonly Lazy<Organization::ISpendLimitServiceWithRawResponse> _spendLimits;
    public Organization::ISpendLimitServiceWithRawResponse SpendLimits
    {
        get { return _spendLimits.Value; }
    }

    readonly Lazy<Organization::IRbacGroupServiceWithRawResponse> _rbacGroups;
    public Organization::IRbacGroupServiceWithRawResponse RbacGroups
    {
        get { return _rbacGroups.Value; }
    }

    readonly Lazy<Organization::IRbacRoleServiceWithRawResponse> _rbacRoles;
    public Organization::IRbacRoleServiceWithRawResponse RbacRoles
    {
        get { return _rbacRoles.Value; }
    }

    readonly Lazy<Organization::IPluginServiceWithRawResponse> _plugins;
    public Organization::IPluginServiceWithRawResponse Plugins
    {
        get { return _plugins.Value; }
    }

    readonly Lazy<Organization::IPluginMarketplaceServiceWithRawResponse> _pluginMarketplaces;
    public Organization::IPluginMarketplaceServiceWithRawResponse PluginMarketplaces
    {
        get { return _pluginMarketplaces.Value; }
    }

    readonly Lazy<Organization::IAcademyServiceWithRawResponse> _academy;
    public Organization::IAcademyServiceWithRawResponse Academy
    {
        get { return _academy.Value; }
    }

    readonly Lazy<Organization::IConnectorServiceWithRawResponse> _connectors;
    public Organization::IConnectorServiceWithRawResponse Connectors
    {
        get { return _connectors.Value; }
    }

    readonly Lazy<Organization::IConnectorRequestServiceWithRawResponse> _connectorRequests;
    public Organization::IConnectorRequestServiceWithRawResponse ConnectorRequests
    {
        get { return _connectorRequests.Value; }
    }

    readonly Lazy<Organization::IConnectorRequestBlockServiceWithRawResponse> _connectorRequestBlocks;
    public Organization::IConnectorRequestBlockServiceWithRawResponse ConnectorRequestBlocks
    {
        get { return _connectorRequestBlocks.Value; }
    }

    readonly Lazy<Organization::ITelemetryDestinationServiceWithRawResponse> _telemetryDestinations;
    public Organization::ITelemetryDestinationServiceWithRawResponse TelemetryDestinations
    {
        get { return _telemetryDestinations.Value; }
    }

    readonly Lazy<Organization::IWebhookServiceWithRawResponse> _webhooks;
    public Organization::IWebhookServiceWithRawResponse Webhooks
    {
        get { return _webhooks.Value; }
    }

    readonly Lazy<Organization::IAppServiceWithRawResponse> _apps;
    public Organization::IAppServiceWithRawResponse Apps
    {
        get { return _apps.Value; }
    }

    readonly Lazy<Organization::IClaudeCodeServiceWithRawResponse> _claudeCode;
    public Organization::IClaudeCodeServiceWithRawResponse ClaudeCode
    {
        get { return _claudeCode.Value; }
    }

    readonly Lazy<Organization::IClaudeTagServiceWithRawResponse> _claudeTag;
    public Organization::IClaudeTagServiceWithRawResponse ClaudeTag
    {
        get { return _claudeTag.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaOrganization>> Retrieve(
        OrganizationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<OrganizationRetrieveParams, BetaOrganization> RetrieveCall(
        OrganizationRetrieveParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<OrganizationRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.retrieve",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaOrganization = await response
                    .Deserialize<BetaOrganization>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaOrganization.Validate();
                }
                return betaOrganization;
            }
        );
    }
}
