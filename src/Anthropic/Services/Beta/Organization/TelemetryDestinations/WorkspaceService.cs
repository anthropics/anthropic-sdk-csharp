using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.TelemetryDestinations.Workspaces;

namespace Anthropic.Services.Beta.Organization.TelemetryDestinations;

/// <inheritdoc/>
public sealed class WorkspaceService : IWorkspaceService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "telemetry-destinations-2026-08-11");
    }

    readonly Lazy<WorkspaceServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IWorkspaceServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IWorkspaceService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new WorkspaceService(this._client.WithOptions(modifier));
    }

    public WorkspaceService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new WorkspaceServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<WorkspaceListPage> List(
        WorkspaceListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<WorkspaceListPage> List(
        string destinationID,
        WorkspaceListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { DestinationID = destinationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaTelemetryDestinationWorkspace> Add(
        WorkspaceAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.AddCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaTelemetryDestinationWorkspace> Add(
        string workspaceID,
        WorkspaceAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Add(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaDeletedTelemetryDestinationWorkspace> Remove(
        WorkspaceRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RemoveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaDeletedTelemetryDestinationWorkspace> Remove(
        string workspaceID,
        WorkspaceRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Remove(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class WorkspaceServiceWithRawResponse : IWorkspaceServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IWorkspaceServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new WorkspaceServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public WorkspaceServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<WorkspaceListPage>> List(
        WorkspaceListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<WorkspaceListParams, WorkspaceListPage> ListCall(
        WorkspaceListParams parameters
    )
    {
        if (parameters.DestinationID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DestinationID' cannot be null");
        }

        HttpRequest<WorkspaceListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.telemetry_destinations.workspaces.list",
            SpanResourceIds =
            [
                new("anthropic.organization.telemetry_destination.id", parameters.DestinationID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<WorkspaceListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new WorkspaceListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<WorkspaceListPage>> List(
        string destinationID,
        WorkspaceListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { DestinationID = destinationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaTelemetryDestinationWorkspace>> Add(
        WorkspaceAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.AddCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<WorkspaceAddParams, BetaTelemetryDestinationWorkspace> AddCall(
        WorkspaceAddParams parameters
    )
    {
        if (parameters.WorkspaceID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.WorkspaceID' cannot be null");
        }

        HttpRequest<WorkspaceAddParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.telemetry_destinations.workspaces.add",
            SpanResourceIds =
            [
                new("anthropic.organization.telemetry_destination.id", parameters.DestinationID),
                new(
                    "anthropic.organization.telemetry_destination.workspace.id",
                    parameters.WorkspaceID
                ),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaTelemetryDestinationWorkspace = await response
                    .Deserialize<BetaTelemetryDestinationWorkspace>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaTelemetryDestinationWorkspace.Validate();
                }
                return betaTelemetryDestinationWorkspace;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaTelemetryDestinationWorkspace>> Add(
        string workspaceID,
        WorkspaceAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Add(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaDeletedTelemetryDestinationWorkspace>> Remove(
        WorkspaceRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RemoveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<WorkspaceRemoveParams, BetaDeletedTelemetryDestinationWorkspace> RemoveCall(
        WorkspaceRemoveParams parameters
    )
    {
        if (parameters.WorkspaceID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.WorkspaceID' cannot be null");
        }

        HttpRequest<WorkspaceRemoveParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.telemetry_destinations.workspaces.remove",
            SpanResourceIds =
            [
                new("anthropic.organization.telemetry_destination.id", parameters.DestinationID),
                new(
                    "anthropic.organization.telemetry_destination.workspace.id",
                    parameters.WorkspaceID
                ),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaDeletedTelemetryDestinationWorkspace = await response
                    .Deserialize<BetaDeletedTelemetryDestinationWorkspace>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaDeletedTelemetryDestinationWorkspace.Validate();
                }
                return betaDeletedTelemetryDestinationWorkspace;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaDeletedTelemetryDestinationWorkspace>> Remove(
        string workspaceID,
        WorkspaceRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Remove(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }
}
