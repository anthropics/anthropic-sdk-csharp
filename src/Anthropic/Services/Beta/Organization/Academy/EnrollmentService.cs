using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Academy.Enrollments;

namespace Anthropic.Services.Beta.Organization.Academy;

/// <inheritdoc/>
public sealed class EnrollmentService : IEnrollmentService
{
    readonly Lazy<EnrollmentServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IEnrollmentServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IEnrollmentService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new EnrollmentService(this._client.WithOptions(modifier));
    }

    public EnrollmentService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new EnrollmentServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<EnrollmentListPage> List(
        EnrollmentListParams? parameters = null,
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
public sealed class EnrollmentServiceWithRawResponse : IEnrollmentServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IEnrollmentServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new EnrollmentServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public EnrollmentServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<EnrollmentListPage>> List(
        EnrollmentListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<EnrollmentListParams, EnrollmentListPage> ListCall(
        EnrollmentListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<EnrollmentListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.academy.enrollments.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<EnrollmentListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new EnrollmentListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }
}
