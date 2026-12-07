using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Analytics.UserUsageReport;

namespace Anthropic.Services.Beta.Organization.Analytics;

/// <inheritdoc/>
public sealed class UserUsageReportService : IUserUsageReportService
{
    readonly Lazy<UserUsageReportServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IUserUsageReportServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IUserUsageReportService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new UserUsageReportService(this._client.WithOptions(modifier));
    }

    public UserUsageReportService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new UserUsageReportServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<UserUsageReportListPage> List(
        UserUsageReportListParams parameters,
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
public sealed class UserUsageReportServiceWithRawResponse : IUserUsageReportServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IUserUsageReportServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new UserUsageReportServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public UserUsageReportServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UserUsageReportListPage>> List(
        UserUsageReportListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<UserUsageReportListParams, UserUsageReportListPage> ListCall(
        UserUsageReportListParams parameters
    )
    {
        HttpRequest<UserUsageReportListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.analytics.user_usage_report.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<UserUsageReportListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new UserUsageReportListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }
}
