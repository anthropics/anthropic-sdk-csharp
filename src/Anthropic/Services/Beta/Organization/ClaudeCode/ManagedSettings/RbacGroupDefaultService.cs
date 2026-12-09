using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeCode.ManagedSettings.RbacGroupDefault;

namespace Anthropic.Services.Beta.Organization.ClaudeCode.ManagedSettings;

/// <inheritdoc/>
public sealed class RbacGroupDefaultService : IRbacGroupDefaultService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-claude-code-managed-settings-2026-10-06");
    }

    readonly Lazy<RbacGroupDefaultServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IRbacGroupDefaultServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IRbacGroupDefaultService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RbacGroupDefaultService(this._client.WithOptions(modifier));
    }

    public RbacGroupDefaultService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new RbacGroupDefaultServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeCodeRbacGroupDefaultManagedSettings> Retrieve(
        RbacGroupDefaultRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeCodeRbacGroupDefaultManagedSettings> Update(
        RbacGroupDefaultUpdateParams parameters,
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
public sealed class RbacGroupDefaultServiceWithRawResponse : IRbacGroupDefaultServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IRbacGroupDefaultServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new RbacGroupDefaultServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public RbacGroupDefaultServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeCodeRbacGroupDefaultManagedSettings>> Retrieve(
        RbacGroupDefaultRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        RbacGroupDefaultRetrieveParams,
        BetaClaudeCodeRbacGroupDefaultManagedSettings
    > RetrieveCall(RbacGroupDefaultRetrieveParams? parameters)
    {
        parameters ??= new();

        HttpRequest<RbacGroupDefaultRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName =
                "anthropic.organization.claude_code.managed_settings.rbac_group_default.retrieve",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeCodeRbacGroupDefaultManagedSettings = await response
                    .Deserialize<BetaClaudeCodeRbacGroupDefaultManagedSettings>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeCodeRbacGroupDefaultManagedSettings.Validate();
                }
                return betaClaudeCodeRbacGroupDefaultManagedSettings;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeCodeRbacGroupDefaultManagedSettings>> Update(
        RbacGroupDefaultUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        RbacGroupDefaultUpdateParams,
        BetaClaudeCodeRbacGroupDefaultManagedSettings
    > UpdateCall(RbacGroupDefaultUpdateParams parameters)
    {
        HttpRequest<RbacGroupDefaultUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName =
                "anthropic.organization.claude_code.managed_settings.rbac_group_default.update",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeCodeRbacGroupDefaultManagedSettings = await response
                    .Deserialize<BetaClaudeCodeRbacGroupDefaultManagedSettings>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeCodeRbacGroupDefaultManagedSettings.Validate();
                }
                return betaClaudeCodeRbacGroupDefaultManagedSettings;
            }
        );
    }
}
