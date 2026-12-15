using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Plugins;
using Anthropic.Services.Organization.Plugins;

namespace Anthropic.Services.Organization;

/// <inheritdoc/>
public sealed class PluginService : IPluginService
{
    readonly Lazy<PluginServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IPluginServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IPluginService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PluginService(this._client.WithOptions(modifier));
    }

    public PluginService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new PluginServiceWithRawResponse(client.WithRawResponse));
        _versions = new(() => new VersionService(client));
        _installationSettings = new(() => new InstallationSettingService(client));
        _shares = new(() => new ShareService(client));
    }

    readonly Lazy<IVersionService> _versions;
    public IVersionService Versions
    {
        get { return _versions.Value; }
    }

    readonly Lazy<IInstallationSettingService> _installationSettings;
    public IInstallationSettingService InstallationSettings
    {
        get { return _installationSettings.Value; }
    }

    readonly Lazy<IShareService> _shares;
    public IShareService Shares
    {
        get { return _shares.Value; }
    }

    /// <inheritdoc/>
    public async Task<Plugin> Create(
        PluginCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<Plugin> Retrieve(
        PluginRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Plugin> Retrieve(
        string pluginID,
        PluginRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { PluginID = pluginID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Plugin> Update(
        PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Plugin> Update(
        string pluginID,
        PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { PluginID = pluginID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<PluginListPage> List(
        PluginListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<DeletedPlugin> Delete(
        PluginDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<DeletedPlugin> Delete(
        string pluginID,
        PluginDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { PluginID = pluginID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class PluginServiceWithRawResponse : IPluginServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IPluginServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PluginServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public PluginServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _versions = new(() => new VersionServiceWithRawResponse(client));
        _installationSettings = new(() => new InstallationSettingServiceWithRawResponse(client));
        _shares = new(() => new ShareServiceWithRawResponse(client));
    }

    readonly Lazy<IVersionServiceWithRawResponse> _versions;
    public IVersionServiceWithRawResponse Versions
    {
        get { return _versions.Value; }
    }

    readonly Lazy<IInstallationSettingServiceWithRawResponse> _installationSettings;
    public IInstallationSettingServiceWithRawResponse InstallationSettings
    {
        get { return _installationSettings.Value; }
    }

    readonly Lazy<IShareServiceWithRawResponse> _shares;
    public IShareServiceWithRawResponse Shares
    {
        get { return _shares.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Plugin>> Create(
        PluginCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<PluginCreateParams, Plugin> CreateCall(PluginCreateParams parameters)
    {
        HttpRequest<PluginCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.organization.plugins.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var plugin = await response.Deserialize<Plugin>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    plugin.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.plugin.id",
                    plugin,
                    static created => created.ID
                );
                return plugin;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Plugin>> Retrieve(
        PluginRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<PluginRetrieveParams, Plugin> RetrieveCall(PluginRetrieveParams parameters)
    {
        if (parameters.PluginID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.PluginID' cannot be null");
        }

        HttpRequest<PluginRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.plugins.retrieve",
            SpanResourceIds = [new("anthropic.organization.plugin.id", parameters.PluginID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var plugin = await response.Deserialize<Plugin>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    plugin.Validate();
                }
                return plugin;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<Plugin>> Retrieve(
        string pluginID,
        PluginRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { PluginID = pluginID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Plugin>> Update(
        PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<PluginUpdateParams, Plugin> UpdateCall(PluginUpdateParams parameters)
    {
        if (parameters.PluginID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.PluginID' cannot be null");
        }

        HttpRequest<PluginUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.organization.plugins.update",
            SpanResourceIds = [new("anthropic.organization.plugin.id", parameters.PluginID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var plugin = await response.Deserialize<Plugin>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    plugin.Validate();
                }
                return plugin;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<Plugin>> Update(
        string pluginID,
        PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { PluginID = pluginID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PluginListPage>> List(
        PluginListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<PluginListParams, PluginListPage> ListCall(PluginListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<PluginListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.plugins.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<PluginListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new PluginListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<DeletedPlugin>> Delete(
        PluginDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<PluginDeleteParams, DeletedPlugin> DeleteCall(PluginDeleteParams parameters)
    {
        if (parameters.PluginID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.PluginID' cannot be null");
        }

        HttpRequest<PluginDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            SpanName = "anthropic.organization.plugins.delete",
            SpanResourceIds = [new("anthropic.organization.plugin.id", parameters.PluginID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var deletedPlugin = await response
                    .Deserialize<DeletedPlugin>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    deletedPlugin.Validate();
                }
                return deletedPlugin;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<DeletedPlugin>> Delete(
        string pluginID,
        PluginDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { PluginID = pluginID }, cancellationToken);
    }
}
