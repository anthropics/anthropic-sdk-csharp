using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Analytics.UserCostReport;

namespace Anthropic.Services.Beta.Organization.Analytics;

/// <inheritdoc/>
public sealed class UserCostReportService : IUserCostReportService
{
    readonly Lazy<UserCostReportServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IUserCostReportServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IUserCostReportService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new UserCostReportService(this._client.WithOptions(modifier));
    }

    public UserCostReportService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new UserCostReportServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<UserCostReportListPage> List(
        UserCostReportListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class UserCostReportServiceWithRawResponse : IUserCostReportServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IUserCostReportServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new UserCostReportServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public UserCostReportServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UserCostReportListPage>> List(
        UserCostReportListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<UserCostReportListParams, UserCostReportListPage> ListCall(
        UserCostReportListParams parameters
    )
    {
        HttpRequest<UserCostReportListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.analytics.user_cost_report.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<UserCostReportListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new UserCostReportListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }
}
