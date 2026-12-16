using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.TelemetryDestinations;
using TelemetryDestinations = Anthropic.Services.Organization.TelemetryDestinations;

namespace Anthropic.Services.Organization;

/// <inheritdoc/>
public sealed class TelemetryDestinationService : ITelemetryDestinationService
{
    readonly Lazy<TelemetryDestinationServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ITelemetryDestinationServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public ITelemetryDestinationService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new TelemetryDestinationService(this._client.WithOptions(modifier));
    }

    public TelemetryDestinationService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new TelemetryDestinationServiceWithRawResponse(client.WithRawResponse)
        );
        _workspaces = new(() => new TelemetryDestinations::WorkspaceService(client));
    }

    readonly Lazy<TelemetryDestinations::IWorkspaceService> _workspaces;
    public TelemetryDestinations::IWorkspaceService Workspaces
    {
        get { return _workspaces.Value; }
    }

    /// <inheritdoc/>
    public async Task<TelemetryDestination> Create(
        TelemetryDestinationCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TelemetryDestination> Retrieve(
        TelemetryDestinationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<TelemetryDestination> Retrieve(
        string destinationID,
        TelemetryDestinationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { DestinationID = destinationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<TelemetryDestination> Update(
        TelemetryDestinationUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<TelemetryDestination> Update(
        string destinationID,
        TelemetryDestinationUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { DestinationID = destinationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<TelemetryDestinationListPage> List(
        TelemetryDestinationListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<DeletedTelemetryDestination> Delete(
        TelemetryDestinationDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<DeletedTelemetryDestination> Delete(
        string destinationID,
        TelemetryDestinationDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { DestinationID = destinationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<TelemetryDestinationTestResponse> Test(
        TelemetryDestinationTestParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.TestCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<TelemetryDestinationTestResponse> Test(
        string destinationID,
        TelemetryDestinationTestParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Test(parameters with { DestinationID = destinationID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class TelemetryDestinationServiceWithRawResponse
    : ITelemetryDestinationServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public ITelemetryDestinationServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new TelemetryDestinationServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public TelemetryDestinationServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _workspaces = new(() => new TelemetryDestinations::WorkspaceServiceWithRawResponse(client));
    }

    readonly Lazy<TelemetryDestinations::IWorkspaceServiceWithRawResponse> _workspaces;
    public TelemetryDestinations::IWorkspaceServiceWithRawResponse Workspaces
    {
        get { return _workspaces.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<TelemetryDestination>> Create(
        TelemetryDestinationCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<TelemetryDestinationCreateParams, TelemetryDestination> CreateCall(
        TelemetryDestinationCreateParams parameters
    )
    {
        HttpRequest<TelemetryDestinationCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.organization.telemetry_destinations.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var telemetryDestination = await response
                    .Deserialize<TelemetryDestination>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    telemetryDestination.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.telemetry_destination.id",
                    telemetryDestination,
                    static created => created.ID
                );
                return telemetryDestination;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<TelemetryDestination>> Retrieve(
        TelemetryDestinationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<TelemetryDestinationRetrieveParams, TelemetryDestination> RetrieveCall(
        TelemetryDestinationRetrieveParams parameters
    )
    {
        if (parameters.DestinationID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DestinationID' cannot be null");
        }

        HttpRequest<TelemetryDestinationRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.telemetry_destinations.retrieve",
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
                var telemetryDestination = await response
                    .Deserialize<TelemetryDestination>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    telemetryDestination.Validate();
                }
                return telemetryDestination;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<TelemetryDestination>> Retrieve(
        string destinationID,
        TelemetryDestinationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { DestinationID = destinationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<TelemetryDestination>> Update(
        TelemetryDestinationUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<TelemetryDestinationUpdateParams, TelemetryDestination> UpdateCall(
        TelemetryDestinationUpdateParams parameters
    )
    {
        if (parameters.DestinationID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DestinationID' cannot be null");
        }

        HttpRequest<TelemetryDestinationUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.organization.telemetry_destinations.update",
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
                var telemetryDestination = await response
                    .Deserialize<TelemetryDestination>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    telemetryDestination.Validate();
                }
                return telemetryDestination;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<TelemetryDestination>> Update(
        string destinationID,
        TelemetryDestinationUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { DestinationID = destinationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<TelemetryDestinationListPage>> List(
        TelemetryDestinationListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<TelemetryDestinationListParams, TelemetryDestinationListPage> ListCall(
        TelemetryDestinationListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<TelemetryDestinationListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.telemetry_destinations.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<TelemetryDestinationListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new TelemetryDestinationListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<DeletedTelemetryDestination>> Delete(
        TelemetryDestinationDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<TelemetryDestinationDeleteParams, DeletedTelemetryDestination> DeleteCall(
        TelemetryDestinationDeleteParams parameters
    )
    {
        if (parameters.DestinationID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DestinationID' cannot be null");
        }

        HttpRequest<TelemetryDestinationDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            SpanName = "anthropic.organization.telemetry_destinations.delete",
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
                var deletedTelemetryDestination = await response
                    .Deserialize<DeletedTelemetryDestination>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    deletedTelemetryDestination.Validate();
                }
                return deletedTelemetryDestination;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<DeletedTelemetryDestination>> Delete(
        string destinationID,
        TelemetryDestinationDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { DestinationID = destinationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<TelemetryDestinationTestResponse>> Test(
        TelemetryDestinationTestParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.TestCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<TelemetryDestinationTestParams, TelemetryDestinationTestResponse> TestCall(
        TelemetryDestinationTestParams parameters
    )
    {
        if (parameters.DestinationID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DestinationID' cannot be null");
        }

        HttpRequest<TelemetryDestinationTestParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.organization.telemetry_destinations.test",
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
                var telemetryDestinationTestResponse = await response
                    .Deserialize<TelemetryDestinationTestResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    telemetryDestinationTestResponse.Validate();
                }
                return telemetryDestinationTestResponse;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<TelemetryDestinationTestResponse>> Test(
        string destinationID,
        TelemetryDestinationTestParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Test(parameters with { DestinationID = destinationID }, cancellationToken);
    }
}
