using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Messages;
using System = System;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// Count the number of tokens in a Message.
///
/// <para>The Token Count API can be used to count the number of tokens in a Message,
/// including tools, images, and documents, without creating it.</para>
///
/// <para>Learn more about token counting in our [user guide](https://platform.claude.com/docs/en/build-with-claude/token-counting)</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class MessageCountTokensParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// Input messages.
    ///
    /// <para>Our models are trained to operate on alternating `user` and `assistant`
    /// conversational turns. When creating a new `Message`, you specify the prior
    /// conversational turns with the `messages` parameter, and the model then generates
    /// the next `Message` in the conversation. Consecutive `user` or `assistant`
    /// turns in your request will be combined into a single turn.</para>
    ///
    /// <para>Each input message must be an object with a `role` and `content`. You
    /// can specify a single `user`-role message, or you can include multiple `user`
    /// and `assistant` messages.</para>
    ///
    /// <para>If the final message uses the `assistant` role, the response content
    /// will continue immediately from the content in that message. This can be used
    /// to constrain part of the model's response. This is called prefill. On models
    /// that don't support prefill, creating a message that ends with a partial `assistant`
    /// response returns a 400 error. See [Prefill not supported](https://platform.claude.com/docs/en/api/errors#prefill-not-supported).</para>
    ///
    /// <para>Example with a single `user` message:</para>
    ///
    /// <para>```json [{"role": "user", "content": "Hello, Claude"}] ```</para>
    ///
    /// <para>Example with multiple conversational turns:</para>
    ///
    /// <para>```json [   {"role": "user", "content": "Hello there."},   {"role":
    /// "assistant", "content": "Hi, I'm Claude. How can I help you?"},   {"role":
    /// "user", "content": "Can you explain LLMs in plain English?"}, ] ```</para>
    ///
    /// <para>Example with a partially-filled response from Claude, for models that
    /// support prefill:</para>
    ///
    /// <para>```json [   {"role": "user", "content": "What's the Greek name for
    /// Sun? (A) Sol (B) Helios (C) Sun"},   {"role": "assistant", "content": "The
    /// best answer is ("}, ] ```</para>
    ///
    /// <para>Each input message `content` may be either a single `string` or an
    /// array of content blocks, where each block has a specific `type`. Using a `string`
    /// for `content` is shorthand for an array of one content block of type `"text"`.
    /// The following input messages are equivalent:</para>
    ///
    /// <para>```json {"role": "user", "content": "Hello, Claude"} ```</para>
    ///
    /// <para>```json {"role": "user", "content": [{"type": "text", "text": "Hello,
    /// Claude"}]} ```</para>
    ///
    /// <para>See [input examples](https://platform.claude.com/docs/en/build-with-claude/working-with-messages).</para>
    ///
    /// <para>Note that if you want to include a [system prompt](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/claude-prompting-best-practices#give-claude-a-role),
    /// you can use the top-level `system` parameter.</para>
    ///
    /// <para>There is a limit of 100,000 messages in a single request.</para>
    /// </summary>
    public required IReadOnlyList<BetaMessageParam> Messages
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullStruct<ImmutableArray<BetaMessageParam>>("messages");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<BetaMessageParam>>(
                "messages",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The model that will complete your prompt.
    ///
    /// <para>See [models](https://docs.anthropic.com/en/docs/models-overview) for
    /// additional details and options.</para>
    /// </summary>
    public required ApiEnum<string, Model> Model
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<ApiEnum<string, Model>>("model");
        }
        init { this._rawBodyData.Set("model", value); }
    }

    /// <summary>
    /// Declares which organization is billed when this body is sent to `/v1/messages`.
    /// Accepted here so that you can count the tokens of the exact body you will
    /// send, and otherwise ignored: counting tokens bills nobody, so no user profile
    /// is required.
    /// </summary>
    public BetaBillingPolicy? BillingPolicy
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaBillingPolicy>("billing_policy");
        }
        init { this._rawBodyData.Set("billing_policy", value); }
    }

    /// <summary>
    /// Top-level cache control automatically applies a cache_control marker to the
    /// last cacheable block in the request.
    /// </summary>
    public BetaCacheControlEphemeral? CacheControl
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaCacheControlEphemeral>("cache_control");
        }
        init { this._rawBodyData.Set("cache_control", value); }
    }

    /// <summary>
    /// Compaction configuration.
    ///
    /// <para>When set on `POST /v1/messages`, the request is a compaction request:
    /// the conversation in `messages` is summarized and the response holds only
    /// the resulting `compaction` block (`stop_reason` `"compaction"`), which later
    /// requests send first in `messages` in place of the messages it summarizes.
    /// `POST /v1/messages/count_tokens` accepts this parameter and ignores it: the
    /// count it returns is for the conversation in `messages` as sent. Cannot be
    /// combined with `context_management`.</para>
    /// </summary>
    public BetaCompactionConfig? Compaction
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaCompactionConfig>("compaction");
        }
        init { this._rawBodyData.Set("compaction", value); }
    }

    /// <summary>
    /// Context management configuration.
    ///
    /// <para>This allows you to control how Claude manages context across multiple
    /// requests, such as whether to clear function results or not.</para>
    /// </summary>
    public BetaContextManagementConfig? ContextManagement
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaContextManagementConfig>(
                "context_management"
            );
        }
        init { this._rawBodyData.Set("context_management", value); }
    }

    /// <summary>
    /// MCP servers to be utilized in this request
    /// </summary>
    public IReadOnlyList<BetaRequestMcpServerUrlDefinition>? McpServers
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<BetaRequestMcpServerUrlDefinition>
            >("mcp_servers");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("mcp_servers");
                return;
            }

            this._rawBodyData.Set<ImmutableArray<BetaRequestMcpServerUrlDefinition>?>(
                "mcp_servers",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Configuration options for the model's output, such as the output format.
    /// </summary>
    public BetaOutputConfig? OutputConfig
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaOutputConfig>("output_config");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("output_config");
                return;
            }

            this._rawBodyData.Set("output_config", value);
        }
    }

    /// <summary>
    /// A schema to specify Claude's output format in responses. `output_config.format`
    /// replaces this parameter. See [structured outputs](https://platform.claude.com/docs/en/build-with-claude/structured-outputs)
    /// </summary>
    [System::Obsolete(
        "Use `output_config.format` instead. This parameter will be removed in a future release."
    )]
    public BetaJsonOutputFormat? OutputFormat
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaJsonOutputFormat>("output_format");
        }
        init { this._rawBodyData.Set("output_format", value); }
    }

    /// <summary>
    /// Accepted here so that you can count the request that continues a paused turn.
    /// The request must match the paused request in the fields that this endpoint
    /// accepts. The block that the token stands for is counted. Counting does not
    /// use the token up.
    /// </summary>
    public BetaResumptionParam? Resumption
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaResumptionParam>("resumption");
        }
        init { this._rawBodyData.Set("resumption", value); }
    }

    /// <summary>
    /// The inference speed mode for this request. `"fast"` enables high output-tokens-per-second inference.
    ///
    /// <para>Some models require the `fast-mode-2026-02-01` beta header when `speed`
    /// is `"fast"`. See [fast mode](https://platform.claude.com/docs/en/build-with-claude/fast-mode)
    /// for which models.</para>
    /// </summary>
    public ApiEnum<string, MessageCountTokensParamsSpeed>? Speed
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<
                ApiEnum<string, MessageCountTokensParamsSpeed>
            >("speed");
        }
        init { this._rawBodyData.Set("speed", value); }
    }

    /// <summary>
    /// System prompt.
    ///
    /// <para>A system prompt is a way of providing context and instructions to Claude,
    /// such as specifying a particular goal or role. See our [guide to system prompts](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/claude-prompting-best-practices#give-claude-a-role).</para>
    /// </summary>
    public MessageCountTokensParamsSystem? System
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<MessageCountTokensParamsSystem>("system");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("system");
                return;
            }

            this._rawBodyData.Set("system", value);
        }
    }

    /// <summary>
    /// Configuration for Claude's thinking.
    ///
    /// <para>With `{"type": "adaptive"}`, Claude decides when and how much to think.
    /// With `{"type": "enabled"}` (manual extended thinking), you set a `budget_tokens`
    /// of at least 1,024. Thinking tokens count toward your `max_tokens` limit.</para>
    ///
    /// <para>Which `type` values are accepted, and what happens when you omit `thinking`,
    /// depend on the model. See [thinking](https://platform.claude.com/docs/en/build-with-claude/thinking#configuring-thinking)
    /// for each model's behavior.</para>
    /// </summary>
    public BetaThinkingConfigParam? Thinking
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaThinkingConfigParam>("thinking");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("thinking");
                return;
            }

            this._rawBodyData.Set("thinking", value);
        }
    }

    /// <summary>
    /// How the model should use the provided tools. The model can use a specific
    /// tool, any available tool, decide by itself, or not use tools at all.
    /// </summary>
    public BetaToolChoice? ToolChoice
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaToolChoice>("tool_choice");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("tool_choice");
                return;
            }

            this._rawBodyData.Set("tool_choice", value);
        }
    }

    /// <summary>
    /// Definitions of tools that the model may use.
    ///
    /// <para>If you include `tools` in your API request, the model may return `tool_use`
    /// content blocks that represent the model's use of those tools. You can then
    /// run those tools using the tool input generated by the model and then optionally
    /// return results back to the model using `tool_result` content blocks.</para>
    ///
    /// <para>There are two types of tools: **client tools** and **server tools**.
    /// The behavior described below applies to client tools. For [server tools](https://platform.claude.com/docs/en/agents-and-tools/tool-use/server-tools),
    /// see their individual documentation as each has its own behavior (e.g., the
    /// [web search tool](https://platform.claude.com/docs/en/agents-and-tools/tool-use/web-search-tool)).</para>
    ///
    /// <para>Each tool definition includes:</para>
    ///
    /// <para>* `name`: Name of the tool. * `description`: Optional, but strongly-recommended
    /// description of the tool. * `input_schema`: [JSON schema](https://json-schema.org/draft/2020-12)
    /// for the tool `input` shape that the model will produce in `tool_use` output
    /// content blocks.</para>
    ///
    /// <para>For example, if you defined `tools` as:</para>
    ///
    /// <para>```json [   {     "name": "get_stock_price",     "description": "Get
    /// the current stock price for a given ticker symbol.",     "input_schema": {
    ///       "type": "object",       "properties": {         "ticker": {
    ///    "type": "string",           "description": "The stock ticker symbol, e.g.
    /// AAPL for Apple Inc."         }       },       "required": ["ticker"]
    /// }   } ] ```</para>
    ///
    /// <para>And then asked the model "What's the S&amp;P 500 at today?", the model
    /// might produce `tool_use` content blocks in the response like this:</para>
    ///
    /// <para>```json [   {     "type": "tool_use",     "id": "toolu_01D7FLrfh4GYq7yT1ULFeyMV",
    ///     "name": "get_stock_price",     "input": { "ticker": "^GSPC" }   } ] ```</para>
    ///
    /// <para>You might then run your `get_stock_price` tool with `{"ticker": "^GSPC"}`
    /// as an input, and return the following back to the model in a subsequent `user` message:</para>
    ///
    /// <para>```json [   {     "type": "tool_result",     "tool_use_id": "toolu_01D7FLrfh4GYq7yT1ULFeyMV",
    ///     "content": "259.75 USD"   } ] ```</para>
    ///
    /// <para>Tools can be used for workflows that include running client-side tools
    /// and functions, or more generally whenever you want the model to produce a
    /// particular JSON structure of output.</para>
    ///
    /// <para>See our [guide](https://platform.claude.com/docs/en/agents-and-tools/tool-use/overview)
    /// for more details.</para>
    /// </summary>
    public IReadOnlyList<Tool>? Tools
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<Tool>>("tools");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("tools");
                return;
            }

            this._rawBodyData.Set<ImmutableArray<Tool>?>(
                "tools",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Optional header to specify the beta version(s) you want to use.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, AnthropicBeta>>? Betas
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, AnthropicBeta>>
            >("anthropic-beta");
        }
        init
        {
            if (value == null)
            {
                this._rawHeaderData.Remove("anthropic-beta");
                return;
            }

            this._rawHeaderData.Set<ImmutableArray<ApiEnum<string, AnthropicBeta>>?>(
                "anthropic-beta",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The user profile ID to attribute this request to. Use when acting on behalf
    /// of a party other than your organization.
    /// </summary>
    public string? UserProfileID
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("anthropic-user-profile-id");
        }
        init
        {
            if (value == null)
            {
                this._rawHeaderData.Remove("anthropic-user-profile-id");
                return;
            }

            this._rawHeaderData.Set("anthropic-user-profile-id", value);
        }
    }

    /// <summary>
    /// Optional header to select the Workspace for this request. The value is a Workspace
    /// ID (for example, `wrkspc_011CZkZaBF1tNoB5wlCeusgy`).
    ///
    /// <para>Only needed for credentials that can act on more than one Workspace.
    /// A credential that belongs to a specific Workspace may omit it; if sent, it
    /// must match that Workspace.</para>
    /// </summary>
    public string? WorkspaceID
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("anthropic-workspace-id");
        }
        init
        {
            if (value == null)
            {
                this._rawHeaderData.Remove("anthropic-workspace-id");
                return;
            }

            this._rawHeaderData.Set("anthropic-workspace-id", value);
        }
    }

    public MessageCountTokensParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MessageCountTokensParams(MessageCountTokensParams messageCountTokensParams)
        : base(messageCountTokensParams)
    {
        this._rawBodyData = new(messageCountTokensParams._rawBodyData);
    }
#pragma warning restore CS8618

    public MessageCountTokensParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MessageCountTokensParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static MessageCountTokensParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData)
        );
    }

    public override string ToString() =>
        FriendlyJsonPrinter.Redact(
            JsonSerializer.Serialize(
                FriendlyJsonPrinter.PrintValue(
                    new Dictionary<string, JsonElement>()
                    {
                        ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                            JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                        ),
                        ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                            JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                        ),
                        ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                    }
                ),
                ModelBase.ToStringSerializerOptions
            ),
            "mcp_servers.url",
            "mcp_servers.authorization_token"
        );

    public virtual bool Equals(MessageCountTokensParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + "/v1/messages/count_tokens"
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/messages/count_tokens";

    internal override IReadOnlyDictionary<string, JsonElement>? SpanBody => this.RawBodyData;

    internal override HttpContent? BodyContent()
    {
        return ParamsBase.JsonBodyContent(this.RawBodyData);
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// The inference speed mode for this request. `"fast"` enables high output-tokens-per-second inference.
///
/// <para>Some models require the `fast-mode-2026-02-01` beta header when `speed`
/// is `"fast"`. See [fast mode](https://platform.claude.com/docs/en/build-with-claude/fast-mode)
/// for which models.</para>
/// </summary>
[JsonConverter(typeof(MessageCountTokensParamsSpeedConverter))]
public enum MessageCountTokensParamsSpeed
{
    Standard = 0,
    Fast = 1,
}

sealed class MessageCountTokensParamsSpeedConverter : JsonConverter<MessageCountTokensParamsSpeed>
{
    public override MessageCountTokensParamsSpeed Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "standard" => MessageCountTokensParamsSpeed.Standard,
            "fast" => MessageCountTokensParamsSpeed.Fast,
            _ => (MessageCountTokensParamsSpeed)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MessageCountTokensParamsSpeed value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MessageCountTokensParamsSpeed.Standard => "standard",
                MessageCountTokensParamsSpeed.Fast => "fast",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// System prompt.
///
/// <para>A system prompt is a way of providing context and instructions to Claude,
/// such as specifying a particular goal or role. See our [guide to system prompts](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/claude-prompting-best-practices#give-claude-a-role).</para>
/// </summary>
[JsonConverter(typeof(MessageCountTokensParamsSystemConverter))]
public record class MessageCountTokensParamsSystem : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public MessageCountTokensParamsSystem(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensParamsSystem(
        IReadOnlyList<BetaTextBlockParam> value,
        JsonElement? element = null
    )
    {
        this.Value = ImmutableArray.ToImmutableArray(value);
        this._element = element;
    }

    public MessageCountTokensParamsSystem(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="List{T}"/> where <c>T</c> is a <c>BetaTextBlockParam</c>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTextBlockParams(out var value)) {
    ///     // `value` is of type `IReadOnlyList&lt;BetaTextBlockParam&gt;`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTextBlockParams(
        [NotNullWhen(true)] out IReadOnlyList<BetaTextBlockParam>? value
    )
    {
        value = this.Value as IReadOnlyList<BetaTextBlockParam>;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (string value) =&gt; {...},
    ///     (IReadOnlyList&lt;BetaTextBlockParam&gt; value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<string> @string,
        System::Action<IReadOnlyList<BetaTextBlockParam>> betaTextBlockParams
    )
    {
        switch (this.Value)
        {
            case string value:
                @string(value);
                break;
            case IReadOnlyList<BetaTextBlockParam> value:
                betaTextBlockParams(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of MessageCountTokensParamsSystem"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (string value) =&gt; {...},
    ///     (IReadOnlyList&lt;BetaTextBlockParam&gt; value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<string, T> @string,
        System::Func<IReadOnlyList<BetaTextBlockParam>, T> betaTextBlockParams
    )
    {
        return this.Value switch
        {
            string value => @string(value),
            IReadOnlyList<BetaTextBlockParam> value => betaTextBlockParams(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of MessageCountTokensParamsSystem"
            ),
        };
    }

    public static implicit operator MessageCountTokensParamsSystem(string value) => new(value);

    public static implicit operator MessageCountTokensParamsSystem(
        List<BetaTextBlockParam> value
    ) => new((IReadOnlyList<BetaTextBlockParam>)value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new AnthropicInvalidDataException(
                "Data did not match any variant of MessageCountTokensParamsSystem"
            );
        }
        this.Switch(
            (_) => { },
            (betaTextBlockParams) =>
            {
                foreach (var item in betaTextBlockParams)
                {
                    item.Validate();
                }
            }
        );
    }

    public virtual bool Equals(MessageCountTokensParamsSystem? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            string _ => 0,
            IReadOnlyList<BetaTextBlockParam> _ => 1,
            _ => -1,
        };
    }
}

sealed class MessageCountTokensParamsSystemConverter : JsonConverter<MessageCountTokensParamsSystem>
{
    public override MessageCountTokensParamsSystem? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<List<BetaTextBlockParam>>(
                element,
                options
            );
            if (deserialized != null)
            {
                foreach (var item in deserialized)
                {
                    item.Validate();
                }
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        MessageCountTokensParamsSystem value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(ToolConverter))]
public record class Tool : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public BetaCacheControlEphemeral? CacheControl
    {
        get
        {
            return this.Value switch
            {
                BetaTool x => x.CacheControl,
                BetaToolBash20241022 x => x.CacheControl,
                BetaToolBash20250124 x => x.CacheControl,
                BetaCodeExecutionTool20250522 x => x.CacheControl,
                BetaCodeExecutionTool20250825 x => x.CacheControl,
                BetaCodeExecutionTool20260120 x => x.CacheControl,
                BetaCodeExecutionTool20260521 x => x.CacheControl,
                BetaBrowserToolset20260801 x => x.CacheControl,
                BetaToolComputerUse20241022 x => x.CacheControl,
                BetaMemoryTool20250818 x => x.CacheControl,
                BetaToolComputerUse20250124 x => x.CacheControl,
                BetaToolTextEditor20241022 x => x.CacheControl,
                BetaToolComputerUse20251124 x => x.CacheControl,
                BetaComputerToolset20260801 x => x.CacheControl,
                BetaToolTextEditor20250124 x => x.CacheControl,
                BetaToolTextEditor20250429 x => x.CacheControl,
                BetaToolTextEditor20250728 x => x.CacheControl,
                BetaWebSearchTool20250305 x => x.CacheControl,
                BetaWebFetchTool20250910 x => x.CacheControl,
                BetaWebSearchTool20260209 x => x.CacheControl,
                BetaWebFetchTool20260209 x => x.CacheControl,
                BetaWebFetchTool20260309 x => x.CacheControl,
                BetaWebSearchTool20260318 x => x.CacheControl,
                BetaWebFetchTool20260318 x => x.CacheControl,
                BetaAdvisorTool20260301 x => x.CacheControl,
                BetaToolSearchToolBm25_20251119 x => x.CacheControl,
                BetaToolSearchToolRegex20251119 x => x.CacheControl,
                BetaMcpToolset x => x.CacheControl,
                BetaWaitTool20261101 x => x.CacheControl,
                _ => WrappedJsonSerializer.GetNullableClassProperty<BetaCacheControlEphemeral>(
                    this.Json,
                    "cache_control"
                ),
            };
        }
    }

    public bool? DeferLoading
    {
        get
        {
            return this.Value switch
            {
                BetaTool x => x.DeferLoading,
                BetaToolBash20241022 x => x.DeferLoading,
                BetaToolBash20250124 x => x.DeferLoading,
                BetaCodeExecutionTool20250522 x => x.DeferLoading,
                BetaCodeExecutionTool20250825 x => x.DeferLoading,
                BetaCodeExecutionTool20260120 x => x.DeferLoading,
                BetaCodeExecutionTool20260521 x => x.DeferLoading,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 x => x.DeferLoading,
                BetaMemoryTool20250818 x => x.DeferLoading,
                BetaToolComputerUse20250124 x => x.DeferLoading,
                BetaToolTextEditor20241022 x => x.DeferLoading,
                BetaToolComputerUse20251124 x => x.DeferLoading,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 x => x.DeferLoading,
                BetaToolTextEditor20250429 x => x.DeferLoading,
                BetaToolTextEditor20250728 x => x.DeferLoading,
                BetaWebSearchTool20250305 x => x.DeferLoading,
                BetaWebFetchTool20250910 x => x.DeferLoading,
                BetaWebSearchTool20260209 x => x.DeferLoading,
                BetaWebFetchTool20260209 x => x.DeferLoading,
                BetaWebFetchTool20260309 x => x.DeferLoading,
                BetaWebSearchTool20260318 x => x.DeferLoading,
                BetaWebFetchTool20260318 x => x.DeferLoading,
                BetaAdvisorTool20260301 x => x.DeferLoading,
                BetaToolSearchToolBm25_20251119 x => x.DeferLoading,
                BetaToolSearchToolRegex20251119 x => x.DeferLoading,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(
                    this.Json,
                    "defer_loading"
                ),
            };
        }
    }

    public bool? Strict
    {
        get
        {
            return this.Value switch
            {
                BetaTool x => x.Strict,
                BetaToolBash20241022 x => x.Strict,
                BetaToolBash20250124 x => x.Strict,
                BetaCodeExecutionTool20250522 x => x.Strict,
                BetaCodeExecutionTool20250825 x => x.Strict,
                BetaCodeExecutionTool20260120 x => x.Strict,
                BetaCodeExecutionTool20260521 x => x.Strict,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 x => x.Strict,
                BetaMemoryTool20250818 x => x.Strict,
                BetaToolComputerUse20250124 x => x.Strict,
                BetaToolTextEditor20241022 x => x.Strict,
                BetaToolComputerUse20251124 x => x.Strict,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 x => x.Strict,
                BetaToolTextEditor20250429 x => x.Strict,
                BetaToolTextEditor20250728 x => x.Strict,
                BetaWebSearchTool20250305 x => x.Strict,
                BetaWebFetchTool20250910 x => x.Strict,
                BetaWebSearchTool20260209 x => x.Strict,
                BetaWebFetchTool20260209 x => x.Strict,
                BetaWebFetchTool20260309 x => x.Strict,
                BetaWebSearchTool20260318 x => x.Strict,
                BetaWebFetchTool20260318 x => x.Strict,
                BetaAdvisorTool20260301 x => x.Strict,
                BetaToolSearchToolBm25_20251119 x => x.Strict,
                BetaToolSearchToolRegex20251119 x => x.Strict,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(this.Json, "strict"),
            };
        }
    }

    public long? DisplayHeightPx
    {
        get
        {
            return this.Value switch
            {
                BetaTool _ => null,
                BetaToolBash20241022 _ => null,
                BetaToolBash20250124 _ => null,
                BetaCodeExecutionTool20250522 _ => null,
                BetaCodeExecutionTool20250825 _ => null,
                BetaCodeExecutionTool20260120 _ => null,
                BetaCodeExecutionTool20260521 _ => null,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 x => x.DisplayHeightPx,
                BetaMemoryTool20250818 _ => null,
                BetaToolComputerUse20250124 x => x.DisplayHeightPx,
                BetaToolTextEditor20241022 _ => null,
                BetaToolComputerUse20251124 x => x.DisplayHeightPx,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 _ => null,
                BetaToolTextEditor20250429 _ => null,
                BetaToolTextEditor20250728 _ => null,
                BetaWebSearchTool20250305 _ => null,
                BetaWebFetchTool20250910 _ => null,
                BetaWebSearchTool20260209 _ => null,
                BetaWebFetchTool20260209 _ => null,
                BetaWebFetchTool20260309 _ => null,
                BetaWebSearchTool20260318 _ => null,
                BetaWebFetchTool20260318 _ => null,
                BetaAdvisorTool20260301 _ => null,
                BetaToolSearchToolBm25_20251119 _ => null,
                BetaToolSearchToolRegex20251119 _ => null,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(
                    this.Json,
                    "display_height_px"
                ),
            };
        }
    }

    public long? DisplayWidthPx
    {
        get
        {
            return this.Value switch
            {
                BetaTool _ => null,
                BetaToolBash20241022 _ => null,
                BetaToolBash20250124 _ => null,
                BetaCodeExecutionTool20250522 _ => null,
                BetaCodeExecutionTool20250825 _ => null,
                BetaCodeExecutionTool20260120 _ => null,
                BetaCodeExecutionTool20260521 _ => null,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 x => x.DisplayWidthPx,
                BetaMemoryTool20250818 _ => null,
                BetaToolComputerUse20250124 x => x.DisplayWidthPx,
                BetaToolTextEditor20241022 _ => null,
                BetaToolComputerUse20251124 x => x.DisplayWidthPx,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 _ => null,
                BetaToolTextEditor20250429 _ => null,
                BetaToolTextEditor20250728 _ => null,
                BetaWebSearchTool20250305 _ => null,
                BetaWebFetchTool20250910 _ => null,
                BetaWebSearchTool20260209 _ => null,
                BetaWebFetchTool20260209 _ => null,
                BetaWebFetchTool20260309 _ => null,
                BetaWebSearchTool20260318 _ => null,
                BetaWebFetchTool20260318 _ => null,
                BetaAdvisorTool20260301 _ => null,
                BetaToolSearchToolBm25_20251119 _ => null,
                BetaToolSearchToolRegex20251119 _ => null,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(
                    this.Json,
                    "display_width_px"
                ),
            };
        }
    }

    public long? DisplayNumber
    {
        get
        {
            return this.Value switch
            {
                BetaTool _ => null,
                BetaToolBash20241022 _ => null,
                BetaToolBash20250124 _ => null,
                BetaCodeExecutionTool20250522 _ => null,
                BetaCodeExecutionTool20250825 _ => null,
                BetaCodeExecutionTool20260120 _ => null,
                BetaCodeExecutionTool20260521 _ => null,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 x => x.DisplayNumber,
                BetaMemoryTool20250818 _ => null,
                BetaToolComputerUse20250124 x => x.DisplayNumber,
                BetaToolTextEditor20241022 _ => null,
                BetaToolComputerUse20251124 x => x.DisplayNumber,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 _ => null,
                BetaToolTextEditor20250429 _ => null,
                BetaToolTextEditor20250728 _ => null,
                BetaWebSearchTool20250305 _ => null,
                BetaWebFetchTool20250910 _ => null,
                BetaWebSearchTool20260209 _ => null,
                BetaWebFetchTool20260209 _ => null,
                BetaWebFetchTool20260309 _ => null,
                BetaWebSearchTool20260318 _ => null,
                BetaWebFetchTool20260318 _ => null,
                BetaAdvisorTool20260301 _ => null,
                BetaToolSearchToolBm25_20251119 _ => null,
                BetaToolSearchToolRegex20251119 _ => null,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(
                    this.Json,
                    "display_number"
                ),
            };
        }
    }

    public IReadOnlyList<string>? AllowedDomains
    {
        get
        {
            return this.Value switch
            {
                BetaTool _ => null,
                BetaToolBash20241022 _ => null,
                BetaToolBash20250124 _ => null,
                BetaCodeExecutionTool20250522 _ => null,
                BetaCodeExecutionTool20250825 _ => null,
                BetaCodeExecutionTool20260120 _ => null,
                BetaCodeExecutionTool20260521 _ => null,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 _ => null,
                BetaMemoryTool20250818 _ => null,
                BetaToolComputerUse20250124 _ => null,
                BetaToolTextEditor20241022 _ => null,
                BetaToolComputerUse20251124 _ => null,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 _ => null,
                BetaToolTextEditor20250429 _ => null,
                BetaToolTextEditor20250728 _ => null,
                BetaWebSearchTool20250305 x => x.AllowedDomains,
                BetaWebFetchTool20250910 x => x.AllowedDomains,
                BetaWebSearchTool20260209 x => x.AllowedDomains,
                BetaWebFetchTool20260209 x => x.AllowedDomains,
                BetaWebFetchTool20260309 x => x.AllowedDomains,
                BetaWebSearchTool20260318 x => x.AllowedDomains,
                BetaWebFetchTool20260318 x => x.AllowedDomains,
                BetaAdvisorTool20260301 _ => null,
                BetaToolSearchToolBm25_20251119 _ => null,
                BetaToolSearchToolRegex20251119 _ => null,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<IReadOnlyList<string>>(
                    this.Json,
                    "allowed_domains"
                ),
            };
        }
    }

    public IReadOnlyList<string>? BlockedDomains
    {
        get
        {
            return this.Value switch
            {
                BetaTool _ => null,
                BetaToolBash20241022 _ => null,
                BetaToolBash20250124 _ => null,
                BetaCodeExecutionTool20250522 _ => null,
                BetaCodeExecutionTool20250825 _ => null,
                BetaCodeExecutionTool20260120 _ => null,
                BetaCodeExecutionTool20260521 _ => null,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 _ => null,
                BetaMemoryTool20250818 _ => null,
                BetaToolComputerUse20250124 _ => null,
                BetaToolTextEditor20241022 _ => null,
                BetaToolComputerUse20251124 _ => null,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 _ => null,
                BetaToolTextEditor20250429 _ => null,
                BetaToolTextEditor20250728 _ => null,
                BetaWebSearchTool20250305 x => x.BlockedDomains,
                BetaWebFetchTool20250910 x => x.BlockedDomains,
                BetaWebSearchTool20260209 x => x.BlockedDomains,
                BetaWebFetchTool20260209 x => x.BlockedDomains,
                BetaWebFetchTool20260309 x => x.BlockedDomains,
                BetaWebSearchTool20260318 x => x.BlockedDomains,
                BetaWebFetchTool20260318 x => x.BlockedDomains,
                BetaAdvisorTool20260301 _ => null,
                BetaToolSearchToolBm25_20251119 _ => null,
                BetaToolSearchToolRegex20251119 _ => null,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<IReadOnlyList<string>>(
                    this.Json,
                    "blocked_domains"
                ),
            };
        }
    }

    public long? MaxUses
    {
        get
        {
            return this.Value switch
            {
                BetaTool _ => null,
                BetaToolBash20241022 _ => null,
                BetaToolBash20250124 _ => null,
                BetaCodeExecutionTool20250522 _ => null,
                BetaCodeExecutionTool20250825 _ => null,
                BetaCodeExecutionTool20260120 _ => null,
                BetaCodeExecutionTool20260521 _ => null,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 _ => null,
                BetaMemoryTool20250818 _ => null,
                BetaToolComputerUse20250124 _ => null,
                BetaToolTextEditor20241022 _ => null,
                BetaToolComputerUse20251124 _ => null,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 _ => null,
                BetaToolTextEditor20250429 _ => null,
                BetaToolTextEditor20250728 _ => null,
                BetaWebSearchTool20250305 x => x.MaxUses,
                BetaWebFetchTool20250910 x => x.MaxUses,
                BetaWebSearchTool20260209 x => x.MaxUses,
                BetaWebFetchTool20260209 x => x.MaxUses,
                BetaWebFetchTool20260309 x => x.MaxUses,
                BetaWebSearchTool20260318 x => x.MaxUses,
                BetaWebFetchTool20260318 x => x.MaxUses,
                BetaAdvisorTool20260301 x => x.MaxUses,
                BetaToolSearchToolBm25_20251119 _ => null,
                BetaToolSearchToolRegex20251119 _ => null,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(this.Json, "max_uses"),
            };
        }
    }

    public BetaUserLocation? UserLocation
    {
        get
        {
            return this.Value switch
            {
                BetaTool _ => null,
                BetaToolBash20241022 _ => null,
                BetaToolBash20250124 _ => null,
                BetaCodeExecutionTool20250522 _ => null,
                BetaCodeExecutionTool20250825 _ => null,
                BetaCodeExecutionTool20260120 _ => null,
                BetaCodeExecutionTool20260521 _ => null,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 _ => null,
                BetaMemoryTool20250818 _ => null,
                BetaToolComputerUse20250124 _ => null,
                BetaToolTextEditor20241022 _ => null,
                BetaToolComputerUse20251124 _ => null,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 _ => null,
                BetaToolTextEditor20250429 _ => null,
                BetaToolTextEditor20250728 _ => null,
                BetaWebSearchTool20250305 x => x.UserLocation,
                BetaWebFetchTool20250910 _ => null,
                BetaWebSearchTool20260209 x => x.UserLocation,
                BetaWebFetchTool20260209 _ => null,
                BetaWebFetchTool20260309 _ => null,
                BetaWebSearchTool20260318 x => x.UserLocation,
                BetaWebFetchTool20260318 _ => null,
                BetaAdvisorTool20260301 _ => null,
                BetaToolSearchToolBm25_20251119 _ => null,
                BetaToolSearchToolRegex20251119 _ => null,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<BetaUserLocation>(
                    this.Json,
                    "user_location"
                ),
            };
        }
    }

    public BetaCitationsConfigParam? Citations
    {
        get
        {
            return this.Value switch
            {
                BetaTool _ => null,
                BetaToolBash20241022 _ => null,
                BetaToolBash20250124 _ => null,
                BetaCodeExecutionTool20250522 _ => null,
                BetaCodeExecutionTool20250825 _ => null,
                BetaCodeExecutionTool20260120 _ => null,
                BetaCodeExecutionTool20260521 _ => null,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 _ => null,
                BetaMemoryTool20250818 _ => null,
                BetaToolComputerUse20250124 _ => null,
                BetaToolTextEditor20241022 _ => null,
                BetaToolComputerUse20251124 _ => null,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 _ => null,
                BetaToolTextEditor20250429 _ => null,
                BetaToolTextEditor20250728 _ => null,
                BetaWebSearchTool20250305 _ => null,
                BetaWebFetchTool20250910 x => x.Citations,
                BetaWebSearchTool20260209 _ => null,
                BetaWebFetchTool20260209 x => x.Citations,
                BetaWebFetchTool20260309 x => x.Citations,
                BetaWebSearchTool20260318 _ => null,
                BetaWebFetchTool20260318 x => x.Citations,
                BetaAdvisorTool20260301 _ => null,
                BetaToolSearchToolBm25_20251119 _ => null,
                BetaToolSearchToolRegex20251119 _ => null,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<BetaCitationsConfigParam>(
                    this.Json,
                    "citations"
                ),
            };
        }
    }

    public long? MaxContentTokens
    {
        get
        {
            return this.Value switch
            {
                BetaTool _ => null,
                BetaToolBash20241022 _ => null,
                BetaToolBash20250124 _ => null,
                BetaCodeExecutionTool20250522 _ => null,
                BetaCodeExecutionTool20250825 _ => null,
                BetaCodeExecutionTool20260120 _ => null,
                BetaCodeExecutionTool20260521 _ => null,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 _ => null,
                BetaMemoryTool20250818 _ => null,
                BetaToolComputerUse20250124 _ => null,
                BetaToolTextEditor20241022 _ => null,
                BetaToolComputerUse20251124 _ => null,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 _ => null,
                BetaToolTextEditor20250429 _ => null,
                BetaToolTextEditor20250728 _ => null,
                BetaWebSearchTool20250305 _ => null,
                BetaWebFetchTool20250910 x => x.MaxContentTokens,
                BetaWebSearchTool20260209 _ => null,
                BetaWebFetchTool20260209 x => x.MaxContentTokens,
                BetaWebFetchTool20260309 x => x.MaxContentTokens,
                BetaWebSearchTool20260318 _ => null,
                BetaWebFetchTool20260318 x => x.MaxContentTokens,
                BetaAdvisorTool20260301 _ => null,
                BetaToolSearchToolBm25_20251119 _ => null,
                BetaToolSearchToolRegex20251119 _ => null,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(
                    this.Json,
                    "max_content_tokens"
                ),
            };
        }
    }

    public BetaWebFetchUrlSources? UrlSources
    {
        get
        {
            return this.Value switch
            {
                BetaTool _ => null,
                BetaToolBash20241022 _ => null,
                BetaToolBash20250124 _ => null,
                BetaCodeExecutionTool20250522 _ => null,
                BetaCodeExecutionTool20250825 _ => null,
                BetaCodeExecutionTool20260120 _ => null,
                BetaCodeExecutionTool20260521 _ => null,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 _ => null,
                BetaMemoryTool20250818 _ => null,
                BetaToolComputerUse20250124 _ => null,
                BetaToolTextEditor20241022 _ => null,
                BetaToolComputerUse20251124 _ => null,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 _ => null,
                BetaToolTextEditor20250429 _ => null,
                BetaToolTextEditor20250728 _ => null,
                BetaWebSearchTool20250305 _ => null,
                BetaWebFetchTool20250910 x => x.UrlSources,
                BetaWebSearchTool20260209 _ => null,
                BetaWebFetchTool20260209 x => x.UrlSources,
                BetaWebFetchTool20260309 x => x.UrlSources,
                BetaWebSearchTool20260318 _ => null,
                BetaWebFetchTool20260318 x => x.UrlSources,
                BetaAdvisorTool20260301 _ => null,
                BetaToolSearchToolBm25_20251119 _ => null,
                BetaToolSearchToolRegex20251119 _ => null,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<BetaWebFetchUrlSources>(
                    this.Json,
                    "url_sources"
                ),
            };
        }
    }

    public bool? UseCache
    {
        get
        {
            return this.Value switch
            {
                BetaTool _ => null,
                BetaToolBash20241022 _ => null,
                BetaToolBash20250124 _ => null,
                BetaCodeExecutionTool20250522 _ => null,
                BetaCodeExecutionTool20250825 _ => null,
                BetaCodeExecutionTool20260120 _ => null,
                BetaCodeExecutionTool20260521 _ => null,
                BetaBrowserToolset20260801 _ => null,
                BetaToolComputerUse20241022 _ => null,
                BetaMemoryTool20250818 _ => null,
                BetaToolComputerUse20250124 _ => null,
                BetaToolTextEditor20241022 _ => null,
                BetaToolComputerUse20251124 _ => null,
                BetaComputerToolset20260801 _ => null,
                BetaToolTextEditor20250124 _ => null,
                BetaToolTextEditor20250429 _ => null,
                BetaToolTextEditor20250728 _ => null,
                BetaWebSearchTool20250305 _ => null,
                BetaWebFetchTool20250910 _ => null,
                BetaWebSearchTool20260209 _ => null,
                BetaWebFetchTool20260209 _ => null,
                BetaWebFetchTool20260309 x => x.UseCache,
                BetaWebSearchTool20260318 _ => null,
                BetaWebFetchTool20260318 x => x.UseCache,
                BetaAdvisorTool20260301 _ => null,
                BetaToolSearchToolBm25_20251119 _ => null,
                BetaToolSearchToolRegex20251119 _ => null,
                BetaMcpToolset _ => null,
                BetaWaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(this.Json, "use_cache"),
            };
        }
    }

    public Tool(BetaTool value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaToolBash20241022 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaToolBash20250124 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaCodeExecutionTool20250522 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaCodeExecutionTool20250825 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaCodeExecutionTool20260120 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaCodeExecutionTool20260521 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaBrowserToolset20260801 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaToolComputerUse20241022 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaMemoryTool20250818 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaToolComputerUse20250124 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaToolTextEditor20241022 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaToolComputerUse20251124 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaComputerToolset20260801 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaToolTextEditor20250124 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaToolTextEditor20250429 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaToolTextEditor20250728 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaWebSearchTool20250305 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaWebFetchTool20250910 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaWebSearchTool20260209 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaWebFetchTool20260209 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaWebFetchTool20260309 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaWebSearchTool20260318 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaWebFetchTool20260318 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaAdvisorTool20260301 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaToolSearchToolBm25_20251119 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaToolSearchToolRegex20251119 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaMcpToolset value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(BetaWaitTool20261101 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Tool(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTool"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBeta(out var value)) {
    ///     // `value` is of type `BetaTool`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBeta([NotNullWhen(true)] out BetaTool? value)
    {
        value = this.Value as BetaTool;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolBash20241022"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolBash20241022(out var value)) {
    ///     // `value` is of type `BetaToolBash20241022`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolBash20241022([NotNullWhen(true)] out BetaToolBash20241022? value)
    {
        value = this.Value as BetaToolBash20241022;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolBash20250124"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolBash20250124(out var value)) {
    ///     // `value` is of type `BetaToolBash20250124`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolBash20250124([NotNullWhen(true)] out BetaToolBash20250124? value)
    {
        value = this.Value as BetaToolBash20250124;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCodeExecutionTool20250522"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCodeExecutionTool20250522(out var value)) {
    ///     // `value` is of type `BetaCodeExecutionTool20250522`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCodeExecutionTool20250522(
        [NotNullWhen(true)] out BetaCodeExecutionTool20250522? value
    )
    {
        value = this.Value as BetaCodeExecutionTool20250522;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCodeExecutionTool20250825"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCodeExecutionTool20250825(out var value)) {
    ///     // `value` is of type `BetaCodeExecutionTool20250825`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCodeExecutionTool20250825(
        [NotNullWhen(true)] out BetaCodeExecutionTool20250825? value
    )
    {
        value = this.Value as BetaCodeExecutionTool20250825;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCodeExecutionTool20260120"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCodeExecutionTool20260120(out var value)) {
    ///     // `value` is of type `BetaCodeExecutionTool20260120`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCodeExecutionTool20260120(
        [NotNullWhen(true)] out BetaCodeExecutionTool20260120? value
    )
    {
        value = this.Value as BetaCodeExecutionTool20260120;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCodeExecutionTool20260521"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCodeExecutionTool20260521(out var value)) {
    ///     // `value` is of type `BetaCodeExecutionTool20260521`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCodeExecutionTool20260521(
        [NotNullWhen(true)] out BetaCodeExecutionTool20260521? value
    )
    {
        value = this.Value as BetaCodeExecutionTool20260521;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaBrowserToolset20260801"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaBrowserToolset20260801(out var value)) {
    ///     // `value` is of type `BetaBrowserToolset20260801`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaBrowserToolset20260801(
        [NotNullWhen(true)] out BetaBrowserToolset20260801? value
    )
    {
        value = this.Value as BetaBrowserToolset20260801;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolComputerUse20241022"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolComputerUse20241022(out var value)) {
    ///     // `value` is of type `BetaToolComputerUse20241022`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolComputerUse20241022(
        [NotNullWhen(true)] out BetaToolComputerUse20241022? value
    )
    {
        value = this.Value as BetaToolComputerUse20241022;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMemoryTool20250818"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaMemoryTool20250818(out var value)) {
    ///     // `value` is of type `BetaMemoryTool20250818`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaMemoryTool20250818([NotNullWhen(true)] out BetaMemoryTool20250818? value)
    {
        value = this.Value as BetaMemoryTool20250818;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolComputerUse20250124"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolComputerUse20250124(out var value)) {
    ///     // `value` is of type `BetaToolComputerUse20250124`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolComputerUse20250124(
        [NotNullWhen(true)] out BetaToolComputerUse20250124? value
    )
    {
        value = this.Value as BetaToolComputerUse20250124;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolTextEditor20241022"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolTextEditor20241022(out var value)) {
    ///     // `value` is of type `BetaToolTextEditor20241022`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolTextEditor20241022(
        [NotNullWhen(true)] out BetaToolTextEditor20241022? value
    )
    {
        value = this.Value as BetaToolTextEditor20241022;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolComputerUse20251124"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolComputerUse20251124(out var value)) {
    ///     // `value` is of type `BetaToolComputerUse20251124`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolComputerUse20251124(
        [NotNullWhen(true)] out BetaToolComputerUse20251124? value
    )
    {
        value = this.Value as BetaToolComputerUse20251124;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaComputerToolset20260801"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaComputerToolset20260801(out var value)) {
    ///     // `value` is of type `BetaComputerToolset20260801`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaComputerToolset20260801(
        [NotNullWhen(true)] out BetaComputerToolset20260801? value
    )
    {
        value = this.Value as BetaComputerToolset20260801;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolTextEditor20250124"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolTextEditor20250124(out var value)) {
    ///     // `value` is of type `BetaToolTextEditor20250124`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolTextEditor20250124(
        [NotNullWhen(true)] out BetaToolTextEditor20250124? value
    )
    {
        value = this.Value as BetaToolTextEditor20250124;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolTextEditor20250429"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolTextEditor20250429(out var value)) {
    ///     // `value` is of type `BetaToolTextEditor20250429`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolTextEditor20250429(
        [NotNullWhen(true)] out BetaToolTextEditor20250429? value
    )
    {
        value = this.Value as BetaToolTextEditor20250429;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolTextEditor20250728"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolTextEditor20250728(out var value)) {
    ///     // `value` is of type `BetaToolTextEditor20250728`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolTextEditor20250728(
        [NotNullWhen(true)] out BetaToolTextEditor20250728? value
    )
    {
        value = this.Value as BetaToolTextEditor20250728;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWebSearchTool20250305"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaWebSearchTool20250305(out var value)) {
    ///     // `value` is of type `BetaWebSearchTool20250305`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaWebSearchTool20250305(
        [NotNullWhen(true)] out BetaWebSearchTool20250305? value
    )
    {
        value = this.Value as BetaWebSearchTool20250305;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWebFetchTool20250910"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaWebFetchTool20250910(out var value)) {
    ///     // `value` is of type `BetaWebFetchTool20250910`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaWebFetchTool20250910(
        [NotNullWhen(true)] out BetaWebFetchTool20250910? value
    )
    {
        value = this.Value as BetaWebFetchTool20250910;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWebSearchTool20260209"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaWebSearchTool20260209(out var value)) {
    ///     // `value` is of type `BetaWebSearchTool20260209`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaWebSearchTool20260209(
        [NotNullWhen(true)] out BetaWebSearchTool20260209? value
    )
    {
        value = this.Value as BetaWebSearchTool20260209;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWebFetchTool20260209"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaWebFetchTool20260209(out var value)) {
    ///     // `value` is of type `BetaWebFetchTool20260209`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaWebFetchTool20260209(
        [NotNullWhen(true)] out BetaWebFetchTool20260209? value
    )
    {
        value = this.Value as BetaWebFetchTool20260209;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWebFetchTool20260309"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaWebFetchTool20260309(out var value)) {
    ///     // `value` is of type `BetaWebFetchTool20260309`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaWebFetchTool20260309(
        [NotNullWhen(true)] out BetaWebFetchTool20260309? value
    )
    {
        value = this.Value as BetaWebFetchTool20260309;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWebSearchTool20260318"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaWebSearchTool20260318(out var value)) {
    ///     // `value` is of type `BetaWebSearchTool20260318`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaWebSearchTool20260318(
        [NotNullWhen(true)] out BetaWebSearchTool20260318? value
    )
    {
        value = this.Value as BetaWebSearchTool20260318;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWebFetchTool20260318"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaWebFetchTool20260318(out var value)) {
    ///     // `value` is of type `BetaWebFetchTool20260318`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaWebFetchTool20260318(
        [NotNullWhen(true)] out BetaWebFetchTool20260318? value
    )
    {
        value = this.Value as BetaWebFetchTool20260318;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaAdvisorTool20260301"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaAdvisorTool20260301(out var value)) {
    ///     // `value` is of type `BetaAdvisorTool20260301`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaAdvisorTool20260301(
        [NotNullWhen(true)] out BetaAdvisorTool20260301? value
    )
    {
        value = this.Value as BetaAdvisorTool20260301;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolSearchToolBm25_20251119"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolSearchToolBm25_20251119(out var value)) {
    ///     // `value` is of type `BetaToolSearchToolBm25_20251119`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolSearchToolBm25_20251119(
        [NotNullWhen(true)] out BetaToolSearchToolBm25_20251119? value
    )
    {
        value = this.Value as BetaToolSearchToolBm25_20251119;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolSearchToolRegex20251119"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolSearchToolRegex20251119(out var value)) {
    ///     // `value` is of type `BetaToolSearchToolRegex20251119`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolSearchToolRegex20251119(
        [NotNullWhen(true)] out BetaToolSearchToolRegex20251119? value
    )
    {
        value = this.Value as BetaToolSearchToolRegex20251119;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMcpToolset"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaMcpToolset(out var value)) {
    ///     // `value` is of type `BetaMcpToolset`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaMcpToolset([NotNullWhen(true)] out BetaMcpToolset? value)
    {
        value = this.Value as BetaMcpToolset;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWaitTool20261101"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaWaitTool20261101(out var value)) {
    ///     // `value` is of type `BetaWaitTool20261101`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaWaitTool20261101([NotNullWhen(true)] out BetaWaitTool20261101? value)
    {
        value = this.Value as BetaWaitTool20261101;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (BetaTool value) =&gt; {...},
    ///     (BetaToolBash20241022 value) =&gt; {...},
    ///     (BetaToolBash20250124 value) =&gt; {...},
    ///     (BetaCodeExecutionTool20250522 value) =&gt; {...},
    ///     (BetaCodeExecutionTool20250825 value) =&gt; {...},
    ///     (BetaCodeExecutionTool20260120 value) =&gt; {...},
    ///     (BetaCodeExecutionTool20260521 value) =&gt; {...},
    ///     (BetaBrowserToolset20260801 value) =&gt; {...},
    ///     (BetaToolComputerUse20241022 value) =&gt; {...},
    ///     (BetaMemoryTool20250818 value) =&gt; {...},
    ///     (BetaToolComputerUse20250124 value) =&gt; {...},
    ///     (BetaToolTextEditor20241022 value) =&gt; {...},
    ///     (BetaToolComputerUse20251124 value) =&gt; {...},
    ///     (BetaComputerToolset20260801 value) =&gt; {...},
    ///     (BetaToolTextEditor20250124 value) =&gt; {...},
    ///     (BetaToolTextEditor20250429 value) =&gt; {...},
    ///     (BetaToolTextEditor20250728 value) =&gt; {...},
    ///     (BetaWebSearchTool20250305 value) =&gt; {...},
    ///     (BetaWebFetchTool20250910 value) =&gt; {...},
    ///     (BetaWebSearchTool20260209 value) =&gt; {...},
    ///     (BetaWebFetchTool20260209 value) =&gt; {...},
    ///     (BetaWebFetchTool20260309 value) =&gt; {...},
    ///     (BetaWebSearchTool20260318 value) =&gt; {...},
    ///     (BetaWebFetchTool20260318 value) =&gt; {...},
    ///     (BetaAdvisorTool20260301 value) =&gt; {...},
    ///     (BetaToolSearchToolBm25_20251119 value) =&gt; {...},
    ///     (BetaToolSearchToolRegex20251119 value) =&gt; {...},
    ///     (BetaMcpToolset value) =&gt; {...},
    ///     (BetaWaitTool20261101 value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaTool> beta,
        System::Action<BetaToolBash20241022> betaToolBash20241022,
        System::Action<BetaToolBash20250124> betaToolBash20250124,
        System::Action<BetaCodeExecutionTool20250522> betaCodeExecutionTool20250522,
        System::Action<BetaCodeExecutionTool20250825> betaCodeExecutionTool20250825,
        System::Action<BetaCodeExecutionTool20260120> betaCodeExecutionTool20260120,
        System::Action<BetaCodeExecutionTool20260521> betaCodeExecutionTool20260521,
        System::Action<BetaBrowserToolset20260801> betaBrowserToolset20260801,
        System::Action<BetaToolComputerUse20241022> betaToolComputerUse20241022,
        System::Action<BetaMemoryTool20250818> betaMemoryTool20250818,
        System::Action<BetaToolComputerUse20250124> betaToolComputerUse20250124,
        System::Action<BetaToolTextEditor20241022> betaToolTextEditor20241022,
        System::Action<BetaToolComputerUse20251124> betaToolComputerUse20251124,
        System::Action<BetaComputerToolset20260801> betaComputerToolset20260801,
        System::Action<BetaToolTextEditor20250124> betaToolTextEditor20250124,
        System::Action<BetaToolTextEditor20250429> betaToolTextEditor20250429,
        System::Action<BetaToolTextEditor20250728> betaToolTextEditor20250728,
        System::Action<BetaWebSearchTool20250305> betaWebSearchTool20250305,
        System::Action<BetaWebFetchTool20250910> betaWebFetchTool20250910,
        System::Action<BetaWebSearchTool20260209> betaWebSearchTool20260209,
        System::Action<BetaWebFetchTool20260209> betaWebFetchTool20260209,
        System::Action<BetaWebFetchTool20260309> betaWebFetchTool20260309,
        System::Action<BetaWebSearchTool20260318> betaWebSearchTool20260318,
        System::Action<BetaWebFetchTool20260318> betaWebFetchTool20260318,
        System::Action<BetaAdvisorTool20260301> betaAdvisorTool20260301,
        System::Action<BetaToolSearchToolBm25_20251119> betaToolSearchToolBm25_20251119,
        System::Action<BetaToolSearchToolRegex20251119> betaToolSearchToolRegex20251119,
        System::Action<BetaMcpToolset> betaMcpToolset,
        System::Action<BetaWaitTool20261101> betaWaitTool20261101
    )
    {
        switch (this.Value)
        {
            case BetaTool value:
                beta(value);
                break;
            case BetaToolBash20241022 value:
                betaToolBash20241022(value);
                break;
            case BetaToolBash20250124 value:
                betaToolBash20250124(value);
                break;
            case BetaCodeExecutionTool20250522 value:
                betaCodeExecutionTool20250522(value);
                break;
            case BetaCodeExecutionTool20250825 value:
                betaCodeExecutionTool20250825(value);
                break;
            case BetaCodeExecutionTool20260120 value:
                betaCodeExecutionTool20260120(value);
                break;
            case BetaCodeExecutionTool20260521 value:
                betaCodeExecutionTool20260521(value);
                break;
            case BetaBrowserToolset20260801 value:
                betaBrowserToolset20260801(value);
                break;
            case BetaToolComputerUse20241022 value:
                betaToolComputerUse20241022(value);
                break;
            case BetaMemoryTool20250818 value:
                betaMemoryTool20250818(value);
                break;
            case BetaToolComputerUse20250124 value:
                betaToolComputerUse20250124(value);
                break;
            case BetaToolTextEditor20241022 value:
                betaToolTextEditor20241022(value);
                break;
            case BetaToolComputerUse20251124 value:
                betaToolComputerUse20251124(value);
                break;
            case BetaComputerToolset20260801 value:
                betaComputerToolset20260801(value);
                break;
            case BetaToolTextEditor20250124 value:
                betaToolTextEditor20250124(value);
                break;
            case BetaToolTextEditor20250429 value:
                betaToolTextEditor20250429(value);
                break;
            case BetaToolTextEditor20250728 value:
                betaToolTextEditor20250728(value);
                break;
            case BetaWebSearchTool20250305 value:
                betaWebSearchTool20250305(value);
                break;
            case BetaWebFetchTool20250910 value:
                betaWebFetchTool20250910(value);
                break;
            case BetaWebSearchTool20260209 value:
                betaWebSearchTool20260209(value);
                break;
            case BetaWebFetchTool20260209 value:
                betaWebFetchTool20260209(value);
                break;
            case BetaWebFetchTool20260309 value:
                betaWebFetchTool20260309(value);
                break;
            case BetaWebSearchTool20260318 value:
                betaWebSearchTool20260318(value);
                break;
            case BetaWebFetchTool20260318 value:
                betaWebFetchTool20260318(value);
                break;
            case BetaAdvisorTool20260301 value:
                betaAdvisorTool20260301(value);
                break;
            case BetaToolSearchToolBm25_20251119 value:
                betaToolSearchToolBm25_20251119(value);
                break;
            case BetaToolSearchToolRegex20251119 value:
                betaToolSearchToolRegex20251119(value);
                break;
            case BetaMcpToolset value:
                betaMcpToolset(value);
                break;
            case BetaWaitTool20261101 value:
                betaWaitTool20261101(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Tool");
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (BetaTool value) =&gt; {...},
    ///     (BetaToolBash20241022 value) =&gt; {...},
    ///     (BetaToolBash20250124 value) =&gt; {...},
    ///     (BetaCodeExecutionTool20250522 value) =&gt; {...},
    ///     (BetaCodeExecutionTool20250825 value) =&gt; {...},
    ///     (BetaCodeExecutionTool20260120 value) =&gt; {...},
    ///     (BetaCodeExecutionTool20260521 value) =&gt; {...},
    ///     (BetaBrowserToolset20260801 value) =&gt; {...},
    ///     (BetaToolComputerUse20241022 value) =&gt; {...},
    ///     (BetaMemoryTool20250818 value) =&gt; {...},
    ///     (BetaToolComputerUse20250124 value) =&gt; {...},
    ///     (BetaToolTextEditor20241022 value) =&gt; {...},
    ///     (BetaToolComputerUse20251124 value) =&gt; {...},
    ///     (BetaComputerToolset20260801 value) =&gt; {...},
    ///     (BetaToolTextEditor20250124 value) =&gt; {...},
    ///     (BetaToolTextEditor20250429 value) =&gt; {...},
    ///     (BetaToolTextEditor20250728 value) =&gt; {...},
    ///     (BetaWebSearchTool20250305 value) =&gt; {...},
    ///     (BetaWebFetchTool20250910 value) =&gt; {...},
    ///     (BetaWebSearchTool20260209 value) =&gt; {...},
    ///     (BetaWebFetchTool20260209 value) =&gt; {...},
    ///     (BetaWebFetchTool20260309 value) =&gt; {...},
    ///     (BetaWebSearchTool20260318 value) =&gt; {...},
    ///     (BetaWebFetchTool20260318 value) =&gt; {...},
    ///     (BetaAdvisorTool20260301 value) =&gt; {...},
    ///     (BetaToolSearchToolBm25_20251119 value) =&gt; {...},
    ///     (BetaToolSearchToolRegex20251119 value) =&gt; {...},
    ///     (BetaMcpToolset value) =&gt; {...},
    ///     (BetaWaitTool20261101 value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaTool, T> beta,
        System::Func<BetaToolBash20241022, T> betaToolBash20241022,
        System::Func<BetaToolBash20250124, T> betaToolBash20250124,
        System::Func<BetaCodeExecutionTool20250522, T> betaCodeExecutionTool20250522,
        System::Func<BetaCodeExecutionTool20250825, T> betaCodeExecutionTool20250825,
        System::Func<BetaCodeExecutionTool20260120, T> betaCodeExecutionTool20260120,
        System::Func<BetaCodeExecutionTool20260521, T> betaCodeExecutionTool20260521,
        System::Func<BetaBrowserToolset20260801, T> betaBrowserToolset20260801,
        System::Func<BetaToolComputerUse20241022, T> betaToolComputerUse20241022,
        System::Func<BetaMemoryTool20250818, T> betaMemoryTool20250818,
        System::Func<BetaToolComputerUse20250124, T> betaToolComputerUse20250124,
        System::Func<BetaToolTextEditor20241022, T> betaToolTextEditor20241022,
        System::Func<BetaToolComputerUse20251124, T> betaToolComputerUse20251124,
        System::Func<BetaComputerToolset20260801, T> betaComputerToolset20260801,
        System::Func<BetaToolTextEditor20250124, T> betaToolTextEditor20250124,
        System::Func<BetaToolTextEditor20250429, T> betaToolTextEditor20250429,
        System::Func<BetaToolTextEditor20250728, T> betaToolTextEditor20250728,
        System::Func<BetaWebSearchTool20250305, T> betaWebSearchTool20250305,
        System::Func<BetaWebFetchTool20250910, T> betaWebFetchTool20250910,
        System::Func<BetaWebSearchTool20260209, T> betaWebSearchTool20260209,
        System::Func<BetaWebFetchTool20260209, T> betaWebFetchTool20260209,
        System::Func<BetaWebFetchTool20260309, T> betaWebFetchTool20260309,
        System::Func<BetaWebSearchTool20260318, T> betaWebSearchTool20260318,
        System::Func<BetaWebFetchTool20260318, T> betaWebFetchTool20260318,
        System::Func<BetaAdvisorTool20260301, T> betaAdvisorTool20260301,
        System::Func<BetaToolSearchToolBm25_20251119, T> betaToolSearchToolBm25_20251119,
        System::Func<BetaToolSearchToolRegex20251119, T> betaToolSearchToolRegex20251119,
        System::Func<BetaMcpToolset, T> betaMcpToolset,
        System::Func<BetaWaitTool20261101, T> betaWaitTool20261101
    )
    {
        return this.Value switch
        {
            BetaTool value => beta(value),
            BetaToolBash20241022 value => betaToolBash20241022(value),
            BetaToolBash20250124 value => betaToolBash20250124(value),
            BetaCodeExecutionTool20250522 value => betaCodeExecutionTool20250522(value),
            BetaCodeExecutionTool20250825 value => betaCodeExecutionTool20250825(value),
            BetaCodeExecutionTool20260120 value => betaCodeExecutionTool20260120(value),
            BetaCodeExecutionTool20260521 value => betaCodeExecutionTool20260521(value),
            BetaBrowserToolset20260801 value => betaBrowserToolset20260801(value),
            BetaToolComputerUse20241022 value => betaToolComputerUse20241022(value),
            BetaMemoryTool20250818 value => betaMemoryTool20250818(value),
            BetaToolComputerUse20250124 value => betaToolComputerUse20250124(value),
            BetaToolTextEditor20241022 value => betaToolTextEditor20241022(value),
            BetaToolComputerUse20251124 value => betaToolComputerUse20251124(value),
            BetaComputerToolset20260801 value => betaComputerToolset20260801(value),
            BetaToolTextEditor20250124 value => betaToolTextEditor20250124(value),
            BetaToolTextEditor20250429 value => betaToolTextEditor20250429(value),
            BetaToolTextEditor20250728 value => betaToolTextEditor20250728(value),
            BetaWebSearchTool20250305 value => betaWebSearchTool20250305(value),
            BetaWebFetchTool20250910 value => betaWebFetchTool20250910(value),
            BetaWebSearchTool20260209 value => betaWebSearchTool20260209(value),
            BetaWebFetchTool20260209 value => betaWebFetchTool20260209(value),
            BetaWebFetchTool20260309 value => betaWebFetchTool20260309(value),
            BetaWebSearchTool20260318 value => betaWebSearchTool20260318(value),
            BetaWebFetchTool20260318 value => betaWebFetchTool20260318(value),
            BetaAdvisorTool20260301 value => betaAdvisorTool20260301(value),
            BetaToolSearchToolBm25_20251119 value => betaToolSearchToolBm25_20251119(value),
            BetaToolSearchToolRegex20251119 value => betaToolSearchToolRegex20251119(value),
            BetaMcpToolset value => betaMcpToolset(value),
            BetaWaitTool20261101 value => betaWaitTool20261101(value),
            _ => throw new AnthropicInvalidDataException("Data did not match any variant of Tool"),
        };
    }

    public static implicit operator Tool(BetaTool value) => new(value);

    public static implicit operator Tool(BetaToolBash20241022 value) => new(value);

    public static implicit operator Tool(BetaToolBash20250124 value) => new(value);

    public static implicit operator Tool(BetaCodeExecutionTool20250522 value) => new(value);

    public static implicit operator Tool(BetaCodeExecutionTool20250825 value) => new(value);

    public static implicit operator Tool(BetaCodeExecutionTool20260120 value) => new(value);

    public static implicit operator Tool(BetaCodeExecutionTool20260521 value) => new(value);

    public static implicit operator Tool(BetaBrowserToolset20260801 value) => new(value);

    public static implicit operator Tool(BetaToolComputerUse20241022 value) => new(value);

    public static implicit operator Tool(BetaMemoryTool20250818 value) => new(value);

    public static implicit operator Tool(BetaToolComputerUse20250124 value) => new(value);

    public static implicit operator Tool(BetaToolTextEditor20241022 value) => new(value);

    public static implicit operator Tool(BetaToolComputerUse20251124 value) => new(value);

    public static implicit operator Tool(BetaComputerToolset20260801 value) => new(value);

    public static implicit operator Tool(BetaToolTextEditor20250124 value) => new(value);

    public static implicit operator Tool(BetaToolTextEditor20250429 value) => new(value);

    public static implicit operator Tool(BetaToolTextEditor20250728 value) => new(value);

    public static implicit operator Tool(BetaWebSearchTool20250305 value) => new(value);

    public static implicit operator Tool(BetaWebFetchTool20250910 value) => new(value);

    public static implicit operator Tool(BetaWebSearchTool20260209 value) => new(value);

    public static implicit operator Tool(BetaWebFetchTool20260209 value) => new(value);

    public static implicit operator Tool(BetaWebFetchTool20260309 value) => new(value);

    public static implicit operator Tool(BetaWebSearchTool20260318 value) => new(value);

    public static implicit operator Tool(BetaWebFetchTool20260318 value) => new(value);

    public static implicit operator Tool(BetaAdvisorTool20260301 value) => new(value);

    public static implicit operator Tool(BetaToolSearchToolBm25_20251119 value) => new(value);

    public static implicit operator Tool(BetaToolSearchToolRegex20251119 value) => new(value);

    public static implicit operator Tool(BetaMcpToolset value) => new(value);

    public static implicit operator Tool(BetaWaitTool20261101 value) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new AnthropicInvalidDataException("Data did not match any variant of Tool");
        }
        this.Switch(
            (beta) => beta.Validate(),
            (betaToolBash20241022) => betaToolBash20241022.Validate(),
            (betaToolBash20250124) => betaToolBash20250124.Validate(),
            (betaCodeExecutionTool20250522) => betaCodeExecutionTool20250522.Validate(),
            (betaCodeExecutionTool20250825) => betaCodeExecutionTool20250825.Validate(),
            (betaCodeExecutionTool20260120) => betaCodeExecutionTool20260120.Validate(),
            (betaCodeExecutionTool20260521) => betaCodeExecutionTool20260521.Validate(),
            (betaBrowserToolset20260801) => betaBrowserToolset20260801.Validate(),
            (betaToolComputerUse20241022) => betaToolComputerUse20241022.Validate(),
            (betaMemoryTool20250818) => betaMemoryTool20250818.Validate(),
            (betaToolComputerUse20250124) => betaToolComputerUse20250124.Validate(),
            (betaToolTextEditor20241022) => betaToolTextEditor20241022.Validate(),
            (betaToolComputerUse20251124) => betaToolComputerUse20251124.Validate(),
            (betaComputerToolset20260801) => betaComputerToolset20260801.Validate(),
            (betaToolTextEditor20250124) => betaToolTextEditor20250124.Validate(),
            (betaToolTextEditor20250429) => betaToolTextEditor20250429.Validate(),
            (betaToolTextEditor20250728) => betaToolTextEditor20250728.Validate(),
            (betaWebSearchTool20250305) => betaWebSearchTool20250305.Validate(),
            (betaWebFetchTool20250910) => betaWebFetchTool20250910.Validate(),
            (betaWebSearchTool20260209) => betaWebSearchTool20260209.Validate(),
            (betaWebFetchTool20260209) => betaWebFetchTool20260209.Validate(),
            (betaWebFetchTool20260309) => betaWebFetchTool20260309.Validate(),
            (betaWebSearchTool20260318) => betaWebSearchTool20260318.Validate(),
            (betaWebFetchTool20260318) => betaWebFetchTool20260318.Validate(),
            (betaAdvisorTool20260301) => betaAdvisorTool20260301.Validate(),
            (betaToolSearchToolBm25_20251119) => betaToolSearchToolBm25_20251119.Validate(),
            (betaToolSearchToolRegex20251119) => betaToolSearchToolRegex20251119.Validate(),
            (betaMcpToolset) => betaMcpToolset.Validate(),
            (betaWaitTool20261101) => betaWaitTool20261101.Validate()
        );
    }

    public virtual bool Equals(Tool? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            BetaTool _ => 0,
            BetaToolBash20241022 _ => 1,
            BetaToolBash20250124 _ => 2,
            BetaCodeExecutionTool20250522 _ => 3,
            BetaCodeExecutionTool20250825 _ => 4,
            BetaCodeExecutionTool20260120 _ => 5,
            BetaCodeExecutionTool20260521 _ => 6,
            BetaBrowserToolset20260801 _ => 7,
            BetaToolComputerUse20241022 _ => 8,
            BetaMemoryTool20250818 _ => 9,
            BetaToolComputerUse20250124 _ => 10,
            BetaToolTextEditor20241022 _ => 11,
            BetaToolComputerUse20251124 _ => 12,
            BetaComputerToolset20260801 _ => 13,
            BetaToolTextEditor20250124 _ => 14,
            BetaToolTextEditor20250429 _ => 15,
            BetaToolTextEditor20250728 _ => 16,
            BetaWebSearchTool20250305 _ => 17,
            BetaWebFetchTool20250910 _ => 18,
            BetaWebSearchTool20260209 _ => 19,
            BetaWebFetchTool20260209 _ => 20,
            BetaWebFetchTool20260309 _ => 21,
            BetaWebSearchTool20260318 _ => 22,
            BetaWebFetchTool20260318 _ => 23,
            BetaAdvisorTool20260301 _ => 24,
            BetaToolSearchToolBm25_20251119 _ => 25,
            BetaToolSearchToolRegex20251119 _ => 26,
            BetaMcpToolset _ => 27,
            BetaWaitTool20261101 _ => 28,
            _ => -1,
        };
    }
}

sealed class ToolConverter : JsonConverter<Tool>
{
    public override Tool? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaTool>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaToolBash20241022>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaToolBash20250124>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaCodeExecutionTool20250522>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaCodeExecutionTool20250825>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaCodeExecutionTool20260120>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaCodeExecutionTool20260521>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaBrowserToolset20260801>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaToolComputerUse20241022>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaMemoryTool20250818>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaToolComputerUse20250124>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaToolTextEditor20241022>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaToolComputerUse20251124>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaComputerToolset20260801>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaToolTextEditor20250124>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaToolTextEditor20250429>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaToolTextEditor20250728>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaWebSearchTool20250305>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaWebFetchTool20250910>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaWebSearchTool20260209>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaWebFetchTool20260209>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaWebFetchTool20260309>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaWebSearchTool20260318>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaWebFetchTool20260318>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaAdvisorTool20260301>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaToolSearchToolBm25_20251119>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaToolSearchToolRegex20251119>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaMcpToolset>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BetaWaitTool20261101>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(Utf8JsonWriter writer, Tool value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}
