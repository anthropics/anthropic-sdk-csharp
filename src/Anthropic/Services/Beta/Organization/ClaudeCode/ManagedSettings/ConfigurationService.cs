using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeCode.ManagedSettings.Configuration;

namespace Anthropic.Services.Beta.Organization.ClaudeCode.ManagedSettings;

/// <inheritdoc/>
public sealed class ConfigurationService : IConfigurationService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-claude-code-managed-settings-2026-10-06");
    }

    readonly Lazy<ConfigurationServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IConfigurationServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IConfigurationService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ConfigurationService(this._client.WithOptions(modifier));
    }

    public ConfigurationService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new ConfigurationServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeCodeManagedSettingsConfiguration> Retrieve(
        ConfigurationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeCodeManagedSettingsConfiguration> Update(
        ConfigurationUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class ConfigurationServiceWithRawResponse : IConfigurationServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IConfigurationServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new ConfigurationServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ConfigurationServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeCodeManagedSettingsConfiguration>> Retrieve(
        ConfigurationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        ConfigurationRetrieveParams,
        BetaClaudeCodeManagedSettingsConfiguration
    > RetrieveCall(ConfigurationRetrieveParams? parameters)
    {
        parameters ??= new();

        HttpRequest<ConfigurationRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_code.managed_settings.configuration.retrieve",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeCodeManagedSettingsConfiguration = await response
                    .Deserialize<BetaClaudeCodeManagedSettingsConfiguration>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeCodeManagedSettingsConfiguration.Validate();
                }
                return betaClaudeCodeManagedSettingsConfiguration;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeCodeManagedSettingsConfiguration>> Update(
        ConfigurationUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        ConfigurationUpdateParams,
        BetaClaudeCodeManagedSettingsConfiguration
    > UpdateCall(ConfigurationUpdateParams? parameters)
    {
        parameters ??= new();

        HttpRequest<ConfigurationUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_code.managed_settings.configuration.update",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeCodeManagedSettingsConfiguration = await response
                    .Deserialize<BetaClaudeCodeManagedSettingsConfiguration>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeCodeManagedSettingsConfiguration.Validate();
                }
                return betaClaudeCodeManagedSettingsConfiguration;
            }
        );
    }
}
