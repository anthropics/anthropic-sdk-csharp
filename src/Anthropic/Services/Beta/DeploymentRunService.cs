using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.DeploymentRuns;

namespace Anthropic.Services.Beta;

/// <inheritdoc/>
public sealed class DeploymentRunService : IDeploymentRunService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "managed-agents-2026-04-01");
    }

    readonly Lazy<DeploymentRunServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IDeploymentRunServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IDeploymentRunService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new DeploymentRunService(this._client.WithOptions(modifier));
    }

    public DeploymentRunService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new DeploymentRunServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsDeploymentRun> Retrieve(
        DeploymentRunRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsDeploymentRun> Retrieve(
        string deploymentRunID,
        DeploymentRunRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                DeploymentRunID = deploymentRunID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<DeploymentRunListPage> List(
        DeploymentRunListParams? parameters = null,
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
public sealed class DeploymentRunServiceWithRawResponse : IDeploymentRunServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IDeploymentRunServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new DeploymentRunServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public DeploymentRunServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsDeploymentRun>> Retrieve(
        DeploymentRunRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DeploymentRunRetrieveParams, BetaManagedAgentsDeploymentRun> RetrieveCall(
        DeploymentRunRetrieveParams parameters
    )
    {
        if (parameters.DeploymentRunID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DeploymentRunID' cannot be null");
        }

        HttpRequest<DeploymentRunRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.deployment_runs.retrieve",
            SpanResourceIds = [new("anthropic.deployment_run.id", parameters.DeploymentRunID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsDeploymentRun = await response
                    .Deserialize<BetaManagedAgentsDeploymentRun>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsDeploymentRun.Validate();
                }
                return betaManagedAgentsDeploymentRun;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsDeploymentRun>> Retrieve(
        string deploymentRunID,
        DeploymentRunRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                DeploymentRunID = deploymentRunID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<DeploymentRunListPage>> List(
        DeploymentRunListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DeploymentRunListParams, DeploymentRunListPage> ListCall(
        DeploymentRunListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<DeploymentRunListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.deployment_runs.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<DeploymentRunListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new DeploymentRunListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }
}
