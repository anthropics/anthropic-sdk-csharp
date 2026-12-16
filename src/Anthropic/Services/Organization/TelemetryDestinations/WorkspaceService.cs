using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.TelemetryDestinations.Workspaces;

namespace Anthropic.Services.Organization.TelemetryDestinations;

/// <inheritdoc/>
public sealed class WorkspaceService : IWorkspaceService
{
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
    public async Task<TelemetryDestinationWorkspace> Add(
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
    public Task<TelemetryDestinationWorkspace> Add(
        string workspaceID,
        WorkspaceAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Add(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<DeletedTelemetryDestinationWorkspace> Remove(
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
    public Task<DeletedTelemetryDestinationWorkspace> Remove(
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
    public async Task<HttpResponse<TelemetryDestinationWorkspace>> Add(
        WorkspaceAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.AddCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<WorkspaceAddParams, TelemetryDestinationWorkspace> AddCall(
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
                var telemetryDestinationWorkspace = await response
                    .Deserialize<TelemetryDestinationWorkspace>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    telemetryDestinationWorkspace.Validate();
                }
                return telemetryDestinationWorkspace;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<TelemetryDestinationWorkspace>> Add(
        string workspaceID,
        WorkspaceAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Add(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<DeletedTelemetryDestinationWorkspace>> Remove(
        WorkspaceRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RemoveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<WorkspaceRemoveParams, DeletedTelemetryDestinationWorkspace> RemoveCall(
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
                var deletedTelemetryDestinationWorkspace = await response
                    .Deserialize<DeletedTelemetryDestinationWorkspace>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    deletedTelemetryDestinationWorkspace.Validate();
                }
                return deletedTelemetryDestinationWorkspace;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<DeletedTelemetryDestinationWorkspace>> Remove(
        string workspaceID,
        WorkspaceRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Remove(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }
}
