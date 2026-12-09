using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ComplianceSettings;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class ComplianceSettingService : IComplianceSettingService
{
    readonly Lazy<ComplianceSettingServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IComplianceSettingServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IComplianceSettingService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ComplianceSettingService(this._client.WithOptions(modifier));
    }

    public ComplianceSettingService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new ComplianceSettingServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BetaComplianceSettings> Retrieve(
        ComplianceSettingRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaComplianceSettings> Update(
        ComplianceSettingUpdateParams parameters,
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
public sealed class ComplianceSettingServiceWithRawResponse
    : IComplianceSettingServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IComplianceSettingServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new ComplianceSettingServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ComplianceSettingServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaComplianceSettings>> Retrieve(
        ComplianceSettingRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ComplianceSettingRetrieveParams, BetaComplianceSettings> RetrieveCall(
        ComplianceSettingRetrieveParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<ComplianceSettingRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.compliance_settings.retrieve",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaComplianceSettings = await response
                    .Deserialize<BetaComplianceSettings>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaComplianceSettings.Validate();
                }
                return betaComplianceSettings;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaComplianceSettings>> Update(
        ComplianceSettingUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ComplianceSettingUpdateParams, BetaComplianceSettings> UpdateCall(
        ComplianceSettingUpdateParams parameters
    )
    {
        HttpRequest<ComplianceSettingUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.compliance_settings.update",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaComplianceSettings = await response
                    .Deserialize<BetaComplianceSettings>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaComplianceSettings.Validate();
                }
                return betaComplianceSettings;
            }
        );
    }
}
