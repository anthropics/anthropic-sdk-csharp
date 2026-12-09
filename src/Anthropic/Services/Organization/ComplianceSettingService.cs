using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Organization.ComplianceSettings;

namespace Anthropic.Services.Organization;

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
    public async Task<OrganizationComplianceSettings> Retrieve(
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
    public async Task<OrganizationComplianceSettings> Update(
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
    public async Task<HttpResponse<OrganizationComplianceSettings>> Retrieve(
        ComplianceSettingRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ComplianceSettingRetrieveParams, OrganizationComplianceSettings> RetrieveCall(
        ComplianceSettingRetrieveParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<ComplianceSettingRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.compliance_settings.retrieve",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var organizationComplianceSettings = await response
                    .Deserialize<OrganizationComplianceSettings>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    organizationComplianceSettings.Validate();
                }
                return organizationComplianceSettings;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<OrganizationComplianceSettings>> Update(
        ComplianceSettingUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ComplianceSettingUpdateParams, OrganizationComplianceSettings> UpdateCall(
        ComplianceSettingUpdateParams parameters
    )
    {
        HttpRequest<ComplianceSettingUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.organization.compliance_settings.update",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var organizationComplianceSettings = await response
                    .Deserialize<OrganizationComplianceSettings>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    organizationComplianceSettings.Validate();
                }
                return organizationComplianceSettings;
            }
        );
    }
}
