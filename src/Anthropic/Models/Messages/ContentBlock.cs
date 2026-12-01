using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Messages;

[JsonConverter(typeof(ContentBlockConverter))]
public record class ContentBlock : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, ContentBlockType> Type
    {
        get
        {
            return this.Value switch
            {
                TextBlock _ => ContentBlockType.Text,
                ThinkingBlock _ => ContentBlockType.Thinking,
                RedactedThinkingBlock _ => ContentBlockType.RedactedThinking,
                ToolUseBlock _ => ContentBlockType.ToolUse,
                ServerToolUseBlock _ => ContentBlockType.ServerToolUse,
                WebSearchToolResultBlock _ => ContentBlockType.WebSearchToolResult,
                WebFetchToolResultBlock _ => ContentBlockType.WebFetchToolResult,
                CodeExecutionToolResultBlock _ => ContentBlockType.CodeExecutionToolResult,
                BashCodeExecutionToolResultBlock _ => ContentBlockType.BashCodeExecutionToolResult,
                TextEditorCodeExecutionToolResultBlock _ =>
                    ContentBlockType.TextEditorCodeExecutionToolResult,
                ToolSearchToolResultBlock _ => ContentBlockType.ToolSearchToolResult,
                ContainerUploadBlock _ => ContentBlockType.ContainerUpload,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, ContentBlockType>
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

    public ContentBlock(TextBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(ThinkingBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(RedactedThinkingBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(ToolUseBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(ServerToolUseBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(WebSearchToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(WebFetchToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(CodeExecutionToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(BashCodeExecutionToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(TextEditorCodeExecutionToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(ToolSearchToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(ContainerUploadBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlock(JsonElement element)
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
                    "Data did not match any variant of ContentBlock"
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
                "Data did not match any variant of ContentBlock"
            ),
        };
    }

    public static implicit operator ContentBlock(TextBlock value) => new(value);

    public static implicit operator ContentBlock(ThinkingBlock value) => new(value);

    public static implicit operator ContentBlock(RedactedThinkingBlock value) => new(value);

    public static implicit operator ContentBlock(ToolUseBlock value) => new(value);

    public static implicit operator ContentBlock(ServerToolUseBlock value) => new(value);

    public static implicit operator ContentBlock(WebSearchToolResultBlock value) => new(value);

    public static implicit operator ContentBlock(WebFetchToolResultBlock value) => new(value);

    public static implicit operator ContentBlock(CodeExecutionToolResultBlock value) => new(value);

    public static implicit operator ContentBlock(BashCodeExecutionToolResultBlock value) =>
        new(value);

    public static implicit operator ContentBlock(TextEditorCodeExecutionToolResultBlock value) =>
        new(value);

    public static implicit operator ContentBlock(ToolSearchToolResultBlock value) => new(value);

    public static implicit operator ContentBlock(ContainerUploadBlock value) => new(value);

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
                "Data did not match any variant of ContentBlock"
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

    public virtual bool Equals(ContentBlock? other) =>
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

sealed class ContentBlockConverter : JsonConverter<ContentBlock>
{
    public override ContentBlock? Read(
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
                return new ContentBlock(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        ContentBlock value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(ContentBlockTypeConverter))]
public enum ContentBlockType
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

sealed class ContentBlockTypeConverter : JsonConverter<ContentBlockType>
{
    public override ContentBlockType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text" => ContentBlockType.Text,
            "thinking" => ContentBlockType.Thinking,
            "redacted_thinking" => ContentBlockType.RedactedThinking,
            "tool_use" => ContentBlockType.ToolUse,
            "server_tool_use" => ContentBlockType.ServerToolUse,
            "web_search_tool_result" => ContentBlockType.WebSearchToolResult,
            "web_fetch_tool_result" => ContentBlockType.WebFetchToolResult,
            "code_execution_tool_result" => ContentBlockType.CodeExecutionToolResult,
            "bash_code_execution_tool_result" => ContentBlockType.BashCodeExecutionToolResult,
            "text_editor_code_execution_tool_result" =>
                ContentBlockType.TextEditorCodeExecutionToolResult,
            "tool_search_tool_result" => ContentBlockType.ToolSearchToolResult,
            "container_upload" => ContentBlockType.ContainerUpload,
            _ => (ContentBlockType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ContentBlockType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ContentBlockType.Text => "text",
                ContentBlockType.Thinking => "thinking",
                ContentBlockType.RedactedThinking => "redacted_thinking",
                ContentBlockType.ToolUse => "tool_use",
                ContentBlockType.ServerToolUse => "server_tool_use",
                ContentBlockType.WebSearchToolResult => "web_search_tool_result",
                ContentBlockType.WebFetchToolResult => "web_fetch_tool_result",
                ContentBlockType.CodeExecutionToolResult => "code_execution_tool_result",
                ContentBlockType.BashCodeExecutionToolResult => "bash_code_execution_tool_result",
                ContentBlockType.TextEditorCodeExecutionToolResult =>
                    "text_editor_code_execution_tool_result",
                ContentBlockType.ToolSearchToolResult => "tool_search_tool_result",
                ContentBlockType.ContainerUpload => "container_upload",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
