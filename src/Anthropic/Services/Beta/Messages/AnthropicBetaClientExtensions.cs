using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Core.Telemetry;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Files;
using Anthropic.Models.Beta.Messages;
using Anthropic.Services.Beta;

#pragma warning disable MEAI001 // [Experimental] APIs in Microsoft.Extensions.AI
#pragma warning disable IDE0130 // Namespace does not match folder structure

namespace Microsoft.Extensions.AI;

public static class AnthropicBetaClientExtensions
{
    /// <summary>
    /// Creates an <see cref="AITool"/> to represent a skill for use with the Anthropic Skills API.
    /// </summary>
    /// <param name="skillParams">The skill parameters to wrap as an <see cref="AITool"/>.</param>
    /// <returns>The <paramref name="skillParams"/> wrapped as an <see cref="AITool"/>.</returns>
    /// <remarks>
    /// <para>
    /// The returned tool is only suitable for use with the <see cref="IChatClient"/> returned by
    /// <see cref="AsIChatClient(Anthropic.Services.IBetaService, string?, int?, AnthropicThinkingMode)"/> (or <see cref="IChatClient"/>s that delegate
    /// to such an instance). It is likely to be ignored by any other <see cref="IChatClient"/> implementation.
    /// </para>
    /// <para>
    /// When this tool is included in <see cref="ChatOptions.Tools"/>, the <see cref="IChatClient"/> will automatically:
    /// <list type="bullet">
    /// <item><description>Configure the container with the skill(s)</description></item>
    /// <item><description>Add the required beta headers (<c>code-execution-2025-08-25</c> and <c>skills-2025-10-02</c>)</description></item>
    /// <item><description>Add the code execution tool if not already present</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// Example usage:
    /// <code>
    /// var options = new ChatOptions
    /// {
    ///     ModelId = "claude-sonnet-5-6",
    ///     MaxOutputTokens = 4096,
    ///     Tools =
    ///     [
    ///         new BetaSkillParams { Type = BetaSkillParamsType.Anthropic, SkillID = "pptx", Version = "latest" }.AsAITool(),
    ///         new BetaSkillParams { Type = BetaSkillParamsType.Anthropic, SkillID = "xlsx", Version = "latest" }.AsAITool(),
    ///     ]
    /// };
    /// </code>
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="skillParams"/> is <see langword="null"/>.</exception>
    public static AITool AsAITool(this BetaSkillParams skillParams)
    {
        if (skillParams is null)
        {
            throw new ArgumentNullException(nameof(skillParams));
        }

        return new BetaSkillsParamsAITool(skillParams);
    }

    /// <summary>Gets an <see cref="IChatClient"/> for use with this <see cref="IMessageService"/>.</summary>
    /// <param name="betaService">The beta service.</param>
    /// <param name="defaultModelId">
    /// The default ID of the model to use.
    /// If <see langword="null"/>, it must be provided per request via <see cref="ChatOptions.ModelId"/>.
    /// </param>
    /// <param name="defaultMaxOutputTokens">
    /// The default maximum number of tokens to generate in a response.
    /// This may be overridden with <see cref="ChatOptions.MaxOutputTokens"/>.
    /// If no value is provided for this parameter or in <see cref="ChatOptions"/>, a default maximum will be used.
    /// </param>
    /// <param name="thinkingMode">
    /// How <see cref="ChatOptions.Reasoning"/> is sent; see <see cref="AnthropicThinkingMode"/>. This has to match
    /// the model the client targets: the default, <see cref="AnthropicThinkingMode.Adaptive"/>, is what current
    /// models take, while models that predate adaptive thinking need <see cref="AnthropicThinkingMode.Extended"/>.
    /// </param>
    /// <returns>An <see cref="IChatClient"/> that can be used to converse via the <see cref="IMessageService"/>.</returns>
    /// <remarks>
    /// The returned client reports the API's <c>stop_reason</c> through <see cref="ChatResponse.FinishReason"/>:
    /// <c>end_turn</c> and <c>stop_sequence</c> map to <see cref="ChatFinishReason.Stop"/>, <c>max_tokens</c> and
    /// <c>model_context_window_exceeded</c> to <see cref="ChatFinishReason.Length"/>, <c>tool_use</c> to
    /// <see cref="ChatFinishReason.ToolCalls"/>, and <c>refusal</c> to <see cref="ChatFinishReason.ContentFilter"/>.
    /// Any other value, such as <c>pause_turn</c> or <c>compaction</c>, is surfaced verbatim as the
    /// <see cref="ChatFinishReason.Value"/> so that callers can detect turns that need to be continued.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="betaService"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// <para>
    /// When an <see cref="AIFunction"/> in <see cref="ChatOptions.Tools"/> is converted to an Anthropic
    /// <see cref="BetaTool"/>, the following <see cref="AITool.AdditionalProperties"/> entries (set via
    /// <see cref="AIFunctionFactoryOptions.AdditionalProperties"/> when the function is created) are copied onto
    /// the tool definition: <c>nameof(BetaTool.DeferLoading)</c> (<see cref="bool"/>), <c>nameof(BetaTool.Strict)</c>
    /// (<see cref="bool"/>), <c>nameof(BetaTool.InputExamples)</c> (<c>List&lt;Dictionary&lt;string, JsonElement&gt;&gt;</c>),
    /// <c>nameof(BetaTool.AllowedCallers)</c> (<c>List&lt;ApiEnum&lt;string, BetaToolAllowedCaller&gt;&gt;</c>), and
    /// <c>nameof(BetaTool.CacheControl)</c> (<see cref="BetaCacheControlEphemeral"/> or the non-beta
    /// <see cref="Anthropic.Models.Messages.CacheControlEphemeral"/>, placing a prompt-cache breakpoint after that
    /// tool). Entries of any other type are ignored.
    /// </para>
    /// </remarks>
    public static IChatClient AsIChatClient(
        this Anthropic.Services.IBetaService betaService,
        string? defaultModelId = null,
        int? defaultMaxOutputTokens = null,
        AnthropicThinkingMode thinkingMode = AnthropicThinkingMode.Adaptive
    )
    {
        if (betaService is null)
        {
            throw new ArgumentNullException(nameof(betaService));
        }

        if (defaultMaxOutputTokens is <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(defaultMaxOutputTokens),
                "Default max tokens must be greater than zero."
            );
        }

        return new AnthropicChatClient(
            betaService,
            defaultModelId,
            defaultMaxOutputTokens,
            thinkingMode
        );
    }

    /// <inheritdoc cref="AsIChatClient(Anthropic.Services.IBetaService, string?, int?, AnthropicThinkingMode)"/>
    // Binary compatibility with callers compiled against the two-argument form.
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static IChatClient AsIChatClient(
        this Anthropic.Services.IBetaService betaService,
        string? defaultModelId,
        int? defaultMaxOutputTokens
    ) =>
        AsIChatClient(
            betaService,
            defaultModelId,
            defaultMaxOutputTokens,
            AnthropicThinkingMode.Adaptive
        );

    /// <summary>
    /// Creates an <see cref="IHostedFileClient"/> that can be used to manage files via the <see cref="IFileService"/>.
    /// </summary>
    /// <param name="fileService">The file service to use.</param>
    /// <returns>An <see cref="IHostedFileClient"/> that can be used to manage files via the <see cref="IFileService"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileService"/> is <see langword="null"/>.</exception>
    public static IHostedFileClient AsIHostedFileClient(this IFileService fileService)
    {
        if (fileService is null)
        {
            throw new ArgumentNullException(nameof(fileService));
        }

        return new AnthropicHostedFileClient(fileService);
    }

    /// <summary>
    /// Creates an <see cref="IHostedFileClient"/> that can be used to manage files via the <see cref="Anthropic.Services.IBetaService"/>.
    /// </summary>
    /// <param name="betaService">The beta service to use.</param>
    /// <returns>An <see cref="IHostedFileClient"/> that can be used to manage files via the <see cref="Anthropic.Services.IBetaService"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="betaService"/> is <see langword="null"/>.</exception>
    public static IHostedFileClient AsIHostedFileClient(
        this Anthropic.Services.IBetaService betaService
    )
    {
        if (betaService is null)
        {
            throw new ArgumentNullException(nameof(betaService));
        }

        return betaService.Files.AsIHostedFileClient();
    }

    /// <summary>Creates an <see cref="AITool"/> to represent a raw <see cref="BetaToolUnion"/>.</summary>
    /// <param name="tool">The tool to wrap as an <see cref="AITool"/>.</param>
    /// <returns>The <paramref name="tool"/> wrapped as an <see cref="AITool"/>.</returns>
    /// <remarks>
    /// <para>
    /// The returned tool is only suitable for use with the <see cref="IChatClient"/> returned by
    /// <see cref="AsIChatClient(Anthropic.Services.IBetaService, string?, int?, AnthropicThinkingMode)"/> (or <see cref="IChatClient"/>s that delegate
    /// to such an instance). It is likely to be ignored by any other <see cref="IChatClient"/> implementation.
    /// </para>
    /// <para>
    /// When a tool has a corresponding <see cref="AITool"/>-derived type already defined in Microsoft.Extensions.AI,
    /// such as <see cref="AIFunction"/>, <see cref="HostedWebSearchTool"/>, <see cref="HostedMcpServerTool"/>, or
    /// <see cref="HostedFileSearchTool"/>, those types should be preferred instead of this method, as they are more portable,
    /// capable of being respected by any <see cref="IChatClient"/> implementation. This method does not attempt to
    /// map the supplied <see cref="BetaToolUnion"/> to any of those types, it simply wraps it as-is:
    /// the <see cref="IChatClient"/> returned by <see cref="AsIChatClient(Anthropic.Services.IBetaService, string?, int?, AnthropicThinkingMode)"/> will
    /// be able to unwrap the <see cref="BetaToolUnion"/> when it processes the list of tools.
    /// </para>
    /// </remarks>
    public static AITool AsAITool(this BetaToolUnion tool)
    {
        if (tool is null)
        {
            throw new ArgumentNullException(nameof(tool));
        }

        return new BetaToolUnionAITool(tool);
    }

    private sealed class AnthropicChatClient(
        Anthropic.Services.IBetaService betaService,
        string? defaultModelId,
        int? defaultMaxOutputTokens,
        AnthropicThinkingMode thinkingMode
    ) : IChatClient
    {
        private const int DefaultMaxTokens = 1024;

        private readonly Anthropic.Services.IBetaService _betaService = betaService;
        private readonly string? _defaultModelId = defaultModelId;
        private readonly int _defaultMaxTokens = defaultMaxOutputTokens ?? DefaultMaxTokens;
        private readonly AnthropicThinkingMode _thinkingMode = thinkingMode;
        private ChatClientMetadata? _metadata;

        /// <inheritdoc />
        void IDisposable.Dispose() { }

        /// <inheritdoc />
        public object? GetService(System.Type serviceType, object? serviceKey = null)
        {
            if (serviceType is null)
            {
                throw new ArgumentNullException(nameof(serviceType));
            }

            if (serviceKey is not null)
            {
                return null;
            }

            if (serviceType == typeof(ChatClientMetadata))
            {
                return _metadata ??= new(
                    "anthropic",
                    _betaService.Messages is MessageService { _client.BaseUrl: string baseUrl }
                        ? new Uri(baseUrl)
                        : null,
                    _defaultModelId
                );
            }

            if (serviceType.IsInstanceOfType(_betaService))
            {
                return _betaService;
            }

            if (serviceType.IsInstanceOfType(this))
            {
                return this;
            }

            return null;
        }

        /// <inheritdoc />
        public async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default
        )
        {
            if (messages is null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            CodeInterpreterInputs inputs = new();
            (messages, options) = inputs.AddTo(messages, options, this);

            List<BetaMessageParam> messageParams = CreateMessageParams(
                messages,
                options,
                out List<BetaTextBlockParam>? systemMessages,
                out bool hasHostedFiles,
                out HashSet<string> historyBetas,
                out ServerToolHistory.Keeper keeper,
                out ToolResultHistory toolResults
            );
            MessageCreateParams createParams = GetMessageCreateParams(
                messageParams,
                systemMessages,
                options,
                hasHostedFiles,
                historyBetas
            );

            // When thinking is enabled, the auto-increased max_tokens may exceed the
            // client-side non-streaming token limit. Use a streaming-level timeout to
            // bypass that check while still providing appropriate timeout behavior.
            var messageService = _betaService.Messages;
            if (
                createParams.Thinking is BetaThinkingConfigParam
                {
                    Value: not BetaThinkingConfigDisabled
                }
            )
            {
                messageService = messageService.WithOptions(opts =>
                    opts with
                    {
                        Timeout =
                            opts.Timeout
                            ?? ClientOptions.TimeoutFromMaxTokens(
                                createParams.MaxTokens,
                                isStreaming: true,
                                createParams.Model
                            ),
                    }
                );
            }

            var createResult = await messageService
                .Create(createParams, cancellationToken)
                .ConfigureAwait(false);

            var lastFallback = createResult.IncompleteContent is null
                ? -1
                : createResult.Content.ToList().FindLastIndex(b => b.Value is BetaFallbackBlock);
            ChatMessage m = new(ChatRole.Assistant, [])
            {
                CreatedAt = DateTimeOffset.UtcNow,
                MessageId = createResult.ID,
            };

            foreach (var (block, index) in createResult.Content.Select((b, index) => (b, index)))
            {
                keeper.Start(block.Json);
                if (
                    index > lastFallback
                    || block.Value
                        is not (BetaToolUseBlock or BetaThinkingBlock or BetaRedactedThinkingBlock)
                )
                {
                    m.Contents.Add(
                        keeper.Keep(ContentBlockValueToAIContent(block.Value), block.Json)
                    );
                }
            }

            foreach (var block in createResult.IncompleteContent ?? [])
            {
                if (block.Value is BetaIncompleteTextBlock text)
                {
                    m.Contents.Add(new TextContent(text.Text) { RawRepresentation = text });
                }
            }
            inputs.KeepOn(m.Contents);

            toolResults.KeepOn(m.Contents);
            keeper.Stop(createResult.StopReason?.Raw());

            return new(m)
            {
                CreatedAt = m.CreatedAt,
                FinishReason = ToFinishReason(createResult.StopReason),
                ModelId = createResult.Model.Raw() ?? createParams.Model.Raw(),
                RawRepresentation = createResult,
                ResponseId = m.MessageId,
                Usage = createResult.Usage is { } usage ? ToUsageDetails(usage) : null,
            };
        }

        /// <inheritdoc />
        public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default
        )
        {
            if (messages is null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            CodeInterpreterInputs inputs = new();
            (messages, options) = inputs.AddTo(messages, options, this);

            List<BetaMessageParam> messageParams = CreateMessageParams(
                messages,
                options,
                out List<BetaTextBlockParam>? systemMessages,
                out bool hasHostedFiles,
                out HashSet<string> historyBetas,
                out ServerToolHistory.Keeper keeper,
                out ToolResultHistory toolResults
            );
            MessageCreateParams createParams = GetMessageCreateParams(
                messageParams,
                systemMessages,
                options,
                hasHostedFiles,
                historyBetas
            );

            string? messageId = null;
            string? modelID = null;
            UsageDetails? usageDetails = null;
            // The cache/input token fields are nullable and are usually omitted on the terminal
            // message_delta, so remember the values reported on message_start to fall back on.
            long? startInputTokens = null;
            long? startCacheCreationInputTokens = null;
            long? startCacheReadInputTokens = null;
            long? startThinkingTokens = null;
            BetaServerToolUsage? startServerToolUse = null;
            ChatFinishReason? finishReason = null;
            bool afterTextBlock = false;
            Dictionary<long, StreamingFunctionData>? streamingFunctions = null;
            HashSet<long> openThinkingBlocks = [];
            var holdsCalls = false;
            List<AIContent> held = [];

            await foreach (
                var createResult in _betaService
                    .Messages.CreateStreaming(createParams, cancellationToken)
                    .WithCancellation(cancellationToken)
                    .ConfigureAwait(false)
            )
            {
                List<AIContent> contents = [];

                switch (createResult.Value)
                {
                    case BetaRawMessageStartEvent rawMessageStart:
                        holdsCalls =
                            createParams.Fallbacks is not null
                            && rawMessageStart.Message.IncompleteContent is not null;

                        if (string.IsNullOrWhiteSpace(messageId))
                        {
                            messageId = rawMessageStart.Message.ID;
                        }

                        if (string.IsNullOrWhiteSpace(modelID))
                        {
                            modelID = rawMessageStart.Message.Model;
                        }

                        if (rawMessageStart.Message.Usage is { } usage)
                        {
                            startInputTokens = usage.InputTokens;
                            startCacheCreationInputTokens = usage.CacheCreationInputTokens;
                            startCacheReadInputTokens = usage.CacheReadInputTokens;
                            startThinkingTokens = usage.OutputTokensDetails?.ThinkingTokens;
                            startServerToolUse = usage.ServerToolUse;
                            UsageDetails current = ToUsageDetails(usage);
                            if (usageDetails is null)
                            {
                                usageDetails = current;
                            }
                            else
                            {
                                usageDetails.Add(current);
                            }
                        }
                        break;

                    case BetaRawMessageDeltaEvent rawMessageDelta:
                        finishReason = ToFinishReason(rawMessageDelta.Delta.StopReason);
                        keeper.Stop(rawMessageDelta.Delta.StopReason?.Raw());
                        if (rawMessageDelta.Usage is { } deltaUsage)
                        {
                            // https://platform.claude.com/docs/en/build-with-claude/streaming
                            // "The token counts shown in the usage field of the message_delta event are cumulative."
                            // These fields are nullable and usually omitted on the terminal
                            // message_delta, so fall back to the message_start values instead of
                            // wiping them out.
                            usageDetails = ToUsageDetails(
                                deltaUsage.InputTokens ?? startInputTokens,
                                deltaUsage.OutputTokens,
                                deltaUsage.OutputTokensDetails?.ThinkingTokens
                                    ?? startThinkingTokens,
                                deltaUsage.CacheCreationInputTokens
                                    ?? startCacheCreationInputTokens,
                                deltaUsage.CacheReadInputTokens ?? startCacheReadInputTokens,
                                deltaUsage.ServerToolUse ?? startServerToolUse
                            );
                        }
                        break;

                    case BetaRawContentBlockStartEvent contentBlockStart:
                        keeper.Start(contentBlockStart.ContentBlock.Json);

                        bool isTextBlock = contentBlockStart.ContentBlock.Value is BetaTextBlock;
                        if (isTextBlock && afterTextBlock)
                        {
                            // Keeps ToChatResponse from joining the two blocks. The API can refuse
                            // a later thinking block if the text blocks before it change.
                            contents.Add(new AIContent());
                        }

                        afterTextBlock = isTextBlock;

                        switch (contentBlockStart.ContentBlock.Value)
                        {
                            case BetaTextBlock text:
                                contents.Add(
                                    new TextContent(text.Text) { RawRepresentation = text }
                                );
                                break;

                            case BetaThinkingBlock thinking:
                                openThinkingBlocks.Add(contentBlockStart.Index);
                                contents.Add(
                                    new TextReasoningContent(thinking.Thinking)
                                    {
                                        ProtectedData = thinking.Signature,
                                        RawRepresentation = thinking,
                                    }
                                );
                                break;

                            case BetaRedactedThinkingBlock redactedThinking:
                                contents.Add(
                                    new TextReasoningContent(string.Empty)
                                    {
                                        ProtectedData = redactedThinking.Data,
                                        RawRepresentation = redactedThinking,
                                    }.MarkRedacted()
                                );
                                break;

                            case BetaToolUseBlock toolUse:
                                streamingFunctions ??= [];
                                streamingFunctions[contentBlockStart.Index] = new(keeper)
                                {
                                    CallId = toolUse.ID,
                                    Name = toolUse.Name,
                                    RawRepresentation = toolUse,
                                };
                                break;

                            case BetaServerToolUseBlock serverToolUse:
                                streamingFunctions ??= [];
                                streamingFunctions[contentBlockStart.Index] = new(keeper)
                                {
                                    RawRepresentation = serverToolUse,
                                };
                                break;

                            case BetaMcpToolUseBlock mcpToolUse:
                                streamingFunctions ??= [];
                                streamingFunctions[contentBlockStart.Index] = new(keeper)
                                {
                                    RawRepresentation = mcpToolUse,
                                };
                                break;

                            case BetaWebSearchToolResultBlock:
                            case BetaWebFetchToolResultBlock:
                            case BetaCodeExecutionToolResultBlock:
                            case BetaBashCodeExecutionToolResultBlock:
                            case BetaTextEditorCodeExecutionToolResultBlock:
                            case BetaAdvisorToolResultBlock:
                            case BetaMcpToolResultBlock:
                            case BetaToolSearchToolResultBlock:
                            case BetaContainerUploadBlock:
                            case BetaFallbackBlock:
                                contents.Add(
                                    keeper.Keep(
                                        ContentBlockValueToAIContent(
                                            contentBlockStart.ContentBlock.Value
                                        ),
                                        contentBlockStart.ContentBlock.Json
                                    )
                                );
                                break;
                        }
                        break;

                    case BetaRawContentBlockDeltaEvent contentBlockDelta:
                        switch (contentBlockDelta.Delta.Value)
                        {
                            case BetaTextDelta textDelta:
                                contents.Add(
                                    new TextContent(textDelta.Text)
                                    {
                                        RawRepresentation = textDelta,
                                    }
                                );
                                break;

                            case BetaInputJsonDelta inputDelta:
                                if (
                                    streamingFunctions is not null
                                    && streamingFunctions.TryGetValue(
                                        contentBlockDelta.Index,
                                        out var functionData
                                    )
                                )
                                {
                                    functionData.Arguments.Append(inputDelta.PartialJson);
                                }
                                break;

                            case BetaThinkingDelta thinkingDelta:
                                contents.Add(
                                    new TextReasoningContent(thinkingDelta.Thinking)
                                    {
                                        RawRepresentation = thinkingDelta,
                                    }
                                );
                                break;

                            case BetaSignatureDelta signatureDelta:
                                contents.Add(
                                    new TextReasoningContent(null)
                                    {
                                        ProtectedData = signatureDelta.Signature,
                                        RawRepresentation = signatureDelta,
                                    }
                                );
                                break;

                            case BetaCitationsDelta citationsDelta:
                                if (ToAIAnnotation(citationsDelta.Citation) is { } streamAnnotation)
                                {
                                    contents.Add(
                                        new TextContent(string.Empty)
                                        {
                                            RawRepresentation = citationsDelta,
                                            Annotations = [streamAnnotation],
                                        }.KeepCitations([citationsDelta.Citation.Json])
                                    );
                                }
                                break;
                        }
                        break;

                    case BetaRawContentBlockStopEvent contentBlockStop:
                        if (
                            openThinkingBlocks.Remove(contentBlockStop.Index)
                            && contentBlockStop.Incomplete == true
                        )
                        {
                            contents.Add(
                                new TextReasoningContent(null)
                                {
                                    ProtectedData = IncompleteThinkingMarker.ProtectedData,
                                }
                            );
                        }

                        if (
                            streamingFunctions is not null
                            && streamingFunctions.TryGetValue(
                                contentBlockStop.Index,
                                out StreamingFunctionData? completedFunction
                            )
                        )
                        {
                            if (contentBlockStop.Incomplete != true)
                            {
                                contents.Add(CreateStreamingToolCallContent(completedFunction));
                            }
                            streamingFunctions.Remove(contentBlockStop.Index);
                        }
                        break;
                }
                toolResults.KeepOn(contents);

                inputs.KeepOn(contents);
                if (holdsCalls)
                {
                    held.AddRange(contents);
                    contents = [];
                    if (
                        createResult.Value is BetaRawContentBlockStartEvent
                        {
                            ContentBlock.Value: BetaFallbackBlock
                        }
                    )
                    {
                        held.RemoveAll(c => c is FunctionCallContent);
                    }
                    if (
                        createResult.Value is BetaRawMessageStopEvent
                        || !held.Any(c => c is FunctionCallContent)
                    )
                    {
                        (contents, held) = (held, []);
                    }
                }

                yield return new(ChatRole.Assistant, contents)
                {
                    CreatedAt = DateTimeOffset.UtcNow,
                    FinishReason = finishReason,
                    MessageId = messageId,
                    RawRepresentation = createResult,
                    ResponseId = messageId,
                    ModelId = modelID,
                };
            }

            held.RemoveAll(c => c is FunctionCallContent);
            if (usageDetails is not null)
            {
                yield return new(ChatRole.Assistant, [.. held, new UsageContent(usageDetails)])
                {
                    CreatedAt = DateTimeOffset.UtcNow,
                    FinishReason = finishReason,
                    MessageId = messageId,
                    ResponseId = messageId,
                    ModelId = modelID,
                };
            }
        }

        /// <summary>
        /// Merges runs of consecutive <see cref="ChatRole.System"/> messages into a single
        /// message. The API accepts consecutive system messages and treats them as a single
        /// system section, but some providers (e.g. Amazon Bedrock) reject adjacent system
        /// messages, so adjacent system instructions are combined before mapping.
        /// </summary>
        private static List<ChatMessage> NormalizeConsecutiveSystemMessages(
            IEnumerable<ChatMessage> messages
        )
        {
            List<ChatMessage> normalized = [];
            List<AIContent>? pendingSystem = null;
            foreach (ChatMessage message in messages)
            {
                if (message.Role == ChatRole.System)
                {
                    // Accumulate consecutive system instructions into a single message.
                    (pendingSystem ??= []).AddRange(message.Contents);
                    continue;
                }

                if (pendingSystem is not null)
                {
                    normalized.Add(new ChatMessage(ChatRole.System, pendingSystem));
                    pendingSystem = null;
                }

                normalized.Add(message);
            }

            if (pendingSystem is not null)
            {
                normalized.Add(new ChatMessage(ChatRole.System, pendingSystem));
            }

            return normalized;
        }

        private static List<BetaMessageParam> CreateMessageParams(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options,
            out List<BetaTextBlockParam>? systemMessages,
            out bool hasHostedFiles,
            out HashSet<string> historyBetas,
            out ServerToolHistory.Keeper keeper,
            out ToolResultHistory toolResults
        )
        {
            List<BetaMessageParam> messageParams = [];
            Dictionary<string, string>? toolsetNames = null;
            systemMessages = null;
            hasHostedFiles = false;
            historyBetas = [];

            List<ChatMessage> history = NormalizeConsecutiveSystemMessages(messages);
            var serverToolBlocks = ServerToolHistory.GetSendableBlocks(
                history,
                options,
                canAddBetas: true
            );
            keeper = new(serverToolBlocks.Keys);
            toolResults = new(history);

            foreach (ChatMessage message in history)
            {
                if (message.Role == ChatRole.System)
                {
                    List<SystemMessageContentBlock> systemBlocks = [];
                    foreach (AIContent content in message.Contents)
                    {
                        switch (content)
                        {
                            case AIContent ac
                                when ac.RawRepresentation is SystemMessageContentBlock rawSystem:
                                systemBlocks.Add(rawSystem);
                                break;

                            case AIContent ac
                                when ac.RawRepresentation is BetaContentBlockParam rawContent:
                                // Blocks a system message cannot carry are passed through as raw
                                // JSON for the API to accept or reject.
                                systemBlocks.Add(
                                    rawContent.Value switch
                                    {
                                        BetaTextBlockParam text => text,
                                        BetaRequestToolAdditionBlock addition => addition,
                                        BetaRequestToolRemovalBlock removal => removal,
                                        _ => new SystemMessageContentBlock(rawContent.Json),
                                    }
                                );
                                break;

                            case AIContent ac when ac.RawRepresentation is BetaTextBlockParam raw:
                                systemBlocks.Add(raw);
                                break;

                            case TextContent tc:
                                var block = new BetaTextBlockParam { Text = tc.Text };
                                systemBlocks.Add(WithCacheControlFrom(block, tc));
                                break;
                        }
                    }

                    if (systemBlocks.Count > 0)
                    {
                        List<BetaTextBlockParam> textBlocks =
                        [
                            .. systemBlocks
                                .Select(static b => b.Value)
                                .OfType<BetaTextBlockParam>(),
                        ];
                        if (messageParams.Count == 0 && textBlocks.Count == systemBlocks.Count)
                        {
                            // A system message cannot be the first entry in `messages`; leading
                            // system instructions go to the top-level `system` property, which
                            // only takes text.
                            (systemMessages ??= []).AddRange(textBlocks);
                        }
                        else
                        {
                            // A system message that appears mid-conversation, or one carrying
                            // blocks other than text (such as `tool_addition`), is emitted as a
                            // `{ "role": "system" }` message at its position, as-is. The API
                            // rejects the request if the model or the placement does not support
                            // it.
                            messageParams.Add(
                                new BetaSystemMessageParam { Content = systemBlocks }
                            );
                        }
                    }

                    continue;
                }

                List<BetaContentBlockParam> contents = [];

                IList<AIContent> messageContents =
                    message.Role == ChatRole.Assistant
                        ? [.. TextBlockHistory.JoinCitedText(message.Contents)]
                        : message.Contents;
                AIContent? lastText = messageContents.LastOrDefault(c =>
                    c is TextContent t && !string.IsNullOrWhiteSpace(t.Text)
                );

                foreach (AIContent content in messageContents)
                {
                    switch (content)
                    {
                        case AIContent ac
                            when ac.RawRepresentation is BetaContentBlockParam rawContent:
                            contents.Add(rawContent);
                            break;

                        // The API takes server tool blocks in assistant messages only.
                        case AIContent ac
                            when message.Role == ChatRole.Assistant
                                && serverToolBlocks.TryGetValue(ac, out JsonElement block):
                            if (ServerToolHistory.GetRequiredBeta(block) is { } beta)
                            {
                                historyBetas.Add(beta);
                            }

                            contents.Add(
                                JsonSerializer.Deserialize<BetaContentBlockParam>(
                                    block,
                                    ModelBase.SerializerOptions
                                )!
                            );
                            break;

                        case TextContent tc:
                            string text = tc.Text;
                            if (message.Role == ChatRole.Assistant)
                            {
                                // The API refuses a final assistant message that ends in whitespace,
                                // so each message's last text is trimmed. An earlier text's trailing
                                // space can separate two words.
                                if (ReferenceEquals(tc, lastText))
                                {
                                    text = text.TrimEnd();
                                }

                                if (!string.IsNullOrWhiteSpace(text))
                                {
                                    BetaTextBlockParam textBlock = new() { Text = text };
                                    if (tc.GetCitations() is { Count: > 0 } citations)
                                    {
                                        textBlock = textBlock with
                                        {
                                            Citations =
                                            [
                                                .. citations.Select(c =>
                                                    JsonSerializer.Deserialize<BetaTextCitationParam>(
                                                        c,
                                                        ModelBase.SerializerOptions
                                                    )!
                                                ),
                                            ],
                                        };
                                    }

                                    contents.Add(WithCacheControlFrom(textBlock, tc));
                                }
                            }
                            else if (!string.IsNullOrWhiteSpace(text))
                            {
                                contents.Add(
                                    WithCacheControlFrom(
                                        new BetaTextBlockParam() { Text = text },
                                        tc
                                    )
                                );
                            }
                            break;

                        case TextReasoningContent
                        {
                            ProtectedData: IncompleteThinkingMarker.ProtectedData
                        }:
                            break;

                        // redacted_thinking carries opaque data; a thinking block carries text plus a
                        // signature, and its text is empty whenever display was omitted, so empty text
                        // alone can't tell the two apart. Only content that came back as redacted is
                        // sent as redacted; anything else with a signature round-trips as thinking.
                        // RawRepresentation identifies it until the history is serialized, and the
                        // marker after that.
                        case TextReasoningContent { ProtectedData: { } redactedData } trc
                            when trc.RawRepresentation
                                is BetaRedactedThinkingBlock
                                    or Anthropic.Models.Messages.RedactedThinkingBlock
                                || trc.IsMarkedRedacted():
                            contents.Add(
                                WithCacheControlFrom(
                                    new BetaRedactedThinkingBlockParam() { Data = redactedData },
                                    trc
                                )
                            );
                            break;

                        case TextReasoningContent trc
                            when !string.IsNullOrEmpty(trc.Text)
                                || !string.IsNullOrEmpty(trc.ProtectedData):
                            contents.Add(
                                WithCacheControlFrom(
                                    new BetaThinkingBlockParam()
                                    {
                                        Thinking = trc.Text,
                                        Signature = trc.ProtectedData ?? string.Empty,
                                    },
                                    trc
                                )
                            );
                            break;

                        case DataContent dc when dc.HasTopLevelMediaType("image"):
                            contents.Add(
                                WithCacheControlFrom(
                                    new BetaImageBlockParam()
                                    {
                                        Source = new(
                                            new BetaBase64ImageSource()
                                            {
                                                Data = dc.Base64Data.ToString(),
                                                MediaType = dc.MediaType,
                                            }
                                        ),
                                    },
                                    dc
                                )
                            );
                            break;

                        case DataContent dc
                            when string.Equals(
                                dc.MediaType,
                                "application/pdf",
                                StringComparison.OrdinalIgnoreCase
                            ):
                            contents.Add(
                                WithCacheControlFrom(
                                    new BetaRequestDocumentBlock()
                                    {
                                        Source = new(
                                            new BetaBase64PdfSource()
                                            {
                                                Data = dc.Base64Data.ToString(),
                                            }
                                        ),
                                    },
                                    dc
                                )
                            );
                            break;

                        case DataContent dc when dc.HasTopLevelMediaType("text"):
                            contents.Add(
                                WithCacheControlFrom(
                                    new BetaRequestDocumentBlock()
                                    {
                                        Source = new(
                                            new BetaPlainTextSource()
                                            {
#if NET
                                                Data = Encoding.UTF8.GetString(dc.Data.Span),
#else
                                                Data = Encoding.UTF8.GetString(dc.Data.ToArray()),
#endif
                                            }
                                        ),
                                    },
                                    dc
                                )
                            );
                            break;

                        case UriContent uc when uc.HasTopLevelMediaType("image"):
                            contents.Add(
                                WithCacheControlFrom(
                                    new BetaImageBlockParam()
                                    {
                                        Source = new(
                                            new BetaUrlImageSource() { Url = uc.Uri.AbsoluteUri }
                                        ),
                                    },
                                    uc
                                )
                            );
                            break;

                        case UriContent uc
                            when string.Equals(
                                uc.MediaType,
                                "application/pdf",
                                StringComparison.OrdinalIgnoreCase
                            ):
                            contents.Add(
                                WithCacheControlFrom(
                                    new BetaRequestDocumentBlock()
                                    {
                                        Source = new(
                                            new BetaUrlPdfSource() { Url = uc.Uri.AbsoluteUri }
                                        ),
                                    },
                                    uc
                                )
                            );
                            break;

                        case CodeInterpreterInputs.Upload { File: var file }:
                            hasHostedFiles = true;
                            contents.Add(
                                WithCacheControlFrom(
                                    new BetaContainerUploadBlockParam(file.FileId),
                                    file
                                )
                            );
                            break;

                        case HostedFileContent fc when fc.HasTopLevelMediaType("image"):
                            hasHostedFiles = true;
                            contents.Add(
                                new BetaImageBlockParam()
                                {
                                    Source = new(new BetaFileImageSource(fc.FileId)),
                                }
                            );
                            break;

                        case HostedFileContent fc:
                            hasHostedFiles = true;
                            contents.Add(
                                WithCacheControlFrom(
                                    new BetaRequestDocumentBlock()
                                    {
                                        Source = new(new BetaFileDocumentSource(fc.FileId)),
                                    },
                                    fc
                                )
                            );
                            break;

                        case FunctionCallContent fcc:
                            BetaToolUseBlockParam toolUse = new()
                            {
                                ID = fcc.CallId,
                                Name = fcc.Name,
                                Input =
                                    fcc.Arguments?.ToDictionary(
                                        e => e.Key,
                                        e =>
                                            e.Value is JsonElement je
                                                ? je
                                                : JsonSerializer.SerializeToElement(
                                                    e.Value,
                                                    AIJsonUtilities.DefaultOptions.GetTypeInfo(
                                                        typeof(object)
                                                    )
                                                )
                                    ) ?? [],
                            };

                            if (
                                fcc.RawRepresentation switch
                                {
                                    BetaToolUseBlock raw => raw.ToolsetName,
                                    BetaToolUseBlockParam raw => raw.ToolsetName,
                                    _ => null,
                                }
                                is string toolsetName
                            )
                            {
                                toolUse = toolUse with { ToolsetName = toolsetName };
                                (toolsetNames ??= [])[fcc.CallId] = toolsetName;
                            }

                            contents.Add(WithCacheControlFrom(toolUse, fcc));
                            break;

                        case FunctionResultContent frc:
                            object? toolOutput = toolResults.GetResult(frc);
                            BetaToolResultBlockParamContent result = toolOutput switch
                            {
                                BetaToolResultBlockParamContent btrbpc => btrbpc,

                                string s => new(s),

                                AIContent aiContent => new(
                                    ToResultBlocks([aiContent], ref hasHostedFiles)
                                ),

                                IEnumerable<AIContent> aiContents => new(
                                    ToResultBlocks(aiContents, ref hasHostedFiles)
                                ),

                                _ => new(
                                    JsonSerializer.Serialize(
                                        frc.Result,
                                        AIJsonUtilities.DefaultOptions.GetTypeInfo(typeof(object))
                                    )
                                ),
                            };

                            static IReadOnlyList<Block> ToResultBlocks(
                                IEnumerable<AIContent> aiContents,
                                ref bool hasHostedFiles
                            )
                            {
                                List<Block> blocks = [];
                                foreach (AIContent ac in aiContents)
                                {
                                    switch (ac)
                                    {
                                        case AIContent ai
                                            when ai.RawRepresentation is Block rawBlock:
                                            blocks.Add(rawBlock);
                                            break;

                                        case TextContent tc:
                                            blocks.Add(
                                                new Block(
                                                    new BetaTextBlockParam() { Text = tc.Text }
                                                )
                                            );
                                            break;

                                        case DataContent dc when dc.HasTopLevelMediaType("image"):
                                            blocks.Add(
                                                new Block(
                                                    new BetaImageBlockParam()
                                                    {
                                                        Source = new(
                                                            new BetaBase64ImageSource()
                                                            {
                                                                Data = dc.Base64Data.ToString(),
                                                                MediaType = dc.MediaType,
                                                            }
                                                        ),
                                                    }
                                                )
                                            );
                                            break;

                                        case DataContent dc
                                            when string.Equals(
                                                dc.MediaType,
                                                "application/pdf",
                                                StringComparison.OrdinalIgnoreCase
                                            ):
                                            blocks.Add(
                                                new Block(
                                                    new BetaRequestDocumentBlock()
                                                    {
                                                        Source = new(
                                                            new BetaBase64PdfSource()
                                                            {
                                                                Data = dc.Base64Data.ToString(),
                                                            }
                                                        ),
                                                    }
                                                )
                                            );
                                            break;

                                        case DataContent dc when dc.HasTopLevelMediaType("text"):
                                            blocks.Add(
                                                new Block(
                                                    new BetaRequestDocumentBlock()
                                                    {
                                                        Source = new(
                                                            new BetaPlainTextSource()
                                                            {
#if NET
                                                                Data = Encoding.UTF8.GetString(
                                                                    dc.Data.Span
                                                                ),
#else
                                                                Data = Encoding.UTF8.GetString(
                                                                    dc.Data.ToArray()
                                                                ),
#endif
                                                            }
                                                        ),
                                                    }
                                                )
                                            );
                                            break;

                                        case UriContent uc when uc.HasTopLevelMediaType("image"):
                                            blocks.Add(
                                                new Block(
                                                    new BetaImageBlockParam()
                                                    {
                                                        Source = new(
                                                            new BetaUrlImageSource()
                                                            {
                                                                Url = uc.Uri.AbsoluteUri,
                                                            }
                                                        ),
                                                    }
                                                )
                                            );
                                            break;

                                        case UriContent uc
                                            when string.Equals(
                                                uc.MediaType,
                                                "application/pdf",
                                                StringComparison.OrdinalIgnoreCase
                                            ):
                                            blocks.Add(
                                                new Block(
                                                    new BetaRequestDocumentBlock()
                                                    {
                                                        Source = new(
                                                            new BetaUrlPdfSource()
                                                            {
                                                                Url = uc.Uri.AbsoluteUri,
                                                            }
                                                        ),
                                                    }
                                                )
                                            );
                                            break;

                                        case HostedFileContent fc
                                            when fc.HasTopLevelMediaType("image"):
                                            hasHostedFiles = true;
                                            blocks.Add(
                                                new Block(
                                                    new BetaImageBlockParam()
                                                    {
                                                        Source = new(
                                                            new BetaFileImageSource(fc.FileId)
                                                        ),
                                                    }
                                                )
                                            );
                                            break;

                                        case HostedFileContent fc:
                                            hasHostedFiles = true;
                                            blocks.Add(
                                                new Block(
                                                    new BetaRequestDocumentBlock()
                                                    {
                                                        Source = new(
                                                            new BetaFileDocumentSource(fc.FileId)
                                                        ),
                                                    }
                                                )
                                            );
                                            break;

                                        default:
                                            blocks.Add(
                                                new Block(
                                                    new BetaTextBlockParam()
                                                    {
                                                        Text = JsonSerializer.Serialize(
                                                            ac,
                                                            AIJsonUtilities.DefaultOptions.GetTypeInfo(
                                                                typeof(object)
                                                            )
                                                        ),
                                                    }
                                                )
                                            );
                                            break;
                                    }
                                }

                                return blocks;
                            }

                            BetaToolResultBlockParam toolResult = new()
                            {
                                ToolUseID = frc.CallId,
                                IsError = toolResults.IsError(frc),
                                Content = result,
                            };

                            if (
                                toolsetNames is not null
                                && toolsetNames.TryGetValue(
                                    frc.CallId,
                                    out string? resultToolsetName
                                )
                            )
                            {
                                toolResult = toolResult with { ToolsetName = resultToolsetName };
                            }

                            contents.Add(WithCacheControlFrom(toolResult, frc));
                            break;
                    }
                }

                if (contents.Count == 0)
                {
                    continue;
                }

                messageParams.Add(
                    message.Role == ChatRole.Assistant
                        ? new BetaAssistantMessageParam { Content = contents }
                        : new BetaUserMessageParam { Content = contents }
                );
            }

            return messageParams;
        }

        /// <summary>
        /// Applies cache control from an <see cref="AIContent"/> to a beta content block param if configured.
        /// </summary>
        /// <remarks>
        /// Converts from <see cref="Anthropic.Models.Messages.CacheControlEphemeral"/> (used by the extension)
        /// to <see cref="BetaCacheControlEphemeral"/> (used by the beta API).
        /// Note: BetaThinkingBlockParam and BetaRedactedThinkingBlockParam do not support cache control.
        /// </remarks>
        private static T WithCacheControlFrom<T>(T block, AIContent content)
            where T : class
        {
            var cacheControl = content.GetCacheControl();
            if (cacheControl is null)
            {
                return block;
            }

            var betaCacheControl = ToBetaCacheControl(cacheControl);

            return block switch
            {
                BetaTextBlockParam tb => (tb with { CacheControl = betaCacheControl }) as T
                    ?? block,
                BetaImageBlockParam ib => (ib with { CacheControl = betaCacheControl }) as T
                    ?? block,
                BetaRequestDocumentBlock db => (db with { CacheControl = betaCacheControl }) as T
                    ?? block,
                BetaContainerUploadBlockParam cub => (cub with { CacheControl = betaCacheControl })
                    as T
                    ?? block,
                BetaToolUseBlockParam tub => (tub with { CacheControl = betaCacheControl }) as T
                    ?? block,
                BetaToolResultBlockParam trb => (trb with { CacheControl = betaCacheControl }) as T
                    ?? block,
                _ => block,
            };
        }

        /// <summary>
        /// Converts the non-beta <see cref="Anthropic.Models.Messages.CacheControlEphemeral"/> (the type
        /// <see cref="AIContentCacheExtensions"/> hands callers) to <see cref="BetaCacheControlEphemeral"/>,
        /// so the same cache-control values work with both the beta and non-beta clients.
        /// </summary>
        private static BetaCacheControlEphemeral ToBetaCacheControl(
            Anthropic.Models.Messages.CacheControlEphemeral cacheControl
        ) =>
            // Ttl exists in both namespaces; fully qualified names disambiguate.
            new()
            {
                Ttl = cacheControl.Ttl?.Value() switch
                {
                    Anthropic.Models.Messages.Ttl.Ttl5m => Anthropic.Models.Beta.Messages.Ttl.Ttl5m,
                    Anthropic.Models.Messages.Ttl.Ttl1h => Anthropic.Models.Beta.Messages.Ttl.Ttl1h,
                    _ => null,
                },
            };

        private MessageCreateParams GetMessageCreateParams(
            List<BetaMessageParam> messages,
            List<BetaTextBlockParam>? systemMessages,
            ChatOptions? options,
            bool hasHostedFiles,
            HashSet<string> historyBetas
        )
        {
            // Get the initial MessageCreateParams, either with a raw representation provided by the options
            // or with only the required properties set.
            MessageCreateParams? createParams =
                options?.RawRepresentationFactory?.Invoke(this) as MessageCreateParams;

            // Anthropic requires at least one message. If no messages were provided either directly
            // or via the RawRepresentationFactory, add an empty message.
            var createParamsOriginalMessages = createParams?.Messages;
            if (createParamsOriginalMessages is not { Count: > 0 } && messages.Count == 0)
            {
                messages.Add(new BetaUserMessageParam { Content = new("\u200b") }); // zero-width space
            }

            if (createParams is not null)
            {
                // Merge any messages preconfigured on the params with the ones provided to the IChatClient.
                createParams = createParams with
                {
                    Messages = [.. createParamsOriginalMessages ?? [], .. messages],
                };
            }
            else
            {
                createParams = new MessageCreateParams()
                {
                    MaxTokens = options?.MaxOutputTokens ?? _defaultMaxTokens,
                    Messages = messages,
                    Model =
                        options?.ModelId
                        ?? _defaultModelId
                        ?? throw new InvalidOperationException(
                            "Model ID must be specified either in ChatOptions or as the default for the client."
                        ),
                };
            }

            HashSet<string>? betaHeaders = createParams.Betas is { Count: > 0 }
                ? [.. createParams.Betas]
                : null;
            int originalBetaHeadersCount = betaHeaders?.Count ?? 0;

            if (hasHostedFiles)
            {
                (betaHeaders ??= []).Add("files-api-2025-04-14");
            }

            // The API refuses some of the history's blocks without their beta. Add it unless the
            // caller already asked for that beta with another date, such as mcp-client-2025-04-04.
            var newestFirst = historyBetas.OrderByDescending(b => b, StringComparer.Ordinal);
            foreach (string beta in newestFirst)
            {
                string anyVersion = beta.Substring(0, beta.Length - "yyyy-mm-dd".Length);

                // A caller that sets MCP servers already sends an MCP beta, maybe in the client's
                // headers, which createParams.Betas doesn't include.
                bool callerSendsIt =
                    (anyVersion == "mcp-client-" && createParams.McpServers is { Count: > 0 })
                    || betaHeaders?.Any(b => b.StartsWith(anyVersion, StringComparison.Ordinal))
                        is true;
                if (!callerSendsIt)
                {
                    (betaHeaders ??= []).Add(beta);
                }
            }

            // The context_management parameter is beta-gated: if a raw-representation
            // template carries it without the beta opt-in, the API rejects the request
            // with "context_management: Extra inputs are not permitted". This includes a
            // property explicitly initialized to null, which serializes as JSON null.
            if (createParams.RawBodyData.ContainsKey("context_management"))
            {
                (betaHeaders ??= []).Add("context-management-2025-06-27");
            }

            if (options is not null)
            {
                if (options.Instructions is { } instructions)
                {
                    (systemMessages ??= []).Add(new BetaTextBlockParam() { Text = instructions });
                }

                if (
                    createParams.OutputConfig?.Format is null
                    && options.ResponseFormat is { } responseFormat
                )
                {
                    switch (responseFormat)
                    {
                        case ChatResponseFormatJson formatJson when formatJson.Schema is not null:
                            JsonElement schema = AnthropicClientExtensions
                                .JsonSchemaTransformCache.GetOrCreateTransformedSchema(formatJson)
                                .GetValueOrDefault();
                            if (
                                schema.ValueKind is JsonValueKind.Object
                                && schema.TryGetProperty("properties", out JsonElement properties)
                                && properties.ValueKind is JsonValueKind.Object
                            )
                            {
                                // Preserve all top-level schema keywords (e.g. $defs,
                                // description, title) so $ref references remain resolvable; only
                                // override type/additionalProperties to satisfy API requirements.
                                var schemaDict = new Dictionary<string, JsonElement>(
                                    StringComparer.Ordinal
                                );
                                foreach (JsonProperty p in schema.EnumerateObject())
                                {
                                    schemaDict[p.Name] = p.Value;
                                }
                                schemaDict["type"] = JsonElement.Parse("\"object\"");
                                schemaDict["additionalProperties"] = JsonElement.Parse("false");

                                createParams = createParams with
                                {
                                    OutputConfig = (
                                        createParams.OutputConfig ?? new BetaOutputConfig()
                                    ) with
                                    {
                                        Format = new BetaJsonOutputFormat() { Schema = schemaDict },
                                    },
                                };
                            }
                            break;
                    }
                }

                if (options.StopSequences is { Count: > 0 } stopSequences)
                {
                    createParams = createParams.StopSequences is { } existingSequences
                        ? createParams with
                        {
                            StopSequences = [.. existingSequences, .. stopSequences],
                        }
                        : createParams with
                        {
                            StopSequences = [.. stopSequences],
                        };
                }

                if (options.Tools is { } tools)
                {
                    List<BetaToolUnion>? createdTools = createParams.Tools?.ToList();
                    List<BetaRequestMcpServerUrlDefinition>? mcpServers =
                        createParams.McpServers?.ToList();
                    List<BetaSkillParams>? skills = null;
                    HashSet<string?>? ownToolsetServers = null;
                    foreach (var tool in tools)
                    {
                        switch (tool)
                        {
                            case BetaSkillsParamsAITool skillTool:
                                (betaHeaders ??= []).Add("skills-2025-10-02");
                                betaHeaders.Add("code-execution-2025-08-25");

                                (skills ??= []).Add(skillTool.SkillParams);
                                break;

                            case BetaToolUnionAITool raw:
                                (createdTools ??= []).Add(raw.Tool);
                                break;

                            case AIFunctionDeclaration af:
                                JsonElement inputSchema =
                                    AnthropicClientExtensions.JsonSchemaTransformCache.GetOrCreateTransformedSchema(
                                        af
                                    );
                                Dictionary<string, JsonElement> schemaData = [];
                                if (inputSchema.ValueKind is JsonValueKind.Object)
                                {
                                    foreach (JsonProperty p in inputSchema.EnumerateObject())
                                    {
                                        schemaData[p.Name] = p.Value;
                                    }
                                }

                                BetaTool functionTool = new()
                                {
                                    Name = af.Name,
                                    Description = af.Description,
                                    InputSchema = new InputSchema(schemaData),
                                    DeferLoading = GetValue<bool?>(
                                        af,
                                        nameof(BetaTool.DeferLoading)
                                    ),
                                    Strict = GetValue<bool?>(af, nameof(BetaTool.Strict)),
                                    InputExamples = GetValue<List<Dictionary<string, JsonElement>>>(
                                        af,
                                        nameof(BetaTool.InputExamples)
                                    ),
                                    AllowedCallers = GetValue<
                                        List<ApiEnum<string, BetaToolAllowedCaller>>
                                    >(af, nameof(BetaTool.AllowedCallers)),
                                };
                                // cache_control is nullable on the wire: set it only when supplied,
                                // since initializing it to null would serialize an explicit null.
                                // The non-beta CacheControlEphemeral is accepted too (as it is for
                                // message content), so the same value works with both clients.
                                BetaCacheControlEphemeral? cacheControl =
                                    GetValue<BetaCacheControlEphemeral>(
                                        af,
                                        nameof(BetaTool.CacheControl)
                                    )
                                    ?? (
                                        GetValue<Anthropic.Models.Messages.CacheControlEphemeral>(
                                            af,
                                            nameof(BetaTool.CacheControl)
                                        )
                                            is { } nonBetaCacheControl
                                            ? ToBetaCacheControl(nonBetaCacheControl)
                                            : null
                                    );
                                if (cacheControl is not null)
                                {
                                    functionTool = functionTool with
                                    {
                                        CacheControl = cacheControl,
                                    };
                                }
                                (createdTools ??= []).Add(functionTool);

                                static T? GetValue<T>(AIFunctionDeclaration af, string name) =>
                                    af.AdditionalProperties?.TryGetValue(name, out var value)
                                        is true
                                    && value is T tValue
                                        ? tValue
                                        : default;
                                break;

                            case HostedWebSearchTool:
                                (createdTools ??= []).Add(new BetaWebSearchTool20250305());
                                break;

                            case HostedCodeInterpreterTool:
                                (betaHeaders ??= []).Add("code-execution-2025-08-25");
                                (createdTools ??= []).Add(new BetaCodeExecutionTool20250825());
                                break;

                            case HostedMcpServerTool mcp:
                                if (betaHeaders?.Contains("mcp-client-2026-11-21") is not true)
                                {
                                    (betaHeaders ??= []).Add("mcp-client-2025-11-20");
                                }

                                ownToolsetServers ??=
                                [
                                    .. (createParams.Tools ?? [])
                                        .Concat(
                                            tools.OfType<BetaToolUnionAITool>().Select(t => t.Tool)
                                        )
                                        .Where(t => t.Json.Text("type") == "mcp_toolset")
                                        .Select(t => t.Json.Text("mcp_server_name")),
                                ];

                                // Callers can refer to the server by the tool's name.
                                string serverName =
                                    ownToolsetServers.Contains(mcp.Name)
                                    && !ownToolsetServers.Contains(mcp.ServerName)
                                    && !(createParams.McpServers ?? [])
                                        .Select(s => s.RawData.Text("name"))
                                        .Concat(
                                            tools
                                                .OfType<HostedMcpServerTool>()
                                                .Select(t => t.ServerName)
                                        )
                                        .Contains(mcp.Name)
                                        ? mcp.Name
                                        : mcp.ServerName;
                                (mcpServers ??= []).Add(ToMcpServer(mcp, serverName));

                                if (mcp.AllowedTools is { } allowedTools)
                                {
                                    (createdTools ??= []).Add(
                                        new BetaMcpToolset(serverName)
                                        {
                                            DefaultConfig = new() { Enabled = false },
                                            Configs = allowedTools
                                                .Distinct()
                                                .ToDictionary(
                                                    name => name,
                                                    _ => new BetaMcpToolConfig() { Enabled = true }
                                                ),
                                        }
                                    );
                                }
                                // The API takes one toolset per server, so the caller's own stands
                                // in for one that would only name the server.
                                else if (!ownToolsetServers.Contains(serverName))
                                {
                                    (createdTools ??= []).Add(new BetaMcpToolset(serverName));
                                }
                                break;
                        }
                    }

                    if (skills?.Count > 0)
                    {
                        // Read the request body, not Container: its Value is null when it was given as
                        // a JsonElement or parsed with a skill type this version doesn't know, and the
                        // caller may have disposed that element's document. The body has its own copy.
                        createParams.RawBodyData.TryGetValue("container", out JsonElement existing);
                        BetaContainerParams container =
                            existing.ValueKind switch
                            {
                                JsonValueKind.Object => existing.Deserialize<BetaContainerParams>(
                                    ModelBase.SerializerOptions
                                ),
                                JsonValueKind.String => new() { ID = existing.GetString() },
                                _ => null,
                            } ?? new();

                        createParams = createParams with
                        {
                            Container = container with
                            {
                                Skills = [.. container.Skills ?? [], .. skills],
                            },
                        };

                        // Ensure code execution tool is present
                        bool hasCodeExecutionTool = createdTools?.Any(IsCodeExecution) == true;
                        if (!hasCodeExecutionTool)
                        {
                            (betaHeaders ??= []).Add("code-execution-2025-08-25");
                            (createdTools ??= []).Add(new BetaCodeExecutionTool20250825());
                        }
                    }

                    if (createdTools?.Count > 0)
                    {
                        createParams = createParams with { Tools = createdTools };
                    }

                    if (mcpServers?.Count > 0)
                    {
                        createParams = createParams with { McpServers = mcpServers };
                    }
                }

                if (createParams.ToolChoice is null && options.ToolMode is { } toolMode)
                {
                    BetaToolChoice? toolChoice =
                        toolMode is AutoChatToolMode
                            ? new BetaToolChoiceAuto()
                            {
                                DisableParallelToolUse = !options.AllowMultipleToolCalls,
                            }
                        : toolMode is NoneChatToolMode ? new BetaToolChoiceNone()
                        // RequiredChatToolMode covers both "any tool" and "this tool";
                        // only RequiredFunctionName tells the two apart.
                        : toolMode is RequiredChatToolMode { RequiredFunctionName: { } name }
                            ? new BetaToolChoiceTool()
                            {
                                Name = name,
                                DisableParallelToolUse = !options.AllowMultipleToolCalls,
                            }
                        : toolMode is RequiredChatToolMode
                            ? new BetaToolChoiceAny()
                            {
                                DisableParallelToolUse = !options.AllowMultipleToolCalls,
                            }
                        : (BetaToolChoice?)null;
                    if (toolChoice is not null)
                    {
                        createParams = createParams with { ToolChoice = toolChoice };
                    }
                }

                if (createParams.Thinking is null && options.Reasoning is { } reasoning)
                {
                    long? budgetTokens = reasoning.Effort switch
                    {
                        ReasoningEffort.Low => 1024,
                        ReasoningEffort.Medium => 8192,
                        ReasoningEffort.High => 16384,
                        ReasoningEffort.ExtraHigh => 32768,
                        _ => null,
                    };

                    // Thinking counts towards max_tokens in both modes. A caller who didn't set a limit
                    // gets one with room for the budget plus the output; an explicit limit is sent as it
                    // is.
                    if (
                        budgetTokens is { } room
                        && createParams.MaxTokens <= room
                        && options.MaxOutputTokens is null
                    )
                    {
                        createParams = createParams with { MaxTokens = room + _defaultMaxTokens };
                    }

                    BetaThinkingConfigParam? thinkingConfig = null;
                    if (reasoning.Effort is ReasoningEffort.None)
                    {
                        thinkingConfig = new BetaThinkingConfigDisabled();
                    }
                    else if (_thinkingMode is AnthropicThinkingMode.Adaptive)
                    {
                        // Current models choose their own thinking budget from output_config.effort and
                        // reject a budget_tokens value, so there is no budget to fit under the limit.
                        // Reasoning with no Effort still turns thinking on, at the model's default effort.
                        Effort? effort = reasoning.Effort switch
                        {
                            ReasoningEffort.Low => Effort.Low,
                            ReasoningEffort.Medium => Effort.Medium,
                            ReasoningEffort.High => Effort.High,
                            ReasoningEffort.ExtraHigh => Effort.Xhigh,
                            _ => null,
                        };
                        if (effort is { } requested && createParams.OutputConfig?.Effort is null)
                        {
                            createParams = createParams with
                            {
                                OutputConfig = (
                                    createParams.OutputConfig ?? new BetaOutputConfig()
                                ) with
                                {
                                    Effort = requested,
                                },
                            };
                        }

                        thinkingConfig = AdaptiveThinking(reasoning.Output);
                    }
                    else if (budgetTokens is { } budget)
                    {
                        // Extended thinking, for models that predate adaptive thinking: the effort becomes
                        // a budget_tokens ceiling, which the API requires to be at least 1024 and below
                        // max_tokens. An explicit limit too small for that leaves no room to think in, so
                        // the request goes without. With no Effort there is no budget to send.
                        if (createParams.MaxTokens <= budget)
                        {
                            budget = createParams.MaxTokens - 1;
                        }

                        if (budget >= 1024)
                        {
                            thinkingConfig =
                                reasoning.Output is ReasoningOutput.None
                                    ? new BetaThinkingConfigEnabled(budget)
                                    {
                                        Display = BetaThinkingConfigEnabledDisplay.Omitted,
                                    }
                                    : new BetaThinkingConfigEnabled(budget);
                        }
                    }

                    if (thinkingConfig is not null)
                    {
                        createParams = createParams with { Thinking = thinkingConfig };
                    }
                }
            }

            if (systemMessages is not null)
            {
                if (createParams.System is { } existingSystem)
                {
                    if (existingSystem.Value is string existingMessage)
                    {
                        systemMessages.Insert(
                            0,
                            new BetaTextBlockParam() { Text = existingMessage }
                        );
                    }
                    else if (
                        existingSystem.Value is IReadOnlyList<BetaTextBlockParam> existingMessages
                    )
                    {
                        systemMessages.InsertRange(0, existingMessages);
                    }
                }

                createParams = createParams with { System = systemMessages };
            }

            if (betaHeaders is not null && betaHeaders.Count != originalBetaHeadersCount)
            {
                createParams = createParams with { Betas = [.. betaHeaders] };
            }

            // Merge the MEAI user-agent header with existing headers
            return AddMeaiHeaders(createParams);
        }

        private static bool IsCodeExecution(BetaToolUnion tool) =>
            tool.Value
                is BetaCodeExecutionTool20250522
                    or BetaCodeExecutionTool20250825
                    or BetaCodeExecutionTool20260120
                    or BetaCodeExecutionTool20260521;

        /// <summary>
        /// The adaptive thinking configuration for <paramref name="output"/>. Models that take adaptive
        /// thinking default to omitting thinking text, so callers who asked for reasoning output opt
        /// back in to it.
        /// </summary>
        private static BetaThinkingConfigAdaptive AdaptiveThinking(ReasoningOutput? output) =>
            output switch
            {
                ReasoningOutput.None => new BetaThinkingConfigAdaptive
                {
                    Display = Display.Omitted,
                },
                ReasoningOutput.Summary or ReasoningOutput.Full => new BetaThinkingConfigAdaptive
                {
                    Display = Display.Summarized,
                },
                _ => new BetaThinkingConfigAdaptive(),
            };

        private static BetaRequestMcpServerUrlDefinition ToMcpServer(
            HostedMcpServerTool mcp,
            string name
        )
        {
            // The API runs MCP tools itself, with no step at which the caller could approve a call.
            if (mcp.ApprovalMode is not (null or HostedMcpServerToolNeverRequireApprovalMode))
            {
                throw new AnthropicException(
                    $"MCP server '{mcp.ServerName}' requires approval for tool calls, which isn't supported. "
                        + "Set ApprovalMode to NeverRequire, and limit the tools with AllowedTools."
                );
            }

            BetaRequestMcpServerUrlDefinition server = new()
            {
                Name = name,
                Url = mcp.ServerAddress,
            };

            foreach (
                KeyValuePair<string, string> header in mcp.Headers
                    ?? Enumerable.Empty<KeyValuePair<string, string>>()
            )
            {
                if (
                    !string.Equals(header.Key, "Authorization", StringComparison.OrdinalIgnoreCase)
                    || !AuthenticationHeaderValue.TryParse(
                        header.Value,
                        out AuthenticationHeaderValue? authorization
                    )
                    || !string.Equals(
                        authorization.Scheme,
                        "Bearer",
                        StringComparison.OrdinalIgnoreCase
                    )
                    || authorization.Parameter is not { } token
                )
                {
                    throw new AnthropicException(
                        $"The '{header.Key}' header of MCP server '{mcp.ServerName}' can't be sent. "
                            + "Only an 'Authorization' header with a 'Bearer' token is supported."
                    );
                }

                server = server with { AuthorizationToken = token };
            }

            return server;
        }

        private static MessageCreateParams AddMeaiHeaders(MessageCreateParams createParams)
        {
            Dictionary<string, JsonElement> mergedHeaders = new(
                AnthropicClientExtensions.MeaiHeaderData
            );

            foreach (var header in createParams.RawHeaderData)
            {
                mergedHeaders[header.Key] = header.Value;
            }

            return MessageCreateParams.FromRawUnchecked(
                mergedHeaders,
                createParams.RawQueryData,
                createParams.RawBodyData
            );
        }

        private static UsageDetails ToUsageDetails(BetaUsage usage) =>
            ToUsageDetails(
                usage.InputTokens,
                usage.OutputTokens,
                usage.OutputTokensDetails?.ThinkingTokens,
                usage.CacheCreationInputTokens,
                usage.CacheReadInputTokens,
                usage.ServerToolUse
            );

        private static UsageDetails ToUsageDetails(
            long? inputTokens,
            long? outputTokens,
            long? thinkingTokens,
            long? cacheCreationInputTokens,
            long? cacheReadInputTokens,
            BetaServerToolUsage? serverToolUsage
        )
        {
            UsageDetails usageDetails = new()
            {
                // From https://platform.claude.com/docs/en/build-with-claude/prompt-caching:
                // "To calculate total input tokens:"
                // "total_input_tokens = cache_read_input_tokens + cache_creation_input_tokens + input_tokens"
                InputTokenCount = NullableSum(
                    NullableSum(cacheReadInputTokens, cacheCreationInputTokens),
                    inputTokens
                ),

                CachedInputTokenCount = cacheReadInputTokens,

                OutputTokenCount = outputTokens,

                ReasoningTokenCount = thinkingTokens,
            };

            usageDetails.TotalTokenCount = NullableSum(
                usageDetails.InputTokenCount,
                usageDetails.OutputTokenCount
            );

            if (cacheCreationInputTokens is > 0)
            {
                (usageDetails.AdditionalCounts ??= [])[nameof(BetaUsage.CacheCreationInputTokens)] =
                    cacheCreationInputTokens.Value;
            }

            if (serverToolUsage?.WebFetchRequests is > 0)
            {
                (usageDetails.AdditionalCounts ??= [])[
                    nameof(BetaServerToolUsage.WebFetchRequests)
                ] = serverToolUsage.WebFetchRequests;
            }

            if (serverToolUsage?.WebSearchRequests is > 0)
            {
                (usageDetails.AdditionalCounts ??= [])[
                    nameof(BetaServerToolUsage.WebSearchRequests)
                ] = serverToolUsage.WebSearchRequests;
            }

            return usageDetails;

            static long? NullableSum(long? a, long? b) =>
                a is not null || b is not null ? (a ?? 0) + (b ?? 0) : null;
        }

        private static ChatFinishReason? ToFinishReason(ApiEnum<string, BetaStopReason>? stopReason)
        {
            if (stopReason is null)
            {
                return null;
            }

            return stopReason.Value() switch
            {
                BetaStopReason.EndTurn or BetaStopReason.StopSequence => ChatFinishReason.Stop,
                BetaStopReason.MaxTokens or BetaStopReason.ModelContextWindowExceeded =>
                    ChatFinishReason.Length,
                BetaStopReason.ToolUse => ChatFinishReason.ToolCalls,
                BetaStopReason.Refusal => ChatFinishReason.ContentFilter,
                // Anything else (pause_turn, compaction, or a stop reason newer than this SDK) marks a turn
                // the caller has to act on, so surface the wire value instead of folding it into Stop.
                _ => FromRaw(stopReason.Raw()),
            };

            // ChatFinishReason rejects blank values; treat a blank stop_reason as a natural stop.
            static ChatFinishReason FromRaw(string raw) =>
                string.IsNullOrWhiteSpace(raw) ? ChatFinishReason.Stop : new(raw);
        }

        private static AIContent ContentBlockValueToAIContent(object? blockValue)
        {
            static AIContent FromBetaTextBlock(BetaTextBlock text)
            {
                TextContent tc = new(text.Text) { RawRepresentation = text };

                if (text.Citations is { Count: > 0 })
                {
                    tc.Annotations =
                    [
                        .. text.Citations.Select(ToAIAnnotation).OfType<AIAnnotation>(),
                    ];
                    tc.KeepCitations(text.Citations.Select(c => c.Json));
                }

                return tc;
            }

            static AIContent FromMcpResultContent(BetaMcpToolResultContent block) =>
                block.Value switch
                {
                    BetaTextBlock text => FromBetaTextBlock(text),
                    BetaMcpToolResultImageBlock
                    {
                        Source.Value: BetaBase64ImageSource source
                    } image => new DataContent(
                        Convert.FromBase64String(source.Data),
                        source.MediaType.Raw()
                    )
                    {
                        RawRepresentation = image,
                    },
                    _ => new AIContent { RawRepresentation = block },
                };

            switch (blockValue)
            {
                case BetaTextBlock text:
                    return FromBetaTextBlock(text);

                case BetaThinkingBlock thinking:
                    return new TextReasoningContent(thinking.Thinking)
                    {
                        ProtectedData = thinking.Signature,
                        RawRepresentation = thinking,
                    };

                case BetaRedactedThinkingBlock redactedThinking:
                    return new TextReasoningContent(string.Empty)
                    {
                        ProtectedData = redactedThinking.Data,
                        RawRepresentation = redactedThinking,
                    }.MarkRedacted();

                case BetaToolUseBlock toolUse:
                    var fcc = FunctionCallContent.CreateFromParsedArguments(
                        toolUse.RawData.TryGetValue("input", out JsonElement element)
                            ? element.GetRawText()
                            : "{}",
                        toolUse.ID,
                        toolUse.Name,
                        json =>
                            (Dictionary<string, object?>?)
                                JsonSerializer.Deserialize(
                                    json,
                                    AIJsonUtilities.DefaultOptions.GetTypeInfo(
                                        typeof(Dictionary<string, object?>)
                                    )
                                )
                    );
                    fcc.RawRepresentation = toolUse;
                    return fcc;

                case BetaMcpToolUseBlock mcpToolUse:
                    return new McpServerToolCallContent(
                        mcpToolUse.ID,
                        mcpToolUse.Name,
                        mcpToolUse.ServerName
                    )
                    {
                        Arguments = mcpToolUse.Input.ToDictionary(
                            e => e.Key,
                            e => (object?)e.Value
                        ),
                        RawRepresentation = mcpToolUse,
                    };

                case BetaMcpToolResultBlock mcpToolResult:
                    return new McpServerToolResultContent(mcpToolResult.ToolUseID)
                    {
                        Outputs = mcpToolResult.IsError
                            ?
                            [
                                new ErrorContent(
                                    mcpToolResult.Content.Value switch
                                    {
                                        string s => s,
                                        IReadOnlyList<BetaMcpToolResultContent> blocks =>
                                            string.Join(
                                                "\n",
                                                blocks
                                                    .Select(block => block.Value)
                                                    .OfType<BetaTextBlock>()
                                                    .Select(text => text.Text)
                                            ),
                                        _ => null,
                                    }
                                ),
                            ]
                            : mcpToolResult.Content.Value switch
                            {
                                string s => [new TextContent(s)],
                                IReadOnlyList<BetaMcpToolResultContent> blocks => blocks
                                    .Select(FromMcpResultContent)
                                    .ToList(),
                                _ => null,
                            },
                        RawRepresentation = mcpToolResult,
                    };

                case BetaCodeExecutionToolResultBlock ce:
                {
                    CodeInterpreterToolResultContent c = new(ce.ToolUseID)
                    {
                        RawRepresentation = ce,
                    };

                    if (ce.Content.TryPickError(out var ceError))
                    {
                        (c.Outputs ??= []).Add(
                            new ErrorContent(null)
                            {
                                ErrorCode = AnthropicClientExtensions.ToErrorCode(
                                    ceError.ErrorCode
                                ),
                            }
                        );
                    }

                    if (ce.Content.TryPickResultBlock(out var ceOutput))
                    {
                        if (!string.IsNullOrWhiteSpace(ceOutput.Stdout))
                        {
                            (c.Outputs ??= []).Add(new TextContent(ceOutput.Stdout));
                        }

                        if (!string.IsNullOrWhiteSpace(ceOutput.Stderr) || ceOutput.ReturnCode != 0)
                        {
                            (c.Outputs ??= []).Add(
                                new ErrorContent(ceOutput.Stderr)
                                {
                                    ErrorCode = ceOutput.ReturnCode.ToString(
                                        CultureInfo.InvariantCulture
                                    ),
                                }
                            );
                        }

                        if (ceOutput.Content is { Count: > 0 })
                        {
                            foreach (
                                var ceOutputContent in ceOutput.Content.Where(o =>
                                    o.Type.ToString() == "code_execution_output"
                                )
                            )
                            {
                                (c.Outputs ??= []).Add(
                                    new HostedFileContent(ceOutputContent.FileID)
                                );
                            }
                        }
                    }

                    if (ce.Content.TryPickEncryptedCodeExecutionResultBlock(out var ceEncrypted))
                    {
                        // Unlike with the non-encrypted case above, we skip Stdout, as here it's encrypted.

                        if (
                            !string.IsNullOrWhiteSpace(ceEncrypted.Stderr)
                            || ceEncrypted.ReturnCode != 0
                        )
                        {
                            (c.Outputs ??= []).Add(
                                new ErrorContent(ceEncrypted.Stderr)
                                {
                                    ErrorCode = ceEncrypted.ReturnCode.ToString(
                                        CultureInfo.InvariantCulture
                                    ),
                                }
                            );
                        }

                        if (ceEncrypted.Content is { Count: > 0 })
                        {
                            foreach (
                                var ceOutputContent in ceEncrypted.Content.Where(o =>
                                    o.Type.ToString() == "code_execution_output"
                                )
                            )
                            {
                                (c.Outputs ??= []).Add(
                                    new HostedFileContent(ceOutputContent.FileID)
                                );
                            }
                        }
                    }

                    return c;
                }

                case BetaBashCodeExecutionToolResultBlock ce:
                // This is the same as BetaCodeExecutionToolResultBlock but with a different type names.
                // Keep both of them in sync.
                {
                    CodeInterpreterToolResultContent c = new(ce.ToolUseID)
                    {
                        RawRepresentation = ce,
                    };

                    if (ce.Content.TryPickBetaBashCodeExecutionToolResultError(out var ceError))
                    {
                        (c.Outputs ??= []).Add(
                            new ErrorContent(null)
                            {
                                ErrorCode = AnthropicClientExtensions.ToErrorCode(
                                    ceError.ErrorCode
                                ),
                            }
                        );
                    }

                    if (ce.Content.TryPickBetaBashCodeExecutionResultBlock(out var ceOutput))
                    {
                        if (!string.IsNullOrWhiteSpace(ceOutput.Stdout))
                        {
                            (c.Outputs ??= []).Add(new TextContent(ceOutput.Stdout));
                        }

                        if (!string.IsNullOrWhiteSpace(ceOutput.Stderr) || ceOutput.ReturnCode != 0)
                        {
                            (c.Outputs ??= []).Add(
                                new ErrorContent(ceOutput.Stderr)
                                {
                                    ErrorCode = ceOutput.ReturnCode.ToString(
                                        CultureInfo.InvariantCulture
                                    ),
                                }
                            );
                        }

                        if (ceOutput.Content is { Count: > 0 })
                        {
                            foreach (
                                var ceOutputContent in ceOutput.Content.Where(o =>
                                    o.Type.ToString() == "bash_code_execution_output"
                                )
                            )
                            {
                                (c.Outputs ??= []).Add(
                                    new HostedFileContent(ceOutputContent.FileID)
                                );
                            }
                        }
                    }

                    return c;
                }

                case BetaServerToolUseBlock serverToolUse:
                {
                    Name nameValue = serverToolUse.Name.Value();
                    switch (nameValue)
                    {
                        case Name.WebSearch:
                        case Name.WebFetch:
                            WebSearchToolCallContent wsc = new(serverToolUse.ID)
                            {
                                RawRepresentation = serverToolUse,
                            };
                            if (
                                serverToolUse.Input?.TryGetValue(
                                    "query",
                                    out JsonElement queryElement
                                ) == true
                                && queryElement.ValueKind == JsonValueKind.String
                            )
                            {
                                (wsc.Queries ??= []).Add(queryElement.GetString()!);
                            }

                            return wsc;

                        case Name.CodeExecution:
                        case Name.BashCodeExecution:
                        case Name.TextEditorCodeExecution:
                            CodeInterpreterToolCallContent cic = new(serverToolUse.ID)
                            {
                                RawRepresentation = serverToolUse,
                            };

                            // CodeExecution (Python) uses "code"; Bash/TextEditor use "command".
                            if (
                                (
                                    serverToolUse.Input?.TryGetValue(
                                        "code",
                                        out JsonElement codeElement
                                    ) == true
                                    || serverToolUse.Input?.TryGetValue("command", out codeElement)
                                        == true
                                )
                                && codeElement.ValueKind == JsonValueKind.String
                            )
                            {
                                string code = codeElement.GetString()!;
                                string mediaType =
                                    nameValue == Name.CodeExecution ? "text/x-python"
                                    : nameValue == Name.BashCodeExecution ? "application/x-sh"
                                    : "text/plain";
                                (cic.Inputs ??= []).Add(
                                    new DataContent(Encoding.UTF8.GetBytes(code), mediaType)
                                );
                            }

                            return cic;

                        default:
                            return new ToolCallContent(serverToolUse.ID)
                            {
                                RawRepresentation = serverToolUse,
                            };
                    }
                }

                case BetaWebSearchToolResultBlock wsResult:
                {
                    WebSearchToolResultContent wsrc = new(wsResult.ToolUseID)
                    {
                        RawRepresentation = wsResult,
                    };

                    if (wsResult.Content.TryPickBetaWebSearchResultBlocks(out var searchResults))
                    {
                        foreach (var result in searchResults)
                        {
                            (wsrc.Outputs ??= []).Add(
                                new UriContent(
                                    result.Url,
                                    AnthropicClientExtensions.InferMediaTypeFromExtension(
                                        result.Url
                                    )
                                )
                                {
                                    RawRepresentation = result,
                                }
                            );
                        }
                    }
                    else if (wsResult.Content.TryPickError(out var wsError))
                    {
                        (wsrc.Outputs ??= []).Add(
                            new ErrorContent(null)
                            {
                                ErrorCode = AnthropicClientExtensions.ToErrorCode(
                                    wsError.ErrorCode
                                ),
                                RawRepresentation = wsError,
                            }
                        );
                    }

                    return wsrc;
                }

                case BetaWebFetchToolResultBlock wfResult:
                {
                    WebSearchToolResultContent wfrc = new(wfResult.ToolUseID)
                    {
                        RawRepresentation = wfResult,
                    };

                    if (wfResult.Content.TryPickBetaWebFetchBlock(out var fetchBlock))
                    {
                        (wfrc.Outputs ??= []).Add(
                            new UriContent(
                                fetchBlock.Url,
                                AnthropicClientExtensions.InferMediaTypeFromExtension(
                                    fetchBlock.Url
                                )
                            )
                            {
                                RawRepresentation = fetchBlock,
                            }
                        );
                    }
                    else if (
                        wfResult.Content.TryPickBetaWebFetchToolResultErrorBlock(out var wfError)
                    )
                    {
                        (wfrc.Outputs ??= []).Add(
                            new ErrorContent(null)
                            {
                                ErrorCode = AnthropicClientExtensions.ToErrorCode(
                                    wfError.ErrorCode
                                ),
                                RawRepresentation = wfError,
                            }
                        );
                    }

                    return wfrc;
                }

                case BetaTextEditorCodeExecutionToolResultBlock te:
                {
                    CodeInterpreterToolResultContent c = new(te.ToolUseID)
                    {
                        RawRepresentation = te,
                    };

                    if (
                        te.Content.TryPickBetaTextEditorCodeExecutionToolResultError(
                            out var teError
                        )
                    )
                    {
                        (c.Outputs ??= []).Add(
                            new ErrorContent(teError.ErrorMessage)
                            {
                                ErrorCode = AnthropicClientExtensions.ToErrorCode(
                                    teError.ErrorCode
                                ),
                                RawRepresentation = teError,
                            }
                        );
                    }
                    else if (
                        te.Content.TryPickBetaTextEditorCodeExecutionViewResultBlock(
                            out var viewResult
                        )
                    )
                    {
                        (c.Outputs ??= []).Add(
                            new TextContent(viewResult.Content) { RawRepresentation = viewResult }
                        );
                    }
                    else if (
                        te.Content.TryPickBetaTextEditorCodeExecutionCreateResultBlock(
                            out var createResult
                        )
                    )
                    {
                        (c.Outputs ??= []).Add(
                            new TextContent(
                                createResult.IsFileUpdate ? "File updated" : "File created"
                            )
                            {
                                RawRepresentation = createResult,
                            }
                        );
                    }
                    else if (
                        te.Content.TryPickBetaTextEditorCodeExecutionStrReplaceResultBlock(
                            out var replaceResult
                        )
                    )
                    {
                        (c.Outputs ??= []).Add(
                            new TextContent(
                                replaceResult.Lines is { Count: > 0 }
                                    ? string.Join("\n", replaceResult.Lines)
                                    : "String replacement applied"
                            )
                            {
                                RawRepresentation = replaceResult,
                            }
                        );
                    }

                    return c;
                }

                case BetaToolSearchToolResultBlock ts:
                    return new ToolResultContent(ts.ToolUseID) { RawRepresentation = ts };

                case BetaContainerUploadBlock containerUpload:
                    return new HostedFileContent(containerUpload.FileID)
                    {
                        RawRepresentation = containerUpload,
                    };

                default:
                    return new AIContent() { RawRepresentation = blockValue };
            }
        }

        private static AIContent CreateStreamingToolCallContent(StreamingFunctionData functionData)
        {
            string arguments = functionData.Arguments.ToString();

            BetaContentBlock? serverToolCall = functionData.RawRepresentation switch
            {
                BetaServerToolUseBlock serverToolUse => StreamedToolInput.WithMergedInput(
                    serverToolUse,
                    [arguments],
                    BetaServerToolUseBlock.FromRawUnchecked
                ),
                BetaMcpToolUseBlock mcpToolUse => StreamedToolInput.WithMergedInput(
                    mcpToolUse,
                    [arguments],
                    BetaMcpToolUseBlock.FromRawUnchecked
                ),
                _ => null,
            };
            if (serverToolCall is not null)
            {
                return functionData.Keeper.Keep(
                    ContentBlockValueToAIContent(serverToolCall.Value),
                    serverToolCall.Json
                );
            }

            if (
                arguments.Length == 0
                && functionData.RawRepresentation is BetaToolUseBlock toolUse
                && toolUse.RawData.TryGetValue("input", out JsonElement input)
                && input.GetRawText() != "{}"
            )
            {
                arguments = input.GetRawText();
            }

            var fcc = FunctionCallContent.CreateFromParsedArguments(
                arguments,
                functionData.CallId,
                functionData.Name,
                json =>
                    json.Length == 0
                        ? null
                        : (Dictionary<string, object?>?)
                            JsonSerializer.Deserialize(
                                json,
                                AIJsonUtilities.DefaultOptions.GetTypeInfo(
                                    typeof(Dictionary<string, object?>)
                                )
                            )
            );
            fcc.RawRepresentation = functionData.RawRepresentation;
            return fcc;
        }

        private static AIAnnotation? ToAIAnnotation(BetaTextCitation citation)
        {
            CitationAnnotation annotation = new()
            {
                Title = citation.Title ?? citation.DocumentTitle,
                Snippet = citation.CitedText,
                FileId = citation.FileID,
            };

            if (citation.TryPickCitationsWebSearchResultLocation(out var webSearchLocation))
            {
                annotation.Url = Uri.TryCreate(
                    webSearchLocation.Url,
                    UriKind.Absolute,
                    out Uri? url
                )
                    ? url
                    : null;
            }
            else if (citation.TryPickCitationSearchResultLocation(out var searchLocation))
            {
                annotation.Url = Uri.TryCreate(
                    searchLocation.Source,
                    UriKind.Absolute,
                    out Uri? url
                )
                    ? url
                    : null;
            }

            return annotation;
        }

        private static CitationAnnotation? ToAIAnnotation(Citation citation)
        {
            CitationAnnotation annotation = new()
            {
                Title = citation.Title ?? citation.DocumentTitle,
                Snippet = citation.CitedText,
                FileId = citation.FileID,
            };

            if (citation.TryPickBetaCitationsWebSearchResultLocation(out var webSearchLocation))
            {
                annotation.Url = Uri.TryCreate(
                    webSearchLocation.Url,
                    UriKind.Absolute,
                    out Uri? url
                )
                    ? url
                    : null;
            }
            else if (citation.TryPickBetaCitationSearchResultLocation(out var searchLocation))
            {
                annotation.Url = Uri.TryCreate(
                    searchLocation.Source,
                    UriKind.Absolute,
                    out Uri? url
                )
                    ? url
                    : null;
            }

            return annotation;
        }

        private sealed class StreamingFunctionData(ServerToolHistory.Keeper keeper)
        {
            public ServerToolHistory.Keeper Keeper { get; } = keeper;
            public string CallId { get; set; } = "";
            public string Name { get; set; } = "";
            public object? RawRepresentation { get; set; }
            public StringBuilder Arguments { get; } = new();
        }
    }

    private sealed class AnthropicHostedFileClient(IFileService fileService) : IHostedFileClient
    {
        private HostedFileClientMetadata? _metadata;

        /// <inheritdoc />
        void IDisposable.Dispose() { }

        /// <inheritdoc />
        public object? GetService(System.Type serviceType, object? serviceKey = null)
        {
            if (serviceType is null)
            {
                throw new ArgumentNullException(nameof(serviceType));
            }

            if (serviceKey is not null)
            {
                return null;
            }

            if (serviceType == typeof(HostedFileClientMetadata))
            {
                return _metadata ??= new(
                    "anthropic",
                    fileService is FileService { _client.BaseUrl: string baseUrl }
                        ? new Uri(baseUrl)
                        : null
                );
            }

            if (serviceType.IsInstanceOfType(this))
            {
                return this;
            }

            return null;
        }

        /// <inheritdoc />
        public async Task<HostedFileContent> UploadAsync(
            Stream content,
            string? mediaType,
            string? fileName,
            HostedFileClientOptions? options,
            CancellationToken cancellationToken
        )
        {
            if (content is null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            // Infer fileName/mediaType when not provided, matching the OpenAI provider's behavior:
            // https://github.com/dotnet/extensions/blob/1ebbf3879591843e2f9ec943e17efc7e4163c854/src/Libraries/Microsoft.Extensions.AI.OpenAI/OpenAIHostedFileClient.cs#L105-L107
            fileName ??= content is FileStream fs ? System.IO.Path.GetFileName(fs.Name) : null;
            mediaType ??= fileName is not null
                ? AnthropicClientExtensions.InferMediaTypeFromExtension(
                    System.IO.Path.GetExtension(fileName)
                )
                : null;
            fileName ??=
                $"{Guid.NewGuid():N}{AnthropicClientExtensions.InferExtensionFromMediaType(mediaType)}";

            var binaryContent = new BinaryContent { Stream = content, FileName = fileName };

            if (mediaType is not null)
            {
                binaryContent.ContentType = new MediaTypeHeaderValue(mediaType);
            }

            BetaFileMetadata result = await fileService.Upload(
                new FileUploadParams { File = binaryContent },
                cancellationToken
            );

            return ToHostedFileContent(result);
        }

        /// <inheritdoc />
        public async Task<HostedFileDownloadStream> DownloadAsync(
            string fileId,
            HostedFileClientOptions? options,
            CancellationToken cancellationToken
        )
        {
            ThrowIfFileIdInvalid(fileId);

            HttpResponse response = await fileService.Download(
                fileId,
                cancellationToken: cancellationToken
            );

            Stream stream = await response.ReadAsStream(cancellationToken);

            string? contentType = response.RawMessage.Content.Headers.ContentType?.MediaType;

            return new AnthropicHostedFileDownloadStream(stream, response, contentType, null);
        }

        /// <inheritdoc />
        public async Task<HostedFileContent?> GetFileInfoAsync(
            string fileId,
            HostedFileClientOptions? options,
            CancellationToken cancellationToken
        )
        {
            ThrowIfFileIdInvalid(fileId);

            BetaFileMetadata result = await fileService.RetrieveMetadata(
                fileId,
                cancellationToken: cancellationToken
            );

            return ToHostedFileContent(result);
        }

        /// <inheritdoc />
        public async IAsyncEnumerable<HostedFileContent> ListFilesAsync(
            HostedFileClientOptions? options,
            [EnumeratorCancellation] CancellationToken cancellationToken
        )
        {
            FileListPage page = await fileService.List(cancellationToken: cancellationToken);

            while (true)
            {
                foreach (BetaFileMetadata file in page.Items)
                {
                    yield return ToHostedFileContent(file);
                }

                if (!page.HasNext())
                {
                    break;
                }

                page = await page.Next(cancellationToken);
            }
        }

        /// <inheritdoc />
        public async Task<bool> DeleteAsync(
            string fileId,
            HostedFileClientOptions? options,
            CancellationToken cancellationToken
        )
        {
            ThrowIfFileIdInvalid(fileId);

            await fileService.Delete(fileId, cancellationToken: cancellationToken);
            return true;
        }

        private static void ThrowIfFileIdInvalid(string fileId)
        {
            if (fileId is null)
            {
                throw new ArgumentNullException(nameof(fileId));
            }

            if (fileId.Length == 0)
            {
                throw new ArgumentException("File ID cannot be empty.", nameof(fileId));
            }
        }

        private static HostedFileContent ToHostedFileContent(BetaFileMetadata metadata) =>
            new(metadata.ID)
            {
                MediaType = metadata.MimeType,
                Name = metadata.Filename,
                SizeInBytes = metadata.SizeBytes,
                CreatedAt = metadata.CreatedAt,
                RawRepresentation = metadata,
            };

        /// <summary>
        /// A <see cref="HostedFileDownloadStream"/> that wraps an Anthropic file download response.
        /// </summary>
        private sealed class AnthropicHostedFileDownloadStream(
            Stream innerStream,
            HttpResponse response,
            string? mediaType,
            string? fileName
        ) : HostedFileDownloadStream
        {
            public override string? MediaType => mediaType;

            public override string? FileName => fileName;

            public override bool CanRead => innerStream.CanRead;

            public override bool CanSeek => innerStream.CanSeek;

            public override bool CanWrite => false;

            public override long Length => innerStream.Length;

            public override long Position
            {
                get => innerStream.Position;
                set => innerStream.Position = value;
            }

            public override int Read(byte[] buffer, int offset, int count) =>
                innerStream.Read(buffer, offset, count);

            public override Task<int> ReadAsync(
                byte[] buffer,
                int offset,
                int count,
                CancellationToken cancellationToken
            ) => innerStream.ReadAsync(buffer, offset, count, cancellationToken);

            public override Task FlushAsync(CancellationToken cancellationToken) =>
                innerStream.FlushAsync(cancellationToken);

            public override IAsyncResult BeginRead(
                byte[] buffer,
                int offset,
                int count,
                AsyncCallback? callback,
                object? state
            ) => innerStream.BeginRead(buffer, offset, count, callback, state);

            public override int EndRead(IAsyncResult asyncResult) =>
                innerStream.EndRead(asyncResult);

            public override Task CopyToAsync(
                Stream destination,
                int bufferSize,
                CancellationToken cancellationToken
            ) => innerStream.CopyToAsync(destination, bufferSize, cancellationToken);

            public override int ReadByte() => innerStream.ReadByte();

            public override long Seek(long offset, SeekOrigin origin) =>
                innerStream.Seek(offset, origin);

            public override void SetLength(long value) => throw new NotSupportedException();

            public override void Write(byte[] buffer, int offset, int count) =>
                throw new NotSupportedException();

            public override void Flush() => innerStream.Flush();

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    innerStream.Dispose();
                    response.Dispose();
                }

                base.Dispose(disposing);
            }

#if NET
            public override int Read(Span<byte> buffer) => innerStream.Read(buffer);

            public override ValueTask<int> ReadAsync(
                Memory<byte> buffer,
                CancellationToken cancellationToken = default
            ) => innerStream.ReadAsync(buffer, cancellationToken);

            public override void CopyTo(Stream destination, int bufferSize) =>
                innerStream.CopyTo(destination, bufferSize);
#endif
        }
    }

    private sealed class BetaToolUnionAITool(BetaToolUnion tool) : AITool
    {
        public BetaToolUnion Tool => tool;

        // Toolsets have no `name`, so they keep the variant type name.
        public override string Name =>
            tool.Json is { ValueKind: JsonValueKind.Object } json
            && json.TryGetProperty("name", out JsonElement name)
            && name.ValueKind == JsonValueKind.String
                ? name.GetString()!
                : tool.Value?.GetType().Name ?? base.Name;

        public override object? GetService(System.Type serviceType, object? serviceKey = null) =>
            serviceKey is null && serviceType?.IsInstanceOfType(tool) is true
                ? tool
                : base.GetService(serviceType!, serviceKey);
    }

    private sealed class BetaSkillsParamsAITool(BetaSkillParams skillParams) : AITool
    {
        public BetaSkillParams SkillParams => skillParams;

        public override string Name => SkillParams.SkillID;

        public override object? GetService(System.Type serviceType, object? serviceKey = null) =>
            serviceKey is null && serviceType?.IsInstanceOfType(skillParams) is true
                ? skillParams
                : base.GetService(serviceType!, serviceKey);
    }
}
