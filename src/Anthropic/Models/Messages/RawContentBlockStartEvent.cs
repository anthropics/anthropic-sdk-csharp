using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Messages;

[JsonConverter(
    typeof(JsonModelConverter<RawContentBlockStartEvent, RawContentBlockStartEventFromRaw>)
)]
public sealed record class RawContentBlockStartEvent : JsonModel
{
    public required RawContentBlockStartEventContentBlock ContentBlock
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<RawContentBlockStartEventContentBlock>(
                "content_block"
            );
        }
        init { this._rawData.Set("content_block", value); }
    }

    public required long Index
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("index");
        }
        init { this._rawData.Set("index", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.ContentBlock.Validate();
        _ = this.Index;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("content_block_start")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public RawContentBlockStartEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("content_block_start");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RawContentBlockStartEvent(RawContentBlockStartEvent rawContentBlockStartEvent)
        : base(rawContentBlockStartEvent) { }
#pragma warning restore CS8618

    public RawContentBlockStartEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("content_block_start");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RawContentBlockStartEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RawContentBlockStartEventFromRaw.FromRawUnchecked"/>
    public static RawContentBlockStartEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RawContentBlockStartEventFromRaw : IFromRawJson<RawContentBlockStartEvent>
{
    /// <inheritdoc/>
    public RawContentBlockStartEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => RawContentBlockStartEvent.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(RawContentBlockStartEventContentBlockConverter))]
public record class RawContentBlockStartEventContentBlock : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, RawContentBlockStartEventContentBlockType> Type
    {
        get
        {
            return this.Value switch
            {
                TextBlock _ => RawContentBlockStartEventContentBlockType.Text,
                ThinkingBlock _ => RawContentBlockStartEventContentBlockType.Thinking,
                RedactedThinkingBlock _ =>
                    RawContentBlockStartEventContentBlockType.RedactedThinking,
                ToolUseBlock _ => RawContentBlockStartEventContentBlockType.ToolUse,
                ServerToolUseBlock _ => RawContentBlockStartEventContentBlockType.ServerToolUse,
                WebSearchToolResultBlock _ =>
                    RawContentBlockStartEventContentBlockType.WebSearchToolResult,
                WebFetchToolResultBlock _ =>
                    RawContentBlockStartEventContentBlockType.WebFetchToolResult,
                CodeExecutionToolResultBlock _ =>
                    RawContentBlockStartEventContentBlockType.CodeExecutionToolResult,
                BashCodeExecutionToolResultBlock _ =>
                    RawContentBlockStartEventContentBlockType.BashCodeExecutionToolResult,
                TextEditorCodeExecutionToolResultBlock _ =>
                    RawContentBlockStartEventContentBlockType.TextEditorCodeExecutionToolResult,
                ToolSearchToolResultBlock _ =>
                    RawContentBlockStartEventContentBlockType.ToolSearchToolResult,
                ContainerUploadBlock _ => RawContentBlockStartEventContentBlockType.ContainerUpload,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, RawContentBlockStartEventContentBlockType>
                >(this.Json, "type"),
            };
        }
    }

    public string? ID
    {
        get
        {
            return this.Value switch
            {
                TextBlock _ => null,
                ThinkingBlock _ => null,
                RedactedThinkingBlock _ => null,
                ToolUseBlock x => x.ID,
                ServerToolUseBlock x => x.ID,
                WebSearchToolResultBlock _ => null,
                WebFetchToolResultBlock _ => null,
                CodeExecutionToolResultBlock _ => null,
                BashCodeExecutionToolResultBlock _ => null,
                TextEditorCodeExecutionToolResultBlock _ => null,
                ToolSearchToolResultBlock _ => null,
                ContainerUploadBlock _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "id"),
            };
        }
    }

    public string? ToolUseID
    {
        get
        {
            return this.Value switch
            {
                TextBlock _ => null,
                ThinkingBlock _ => null,
                RedactedThinkingBlock _ => null,
                ToolUseBlock _ => null,
                ServerToolUseBlock _ => null,
                WebSearchToolResultBlock x => x.ToolUseID,
                WebFetchToolResultBlock x => x.ToolUseID,
                CodeExecutionToolResultBlock x => x.ToolUseID,
                BashCodeExecutionToolResultBlock x => x.ToolUseID,
                TextEditorCodeExecutionToolResultBlock x => x.ToolUseID,
                ToolSearchToolResultBlock x => x.ToolUseID,
                ContainerUploadBlock _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "tool_use_id"
                ),
            };
        }
    }

    public RawContentBlockStartEventContentBlock(TextBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(ThinkingBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(
        RedactedThinkingBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(ToolUseBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(
        ServerToolUseBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(
        WebSearchToolResultBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(
        WebFetchToolResultBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(
        CodeExecutionToolResultBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(
        BashCodeExecutionToolResultBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(
        TextEditorCodeExecutionToolResultBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(
        ToolSearchToolResultBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(
        ContainerUploadBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public RawContentBlockStartEventContentBlock(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TextBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickText(out var value)) {
    ///     // `value` is of type `TextBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickText([NotNullWhen(true)] out TextBlock? value)
    {
        value = this.Value as TextBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ThinkingBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickThinking(out var value)) {
    ///     // `value` is of type `ThinkingBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickThinking([NotNullWhen(true)] out ThinkingBlock? value)
    {
        value = this.Value as ThinkingBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RedactedThinkingBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRedactedThinking(out var value)) {
    ///     // `value` is of type `RedactedThinkingBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRedactedThinking([NotNullWhen(true)] out RedactedThinkingBlock? value)
    {
        value = this.Value as RedactedThinkingBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolUseBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolUse(out var value)) {
    ///     // `value` is of type `ToolUseBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolUse([NotNullWhen(true)] out ToolUseBlock? value)
    {
        value = this.Value as ToolUseBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ServerToolUseBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickServerToolUse(out var value)) {
    ///     // `value` is of type `ServerToolUseBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickServerToolUse([NotNullWhen(true)] out ServerToolUseBlock? value)
    {
        value = this.Value as ServerToolUseBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WebSearchToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebSearchToolResult(out var value)) {
    ///     // `value` is of type `WebSearchToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebSearchToolResult([NotNullWhen(true)] out WebSearchToolResultBlock? value)
    {
        value = this.Value as WebSearchToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WebFetchToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebFetchToolResult(out var value)) {
    ///     // `value` is of type `WebFetchToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebFetchToolResult([NotNullWhen(true)] out WebFetchToolResultBlock? value)
    {
        value = this.Value as WebFetchToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CodeExecutionToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `CodeExecutionToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCodeExecutionToolResult(
        [NotNullWhen(true)] out CodeExecutionToolResultBlock? value
    )
    {
        value = this.Value as CodeExecutionToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BashCodeExecutionToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBashCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `BashCodeExecutionToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBashCodeExecutionToolResult(
        [NotNullWhen(true)] out BashCodeExecutionToolResultBlock? value
    )
    {
        value = this.Value as BashCodeExecutionToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TextEditorCodeExecutionToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTextEditorCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `TextEditorCodeExecutionToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTextEditorCodeExecutionToolResult(
        [NotNullWhen(true)] out TextEditorCodeExecutionToolResultBlock? value
    )
    {
        value = this.Value as TextEditorCodeExecutionToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolSearchToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolSearchToolResult(out var value)) {
    ///     // `value` is of type `ToolSearchToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolSearchToolResult(
        [NotNullWhen(true)] out ToolSearchToolResultBlock? value
    )
    {
        value = this.Value as ToolSearchToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ContainerUploadBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickContainerUpload(out var value)) {
    ///     // `value` is of type `ContainerUploadBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickContainerUpload([NotNullWhen(true)] out ContainerUploadBlock? value)
    {
        value = this.Value as ContainerUploadBlock;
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
    ///     (TextBlock value) =&gt; {...},
    ///     (ThinkingBlock value) =&gt; {...},
    ///     (RedactedThinkingBlock value) =&gt; {...},
    ///     (ToolUseBlock value) =&gt; {...},
    ///     (ServerToolUseBlock value) =&gt; {...},
    ///     (WebSearchToolResultBlock value) =&gt; {...},
    ///     (WebFetchToolResultBlock value) =&gt; {...},
    ///     (CodeExecutionToolResultBlock value) =&gt; {...},
    ///     (BashCodeExecutionToolResultBlock value) =&gt; {...},
    ///     (TextEditorCodeExecutionToolResultBlock value) =&gt; {...},
    ///     (ToolSearchToolResultBlock value) =&gt; {...},
    ///     (ContainerUploadBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<TextBlock> text,
        System::Action<ThinkingBlock> thinking,
        System::Action<RedactedThinkingBlock> redactedThinking,
        System::Action<ToolUseBlock> toolUse,
        System::Action<ServerToolUseBlock> serverToolUse,
        System::Action<WebSearchToolResultBlock> webSearchToolResult,
        System::Action<WebFetchToolResultBlock> webFetchToolResult,
        System::Action<CodeExecutionToolResultBlock> codeExecutionToolResult,
        System::Action<BashCodeExecutionToolResultBlock> bashCodeExecutionToolResult,
        System::Action<TextEditorCodeExecutionToolResultBlock> textEditorCodeExecutionToolResult,
        System::Action<ToolSearchToolResultBlock> toolSearchToolResult,
        System::Action<ContainerUploadBlock> containerUpload
    )
    {
        switch (this.Value)
        {
            case TextBlock value:
                text(value);
                break;
            case ThinkingBlock value:
                thinking(value);
                break;
            case RedactedThinkingBlock value:
                redactedThinking(value);
                break;
            case ToolUseBlock value:
                toolUse(value);
                break;
            case ServerToolUseBlock value:
                serverToolUse(value);
                break;
            case WebSearchToolResultBlock value:
                webSearchToolResult(value);
                break;
            case WebFetchToolResultBlock value:
                webFetchToolResult(value);
                break;
            case CodeExecutionToolResultBlock value:
                codeExecutionToolResult(value);
                break;
            case BashCodeExecutionToolResultBlock value:
                bashCodeExecutionToolResult(value);
                break;
            case TextEditorCodeExecutionToolResultBlock value:
                textEditorCodeExecutionToolResult(value);
                break;
            case ToolSearchToolResultBlock value:
                toolSearchToolResult(value);
                break;
            case ContainerUploadBlock value:
                containerUpload(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of RawContentBlockStartEventContentBlock"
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
    ///     (TextBlock value) =&gt; {...},
    ///     (ThinkingBlock value) =&gt; {...},
    ///     (RedactedThinkingBlock value) =&gt; {...},
    ///     (ToolUseBlock value) =&gt; {...},
    ///     (ServerToolUseBlock value) =&gt; {...},
    ///     (WebSearchToolResultBlock value) =&gt; {...},
    ///     (WebFetchToolResultBlock value) =&gt; {...},
    ///     (CodeExecutionToolResultBlock value) =&gt; {...},
    ///     (BashCodeExecutionToolResultBlock value) =&gt; {...},
    ///     (TextEditorCodeExecutionToolResultBlock value) =&gt; {...},
    ///     (ToolSearchToolResultBlock value) =&gt; {...},
    ///     (ContainerUploadBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<TextBlock, T> text,
        System::Func<ThinkingBlock, T> thinking,
        System::Func<RedactedThinkingBlock, T> redactedThinking,
        System::Func<ToolUseBlock, T> toolUse,
        System::Func<ServerToolUseBlock, T> serverToolUse,
        System::Func<WebSearchToolResultBlock, T> webSearchToolResult,
        System::Func<WebFetchToolResultBlock, T> webFetchToolResult,
        System::Func<CodeExecutionToolResultBlock, T> codeExecutionToolResult,
        System::Func<BashCodeExecutionToolResultBlock, T> bashCodeExecutionToolResult,
        System::Func<TextEditorCodeExecutionToolResultBlock, T> textEditorCodeExecutionToolResult,
        System::Func<ToolSearchToolResultBlock, T> toolSearchToolResult,
        System::Func<ContainerUploadBlock, T> containerUpload
    )
    {
        return this.Value switch
        {
            TextBlock value => text(value),
            ThinkingBlock value => thinking(value),
            RedactedThinkingBlock value => redactedThinking(value),
            ToolUseBlock value => toolUse(value),
            ServerToolUseBlock value => serverToolUse(value),
            WebSearchToolResultBlock value => webSearchToolResult(value),
            WebFetchToolResultBlock value => webFetchToolResult(value),
            CodeExecutionToolResultBlock value => codeExecutionToolResult(value),
            BashCodeExecutionToolResultBlock value => bashCodeExecutionToolResult(value),
            TextEditorCodeExecutionToolResultBlock value => textEditorCodeExecutionToolResult(
                value
            ),
            ToolSearchToolResultBlock value => toolSearchToolResult(value),
            ContainerUploadBlock value => containerUpload(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of RawContentBlockStartEventContentBlock"
            ),
        };
    }

    public static implicit operator RawContentBlockStartEventContentBlock(TextBlock value) =>
        new(value);

    public static implicit operator RawContentBlockStartEventContentBlock(ThinkingBlock value) =>
        new(value);

    public static implicit operator RawContentBlockStartEventContentBlock(
        RedactedThinkingBlock value
    ) => new(value);

    public static implicit operator RawContentBlockStartEventContentBlock(ToolUseBlock value) =>
        new(value);

    public static implicit operator RawContentBlockStartEventContentBlock(
        ServerToolUseBlock value
    ) => new(value);

    public static implicit operator RawContentBlockStartEventContentBlock(
        WebSearchToolResultBlock value
    ) => new(value);

    public static implicit operator RawContentBlockStartEventContentBlock(
        WebFetchToolResultBlock value
    ) => new(value);

    public static implicit operator RawContentBlockStartEventContentBlock(
        CodeExecutionToolResultBlock value
    ) => new(value);

    public static implicit operator RawContentBlockStartEventContentBlock(
        BashCodeExecutionToolResultBlock value
    ) => new(value);

    public static implicit operator RawContentBlockStartEventContentBlock(
        TextEditorCodeExecutionToolResultBlock value
    ) => new(value);

    public static implicit operator RawContentBlockStartEventContentBlock(
        ToolSearchToolResultBlock value
    ) => new(value);

    public static implicit operator RawContentBlockStartEventContentBlock(
        ContainerUploadBlock value
    ) => new(value);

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
                "Data did not match any variant of RawContentBlockStartEventContentBlock"
            );
        }
        this.Switch(
            (text) => text.Validate(),
            (thinking) => thinking.Validate(),
            (redactedThinking) => redactedThinking.Validate(),
            (toolUse) => toolUse.Validate(),
            (serverToolUse) => serverToolUse.Validate(),
            (webSearchToolResult) => webSearchToolResult.Validate(),
            (webFetchToolResult) => webFetchToolResult.Validate(),
            (codeExecutionToolResult) => codeExecutionToolResult.Validate(),
            (bashCodeExecutionToolResult) => bashCodeExecutionToolResult.Validate(),
            (textEditorCodeExecutionToolResult) => textEditorCodeExecutionToolResult.Validate(),
            (toolSearchToolResult) => toolSearchToolResult.Validate(),
            (containerUpload) => containerUpload.Validate()
        );
    }

    public virtual bool Equals(RawContentBlockStartEventContentBlock? other) =>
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
            TextBlock _ => 0,
            ThinkingBlock _ => 1,
            RedactedThinkingBlock _ => 2,
            ToolUseBlock _ => 3,
            ServerToolUseBlock _ => 4,
            WebSearchToolResultBlock _ => 5,
            WebFetchToolResultBlock _ => 6,
            CodeExecutionToolResultBlock _ => 7,
            BashCodeExecutionToolResultBlock _ => 8,
            TextEditorCodeExecutionToolResultBlock _ => 9,
            ToolSearchToolResultBlock _ => 10,
            ContainerUploadBlock _ => 11,
            _ => -1,
        };
    }
}

sealed class RawContentBlockStartEventContentBlockConverter
    : JsonConverter<RawContentBlockStartEventContentBlock>
{
    public override RawContentBlockStartEventContentBlock? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "text":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<TextBlock>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "thinking":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ThinkingBlock>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "redacted_thinking":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RedactedThinkingBlock>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "tool_use":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ToolUseBlock>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "server_tool_use":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ServerToolUseBlock>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "web_search_tool_result":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<WebSearchToolResultBlock>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "web_fetch_tool_result":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<WebFetchToolResultBlock>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "code_execution_tool_result":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CodeExecutionToolResultBlock>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "bash_code_execution_tool_result":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BashCodeExecutionToolResultBlock>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "text_editor_code_execution_tool_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<TextEditorCodeExecutionToolResultBlock>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "tool_search_tool_result":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ToolSearchToolResultBlock>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "container_upload":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ContainerUploadBlock>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new RawContentBlockStartEventContentBlock(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        RawContentBlockStartEventContentBlock value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(RawContentBlockStartEventContentBlockTypeConverter))]
public enum RawContentBlockStartEventContentBlockType
{
    Text = 0,
    Thinking = 1,
    RedactedThinking = 2,
    ToolUse = 3,
    ServerToolUse = 4,
    WebSearchToolResult = 5,
    WebFetchToolResult = 6,
    CodeExecutionToolResult = 7,
    BashCodeExecutionToolResult = 8,
    TextEditorCodeExecutionToolResult = 9,
    ToolSearchToolResult = 10,
    ContainerUpload = 11,
}

sealed class RawContentBlockStartEventContentBlockTypeConverter
    : JsonConverter<RawContentBlockStartEventContentBlockType>
{
    public override RawContentBlockStartEventContentBlockType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text" => RawContentBlockStartEventContentBlockType.Text,
            "thinking" => RawContentBlockStartEventContentBlockType.Thinking,
            "redacted_thinking" => RawContentBlockStartEventContentBlockType.RedactedThinking,
            "tool_use" => RawContentBlockStartEventContentBlockType.ToolUse,
            "server_tool_use" => RawContentBlockStartEventContentBlockType.ServerToolUse,
            "web_search_tool_result" =>
                RawContentBlockStartEventContentBlockType.WebSearchToolResult,
            "web_fetch_tool_result" => RawContentBlockStartEventContentBlockType.WebFetchToolResult,
            "code_execution_tool_result" =>
                RawContentBlockStartEventContentBlockType.CodeExecutionToolResult,
            "bash_code_execution_tool_result" =>
                RawContentBlockStartEventContentBlockType.BashCodeExecutionToolResult,
            "text_editor_code_execution_tool_result" =>
                RawContentBlockStartEventContentBlockType.TextEditorCodeExecutionToolResult,
            "tool_search_tool_result" =>
                RawContentBlockStartEventContentBlockType.ToolSearchToolResult,
            "container_upload" => RawContentBlockStartEventContentBlockType.ContainerUpload,
            _ => (RawContentBlockStartEventContentBlockType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        RawContentBlockStartEventContentBlockType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                RawContentBlockStartEventContentBlockType.Text => "text",
                RawContentBlockStartEventContentBlockType.Thinking => "thinking",
                RawContentBlockStartEventContentBlockType.RedactedThinking => "redacted_thinking",
                RawContentBlockStartEventContentBlockType.ToolUse => "tool_use",
                RawContentBlockStartEventContentBlockType.ServerToolUse => "server_tool_use",
                RawContentBlockStartEventContentBlockType.WebSearchToolResult =>
                    "web_search_tool_result",
                RawContentBlockStartEventContentBlockType.WebFetchToolResult =>
                    "web_fetch_tool_result",
                RawContentBlockStartEventContentBlockType.CodeExecutionToolResult =>
                    "code_execution_tool_result",
                RawContentBlockStartEventContentBlockType.BashCodeExecutionToolResult =>
                    "bash_code_execution_tool_result",
                RawContentBlockStartEventContentBlockType.TextEditorCodeExecutionToolResult =>
                    "text_editor_code_execution_tool_result",
                RawContentBlockStartEventContentBlockType.ToolSearchToolResult =>
                    "tool_search_tool_result",
                RawContentBlockStartEventContentBlockType.ContainerUpload => "container_upload",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
