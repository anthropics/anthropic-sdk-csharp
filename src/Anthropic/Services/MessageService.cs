using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Core.Telemetry;
using Anthropic.Models.Messages;
using Anthropic.Services.Messages;

namespace Anthropic.Services;

/// <inheritdoc/>
public sealed class MessageService : IMessageService
{
    readonly Lazy<MessageServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IMessageServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    internal readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IMessageService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new MessageService(this._client.WithOptions(modifier));
    }

    public MessageService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new MessageServiceWithRawResponse(client.WithRawResponse));
        _batches = new(() => new BatchService(client));
    }

    readonly Lazy<IBatchService> _batches;
    public IBatchService Batches
    {
        get { return _batches.Value; }
    }

    /// <inheritdoc/>
    public async Task<Message> Create(
        MessageCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<RawMessageStreamEvent> CreateStreaming(
        MessageCreateParams parameters,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.CreateStreaming(parameters, cancellationToken)
            .ConfigureAwait(false);
        await foreach (var message in response.Enumerate(cancellationToken))
        {
            yield return message;
        }
    }

    /// <inheritdoc/>
    public async Task<MessageTokensCount> CountTokens(
        MessageCountTokensParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CountTokensCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class MessageServiceWithRawResponse : IMessageServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IMessageServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new MessageServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public MessageServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _batches = new(() => new BatchServiceWithRawResponse(client));
    }

    readonly Lazy<IBatchServiceWithRawResponse> _batches;
    public IBatchServiceWithRawResponse Batches
    {
        get { return _batches.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Message>> Create(
        MessageCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<MessageCreateParams, Message> CreateCall(MessageCreateParams parameters)
    {
        MessageServiceHelpers.WarnIfDeprecatedThinkingConfig(parameters);

        // The options are made before the span starts, so that a request that they refuse, such
        // as one that needs streaming, fails without a span to leave open.
        var client = this._client.WithOptions(options =>
            options with
            {
                Timeout =
                    options.Timeout
                    ?? ClientOptions.TimeoutFromMaxTokens(
                        parameters.MaxTokens,
                        isStreaming: false,
                        parameters.Model
                    ),
            }
        );
        var (span, requestContent) = RequestAttributes.StartMessagesCreateSpan(
            this._client,
            parameters
        );
        HttpRequest<MessageCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Span = span,
        };
        return new(
            client,
            request,
            async (response, token) =>
            {
                var message = await response.Deserialize<Message>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    message.Validate();
                }
                ResponseAttributes.SetMessagesCreateResponseAttributes(
                    span,
                    requestContent,
                    message
                );
                return message;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<StreamingHttpResponse<RawMessageStreamEvent>> CreateStreaming(
        MessageCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        MessageServiceHelpers.WarnIfDeprecatedThinkingConfig(parameters);

        var rawBodyData = Enumerable.ToDictionary(
            parameters.RawBodyData,
            (e) => e.Key,
            (e) => e.Value
        );
        rawBodyData["stream"] = JsonSerializer.SerializeToElement(true);
        parameters = MessageCreateParams.FromRawUnchecked(
            parameters.RawHeaderData,
            parameters.RawQueryData,
            rawBodyData
        );

        // The options are made before the span starts, so that a request that they refuse, such
        // as one that needs streaming, fails without a span to leave open.
        var client = this._client.WithOptions(options =>
            options with
            {
                Timeout =
                    options.Timeout
                    ?? ClientOptions.TimeoutFromMaxTokens(
                        parameters.MaxTokens,
                        isStreaming: true,
                        parameters.Model
                    ),
            }
        );
        var (span, requestContent) = RequestAttributes.StartMessagesCreateSpan(
            this._client,
            parameters
        );
        // The time to the first chunk runs from here, on the monotonic clock.
        var startTimestamp = Stopwatch.GetTimestamp();
        HttpRequest<MessageCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Span = span,
        };
        var response = await client.Execute(request, cancellationToken).ConfigureAwait(false);

        async IAsyncEnumerable<RawMessageStreamEvent> Enumerate(
            [EnumeratorCancellation] CancellationToken token
        )
        {
            await foreach (
                var message in Sse.Enumerate<RawMessageStreamEvent>(
                    response.RawMessage,
                    this._client.StreamIdleTimeout,
                    token
                )
            )
            {
                if (this._client.ResponseValidation)
                {
                    message.Validate();
                }
                yield return message;
            }
        }
        if (span == null)
        {
            // No span: the events are read as they are, with nothing made to record them.
            return new(response, Enumerate);
        }
        var streamedMessage = StreamRecording.StreamedMessage(this._client);
        return new(
            response,
            token =>
                StreamRecording.RecordStreamedMessage(
                    span,
                    requestContent,
                    startTimestamp,
                    Enumerate(token),
                    streamedMessage,
                    token
                )
        )
        {
            HasReadEndEvent = () => streamedMessage.ReachedMessageStop,
        };
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MessageTokensCount>> CountTokens(
        MessageCountTokensParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CountTokensCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<MessageCountTokensParams, MessageTokensCount> CountTokensCall(
        MessageCountTokensParams parameters
    )
    {
        MessageServiceHelpers.WarnIfDeprecatedThinkingConfig(parameters);

        HttpRequest<MessageCountTokensParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.messages.count_tokens",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var messageTokensCount = await response
                    .Deserialize<MessageTokensCount>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    messageTokensCount.Validate();
                }
                return messageTokensCount;
            }
        );
    }
}
