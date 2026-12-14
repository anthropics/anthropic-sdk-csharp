using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Plugins.InstallationSettings;

namespace Anthropic.Services.Beta.Organization.Plugins;

/// <inheritdoc/>
public sealed class InstallationSettingService : IInstallationSettingService
{
    readonly Lazy<InstallationSettingServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IInstallationSettingServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IInstallationSettingService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new InstallationSettingService(this._client.WithOptions(modifier));
    }

    public InstallationSettingService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new InstallationSettingServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BetaPluginInstallationSetting> Update(
        InstallationSettingUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaPluginInstallationSetting> Update(
        string target,
        InstallationSettingUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { Target = target }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<InstallationSettingListPage> List(
        InstallationSettingListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<InstallationSettingListPage> List(
        string pluginID,
        InstallationSettingListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { PluginID = pluginID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaDeletedPluginInstallationSetting> Remove(
        InstallationSettingRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RemoveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaDeletedPluginInstallationSetting> Remove(
        string target,
        InstallationSettingRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Remove(parameters with { Target = target }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class InstallationSettingServiceWithRawResponse
    : IInstallationSettingServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IInstallationSettingServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new InstallationSettingServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public InstallationSettingServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaPluginInstallationSetting>> Update(
        InstallationSettingUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<InstallationSettingUpdateParams, BetaPluginInstallationSetting> UpdateCall(
        InstallationSettingUpdateParams parameters
    )
    {
        if (parameters.Target == null)
        {
            throw new AnthropicInvalidDataException("'parameters.Target' cannot be null");
        }

        HttpRequest<InstallationSettingUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.plugins.installation_settings.update",
            SpanResourceIds =
            [
                new("anthropic.organization.plugin.id", parameters.PluginID),
                new("anthropic.organization.plugin.installation_setting.id", parameters.Target),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaPluginInstallationSetting = await response
                    .Deserialize<BetaPluginInstallationSetting>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaPluginInstallationSetting.Validate();
                }
                return betaPluginInstallationSetting;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaPluginInstallationSetting>> Update(
        string target,
        InstallationSettingUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { Target = target }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<InstallationSettingListPage>> List(
        InstallationSettingListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<InstallationSettingListParams, InstallationSettingListPage> ListCall(
        InstallationSettingListParams parameters
    )
    {
        if (parameters.PluginID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.PluginID' cannot be null");
        }

        HttpRequest<InstallationSettingListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.plugins.installation_settings.list",
            SpanResourceIds = [new("anthropic.organization.plugin.id", parameters.PluginID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<InstallationSettingListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new InstallationSettingListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<InstallationSettingListPage>> List(
        string pluginID,
        InstallationSettingListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { PluginID = pluginID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaDeletedPluginInstallationSetting>> Remove(
        InstallationSettingRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RemoveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        InstallationSettingRemoveParams,
        BetaDeletedPluginInstallationSetting
    > RemoveCall(InstallationSettingRemoveParams parameters)
    {
        if (parameters.Target == null)
        {
            throw new AnthropicInvalidDataException("'parameters.Target' cannot be null");
        }

        HttpRequest<InstallationSettingRemoveParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.plugins.installation_settings.remove",
            SpanResourceIds =
            [
                new("anthropic.organization.plugin.id", parameters.PluginID),
                new("anthropic.organization.plugin.installation_setting.id", parameters.Target),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaDeletedPluginInstallationSetting = await response
                    .Deserialize<BetaDeletedPluginInstallationSetting>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaDeletedPluginInstallationSetting.Validate();
                }
                return betaDeletedPluginInstallationSetting;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaDeletedPluginInstallationSetting>> Remove(
        string target,
        InstallationSettingRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Remove(parameters with { Target = target }, cancellationToken);
    }
}
