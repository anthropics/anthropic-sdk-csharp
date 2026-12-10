using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Core.Telemetry;
using Anthropic.Exceptions;
using Anthropic.Models.Messages.Batches;

namespace Anthropic.Services.Messages;

/// <inheritdoc/>
public sealed class BatchService : IBatchService
{
    readonly Lazy<BatchServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBatchServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IBatchService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BatchService(this._client.WithOptions(modifier));
    }

    public BatchService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new BatchServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<MessageBatch> Create(
        BatchCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<MessageBatch> Retrieve(
        BatchRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<MessageBatch> Retrieve(
        string messageBatchID,
        BatchRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                MessageBatchID = messageBatchID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BatchListPage> List(
        BatchListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<DeletedMessageBatch> Delete(
        BatchDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<DeletedMessageBatch> Delete(
        string messageBatchID,
        BatchDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { MessageBatchID = messageBatchID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<MessageBatch> Cancel(
        BatchCancelParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CancelCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<MessageBatch> Cancel(
        string messageBatchID,
        BatchCancelParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Cancel(parameters with { MessageBatchID = messageBatchID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<MessageBatchIndividualResponse> ResultsStreaming(
        BatchResultsParams parameters,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.ResultsStreaming(parameters, cancellationToken)
            .ConfigureAwait(false);
        await foreach (var messageBatchIndividualResponse in response.Enumerate(cancellationToken))
        {
            yield return messageBatchIndividualResponse;
        }
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<MessageBatchIndividualResponse> ResultsStreaming(
        string messageBatchID,
        BatchResultsParams? parameters = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        await foreach (
            var item in this.ResultsStreaming(
                parameters with
                {
                    MessageBatchID = messageBatchID,
                },
                cancellationToken
            )
        )
        {
            yield return item;
        }
    }
}

/// <inheritdoc/>
public sealed class BatchServiceWithRawResponse : IBatchServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBatchServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BatchServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BatchServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MessageBatch>> Create(
        BatchCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BatchCreateParams, MessageBatch> CreateCall(BatchCreateParams parameters)
    {
        HttpRequest<BatchCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.messages.batches.create",
            SpanResourceIds = ApiCallSpans.IsEnabled(this._client)
                ? ApiCallSpans.BatchesCreateAttributes(parameters.RawBodyData)
                : null,
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var messageBatch = await response
                    .Deserialize<MessageBatch>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    messageBatch.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.message.batch.id",
                    messageBatch,
                    static created => created.ID
                );
                return messageBatch;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MessageBatch>> Retrieve(
        BatchRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BatchRetrieveParams, MessageBatch> RetrieveCall(
        BatchRetrieveParams parameters
    )
    {
        if (parameters.MessageBatchID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MessageBatchID' cannot be null");
        }

        HttpRequest<BatchRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.messages.batches.retrieve",
            SpanResourceIds = [new("anthropic.message.batch.id", parameters.MessageBatchID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var messageBatch = await response
                    .Deserialize<MessageBatch>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    messageBatch.Validate();
                }
                return messageBatch;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<MessageBatch>> Retrieve(
        string messageBatchID,
        BatchRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                MessageBatchID = messageBatchID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BatchListPage>> List(
        BatchListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BatchListParams, BatchListPage> ListCall(BatchListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<BatchListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.messages.batches.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<BatchListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BatchListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<DeletedMessageBatch>> Delete(
        BatchDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BatchDeleteParams, DeletedMessageBatch> DeleteCall(
        BatchDeleteParams parameters
    )
    {
        if (parameters.MessageBatchID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MessageBatchID' cannot be null");
        }

        HttpRequest<BatchDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            SpanName = "anthropic.messages.batches.delete",
            SpanResourceIds = [new("anthropic.message.batch.id", parameters.MessageBatchID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var deletedMessageBatch = await response
                    .Deserialize<DeletedMessageBatch>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    deletedMessageBatch.Validate();
                }
                return deletedMessageBatch;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<DeletedMessageBatch>> Delete(
        string messageBatchID,
        BatchDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { MessageBatchID = messageBatchID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MessageBatch>> Cancel(
        BatchCancelParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CancelCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BatchCancelParams, MessageBatch> CancelCall(BatchCancelParams parameters)
    {
        if (parameters.MessageBatchID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MessageBatchID' cannot be null");
        }

        HttpRequest<BatchCancelParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.messages.batches.cancel",
            SpanResourceIds = [new("anthropic.message.batch.id", parameters.MessageBatchID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var messageBatch = await response
                    .Deserialize<MessageBatch>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    messageBatch.Validate();
                }
                return messageBatch;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<MessageBatch>> Cancel(
        string messageBatchID,
        BatchCancelParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Cancel(parameters with { MessageBatchID = messageBatchID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<StreamingHttpResponse<MessageBatchIndividualResponse>> ResultsStreaming(
        BatchResultsParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.MessageBatchID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MessageBatchID' cannot be null");
        }

        HttpRequest<BatchResultsParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.messages.batches.results",
            SpanResourceIds = [new("anthropic.message.batch.id", parameters.MessageBatchID)],
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);

        async IAsyncEnumerable<MessageBatchIndividualResponse> Enumerate(
            [EnumeratorCancellation] CancellationToken token
        )
        {
            await foreach (
                var messageBatchIndividualResponse in Jsonl.Enumerate<MessageBatchIndividualResponse>(
                    response.RawMessage,
                    this._client.StreamIdleTimeout,
                    token
                )
            )
            {
                if (this._client.ResponseValidation)
                {
                    messageBatchIndividualResponse.Validate();
                }
                yield return messageBatchIndividualResponse;
            }
        }
        return new(response, Enumerate);
    }

    /// <inheritdoc/>
    public Task<StreamingHttpResponse<MessageBatchIndividualResponse>> ResultsStreaming(
        string messageBatchID,
        BatchResultsParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.ResultsStreaming(
            parameters with
            {
                MessageBatchID = messageBatchID,
            },
            cancellationToken
        );
    }
}
