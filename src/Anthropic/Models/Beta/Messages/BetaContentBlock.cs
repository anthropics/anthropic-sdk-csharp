using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(BetaContentBlockConverter))]
public record class BetaContentBlock : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaContentBlockType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlock _ => BetaContentBlockType.Text,
                BetaThinkingBlock _ => BetaContentBlockType.Thinking,
                BetaRedactedThinkingBlock _ => BetaContentBlockType.RedactedThinking,
                BetaToolUseBlock _ => BetaContentBlockType.ToolUse,
                BetaServerToolUseBlock _ => BetaContentBlockType.ServerToolUse,
                BetaWebSearchToolResultBlock _ => BetaContentBlockType.WebSearchToolResult,
                BetaWebFetchToolResultBlock _ => BetaContentBlockType.WebFetchToolResult,
                BetaAdvisorToolResultBlock _ => BetaContentBlockType.AdvisorToolResult,
                BetaCodeExecutionToolResultBlock _ => BetaContentBlockType.CodeExecutionToolResult,
                BetaBashCodeExecutionToolResultBlock _ =>
                    BetaContentBlockType.BashCodeExecutionToolResult,
                BetaTextEditorCodeExecutionToolResultBlock _ =>
                    BetaContentBlockType.TextEditorCodeExecutionToolResult,
                BetaToolSearchToolResultBlock _ => BetaContentBlockType.ToolSearchToolResult,
                BetaMcpToolUseBlock _ => BetaContentBlockType.McpToolUse,
                BetaMcpToolResultBlock _ => BetaContentBlockType.McpToolResult,
                BetaContainerUploadBlock _ => BetaContentBlockType.ContainerUpload,
                BetaCompactionBlock _ => BetaContentBlockType.Compaction,
                BetaFallbackBlock _ => BetaContentBlockType.Fallback,
                BetaMcpToolListingBlock _ => BetaContentBlockType.McpToolListing,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaContentBlockType>
                >(this.Json, "type"),
            };
        }
    }

    public string? Signature
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlock _ => null,
                BetaThinkingBlock x => x.Signature,
                BetaRedactedThinkingBlock _ => null,
                BetaToolUseBlock _ => null,
                BetaServerToolUseBlock _ => null,
                BetaWebSearchToolResultBlock _ => null,
                BetaWebFetchToolResultBlock _ => null,
                BetaAdvisorToolResultBlock _ => null,
                BetaCodeExecutionToolResultBlock _ => null,
                BetaBashCodeExecutionToolResultBlock _ => null,
                BetaTextEditorCodeExecutionToolResultBlock _ => null,
                BetaToolSearchToolResultBlock _ => null,
                BetaMcpToolUseBlock _ => null,
                BetaMcpToolResultBlock _ => null,
                BetaContainerUploadBlock _ => null,
                BetaCompactionBlock x => x.Signature,
                BetaFallbackBlock _ => null,
                BetaMcpToolListingBlock _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "signature"),
            };
        }
    }

    public string? ID
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlock _ => null,
                BetaThinkingBlock _ => null,
                BetaRedactedThinkingBlock _ => null,
                BetaToolUseBlock x => x.ID,
                BetaServerToolUseBlock x => x.ID,
                BetaWebSearchToolResultBlock _ => null,
                BetaWebFetchToolResultBlock _ => null,
                BetaAdvisorToolResultBlock _ => null,
                BetaCodeExecutionToolResultBlock _ => null,
                BetaBashCodeExecutionToolResultBlock _ => null,
                BetaTextEditorCodeExecutionToolResultBlock _ => null,
                BetaToolSearchToolResultBlock _ => null,
                BetaMcpToolUseBlock x => x.ID,
                BetaMcpToolResultBlock _ => null,
                BetaContainerUploadBlock _ => null,
                BetaCompactionBlock _ => null,
                BetaFallbackBlock _ => null,
                BetaMcpToolListingBlock _ => null,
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
                BetaTextBlock _ => null,
                BetaThinkingBlock _ => null,
                BetaRedactedThinkingBlock _ => null,
                BetaToolUseBlock _ => null,
                BetaServerToolUseBlock _ => null,
                BetaWebSearchToolResultBlock x => x.ToolUseID,
                BetaWebFetchToolResultBlock x => x.ToolUseID,
                BetaAdvisorToolResultBlock x => x.ToolUseID,
                BetaCodeExecutionToolResultBlock x => x.ToolUseID,
                BetaBashCodeExecutionToolResultBlock x => x.ToolUseID,
                BetaTextEditorCodeExecutionToolResultBlock x => x.ToolUseID,
                BetaToolSearchToolResultBlock x => x.ToolUseID,
                BetaMcpToolUseBlock _ => null,
                BetaMcpToolResultBlock x => x.ToolUseID,
                BetaContainerUploadBlock _ => null,
                BetaCompactionBlock _ => null,
                BetaFallbackBlock _ => null,
                BetaMcpToolListingBlock _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "tool_use_id"
                ),
            };
        }
    }

    public BetaContentBlock(BetaTextBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaThinkingBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaRedactedThinkingBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaToolUseBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaServerToolUseBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaWebSearchToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaWebFetchToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaAdvisorToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaCodeExecutionToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaBashCodeExecutionToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(
        BetaTextEditorCodeExecutionToolResultBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaToolSearchToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaMcpToolUseBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaMcpToolResultBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaContainerUploadBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaCompactionBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaFallbackBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(BetaMcpToolListingBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlock(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTextBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickText(out var value)) {
    ///     // `value` is of type `BetaTextBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickText([NotNullWhen(true)] out BetaTextBlock? value)
    {
        value = this.Value as BetaTextBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaThinkingBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickThinking(out var value)) {
    ///     // `value` is of type `BetaThinkingBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickThinking([NotNullWhen(true)] out BetaThinkingBlock? value)
    {
        value = this.Value as BetaThinkingBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRedactedThinkingBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRedactedThinking(out var value)) {
    ///     // `value` is of type `BetaRedactedThinkingBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRedactedThinking([NotNullWhen(true)] out BetaRedactedThinkingBlock? value)
    {
        value = this.Value as BetaRedactedThinkingBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolUseBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolUse(out var value)) {
    ///     // `value` is of type `BetaToolUseBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolUse([NotNullWhen(true)] out BetaToolUseBlock? value)
    {
        value = this.Value as BetaToolUseBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaServerToolUseBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickServerToolUse(out var value)) {
    ///     // `value` is of type `BetaServerToolUseBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickServerToolUse([NotNullWhen(true)] out BetaServerToolUseBlock? value)
    {
        value = this.Value as BetaServerToolUseBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWebSearchToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebSearchToolResult(out var value)) {
    ///     // `value` is of type `BetaWebSearchToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebSearchToolResult(
        [NotNullWhen(true)] out BetaWebSearchToolResultBlock? value
    )
    {
        value = this.Value as BetaWebSearchToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWebFetchToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebFetchToolResult(out var value)) {
    ///     // `value` is of type `BetaWebFetchToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebFetchToolResult(
        [NotNullWhen(true)] out BetaWebFetchToolResultBlock? value
    )
    {
        value = this.Value as BetaWebFetchToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaAdvisorToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAdvisorToolResult(out var value)) {
    ///     // `value` is of type `BetaAdvisorToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAdvisorToolResult([NotNullWhen(true)] out BetaAdvisorToolResultBlock? value)
    {
        value = this.Value as BetaAdvisorToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCodeExecutionToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `BetaCodeExecutionToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCodeExecutionToolResult(
        [NotNullWhen(true)] out BetaCodeExecutionToolResultBlock? value
    )
    {
        value = this.Value as BetaCodeExecutionToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaBashCodeExecutionToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBashCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `BetaBashCodeExecutionToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBashCodeExecutionToolResult(
        [NotNullWhen(true)] out BetaBashCodeExecutionToolResultBlock? value
    )
    {
        value = this.Value as BetaBashCodeExecutionToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTextEditorCodeExecutionToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTextEditorCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `BetaTextEditorCodeExecutionToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTextEditorCodeExecutionToolResult(
        [NotNullWhen(true)] out BetaTextEditorCodeExecutionToolResultBlock? value
    )
    {
        value = this.Value as BetaTextEditorCodeExecutionToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolSearchToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolSearchToolResult(out var value)) {
    ///     // `value` is of type `BetaToolSearchToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolSearchToolResult(
        [NotNullWhen(true)] out BetaToolSearchToolResultBlock? value
    )
    {
        value = this.Value as BetaToolSearchToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMcpToolUseBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMcpToolUse(out var value)) {
    ///     // `value` is of type `BetaMcpToolUseBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMcpToolUse([NotNullWhen(true)] out BetaMcpToolUseBlock? value)
    {
        value = this.Value as BetaMcpToolUseBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMcpToolResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMcpToolResult(out var value)) {
    ///     // `value` is of type `BetaMcpToolResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMcpToolResult([NotNullWhen(true)] out BetaMcpToolResultBlock? value)
    {
        value = this.Value as BetaMcpToolResultBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaContainerUploadBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickContainerUpload(out var value)) {
    ///     // `value` is of type `BetaContainerUploadBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickContainerUpload([NotNullWhen(true)] out BetaContainerUploadBlock? value)
    {
        value = this.Value as BetaContainerUploadBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCompactionBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompaction(out var value)) {
    ///     // `value` is of type `BetaCompactionBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompaction([NotNullWhen(true)] out BetaCompactionBlock? value)
    {
        value = this.Value as BetaCompactionBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaFallbackBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFallback(out var value)) {
    ///     // `value` is of type `BetaFallbackBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFallback([NotNullWhen(true)] out BetaFallbackBlock? value)
    {
        value = this.Value as BetaFallbackBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMcpToolListingBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMcpToolListing(out var value)) {
    ///     // `value` is of type `BetaMcpToolListingBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMcpToolListing([NotNullWhen(true)] out BetaMcpToolListingBlock? value)
    {
        value = this.Value as BetaMcpToolListingBlock;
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
    ///     (BetaTextBlock value) =&gt; {...},
    ///     (BetaThinkingBlock value) =&gt; {...},
    ///     (BetaRedactedThinkingBlock value) =&gt; {...},
    ///     (BetaToolUseBlock value) =&gt; {...},
    ///     (BetaServerToolUseBlock value) =&gt; {...},
    ///     (BetaWebSearchToolResultBlock value) =&gt; {...},
    ///     (BetaWebFetchToolResultBlock value) =&gt; {...},
    ///     (BetaAdvisorToolResultBlock value) =&gt; {...},
    ///     (BetaCodeExecutionToolResultBlock value) =&gt; {...},
    ///     (BetaBashCodeExecutionToolResultBlock value) =&gt; {...},
    ///     (BetaTextEditorCodeExecutionToolResultBlock value) =&gt; {...},
    ///     (BetaToolSearchToolResultBlock value) =&gt; {...},
    ///     (BetaMcpToolUseBlock value) =&gt; {...},
    ///     (BetaMcpToolResultBlock value) =&gt; {...},
    ///     (BetaContainerUploadBlock value) =&gt; {...},
    ///     (BetaCompactionBlock value) =&gt; {...},
    ///     (BetaFallbackBlock value) =&gt; {...},
    ///     (BetaMcpToolListingBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaTextBlock> text,
        System::Action<BetaThinkingBlock> thinking,
        System::Action<BetaRedactedThinkingBlock> redactedThinking,
        System::Action<BetaToolUseBlock> toolUse,
        System::Action<BetaServerToolUseBlock> serverToolUse,
        System::Action<BetaWebSearchToolResultBlock> webSearchToolResult,
        System::Action<BetaWebFetchToolResultBlock> webFetchToolResult,
        System::Action<BetaAdvisorToolResultBlock> advisorToolResult,
        System::Action<BetaCodeExecutionToolResultBlock> codeExecutionToolResult,
        System::Action<BetaBashCodeExecutionToolResultBlock> bashCodeExecutionToolResult,
        System::Action<BetaTextEditorCodeExecutionToolResultBlock> textEditorCodeExecutionToolResult,
        System::Action<BetaToolSearchToolResultBlock> toolSearchToolResult,
        System::Action<BetaMcpToolUseBlock> mcpToolUse,
        System::Action<BetaMcpToolResultBlock> mcpToolResult,
        System::Action<BetaContainerUploadBlock> containerUpload,
        System::Action<BetaCompactionBlock> compaction,
        System::Action<BetaFallbackBlock> fallback,
        System::Action<BetaMcpToolListingBlock> mcpToolListing
    )
    {
        switch (this.Value)
        {
            case BetaTextBlock value:
                text(value);
                break;
            case BetaThinkingBlock value:
                thinking(value);
                break;
            case BetaRedactedThinkingBlock value:
                redactedThinking(value);
                break;
            case BetaToolUseBlock value:
                toolUse(value);
                break;
            case BetaServerToolUseBlock value:
                serverToolUse(value);
                break;
            case BetaWebSearchToolResultBlock value:
                webSearchToolResult(value);
                break;
            case BetaWebFetchToolResultBlock value:
                webFetchToolResult(value);
                break;
            case BetaAdvisorToolResultBlock value:
                advisorToolResult(value);
                break;
            case BetaCodeExecutionToolResultBlock value:
                codeExecutionToolResult(value);
                break;
            case BetaBashCodeExecutionToolResultBlock value:
                bashCodeExecutionToolResult(value);
                break;
            case BetaTextEditorCodeExecutionToolResultBlock value:
                textEditorCodeExecutionToolResult(value);
                break;
            case BetaToolSearchToolResultBlock value:
                toolSearchToolResult(value);
                break;
            case BetaMcpToolUseBlock value:
                mcpToolUse(value);
                break;
            case BetaMcpToolResultBlock value:
                mcpToolResult(value);
                break;
            case BetaContainerUploadBlock value:
                containerUpload(value);
                break;
            case BetaCompactionBlock value:
                compaction(value);
                break;
            case BetaFallbackBlock value:
                fallback(value);
                break;
            case BetaMcpToolListingBlock value:
                mcpToolListing(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaContentBlock"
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
    ///     (BetaTextBlock value) =&gt; {...},
    ///     (BetaThinkingBlock value) =&gt; {...},
    ///     (BetaRedactedThinkingBlock value) =&gt; {...},
    ///     (BetaToolUseBlock value) =&gt; {...},
    ///     (BetaServerToolUseBlock value) =&gt; {...},
    ///     (BetaWebSearchToolResultBlock value) =&gt; {...},
    ///     (BetaWebFetchToolResultBlock value) =&gt; {...},
    ///     (BetaAdvisorToolResultBlock value) =&gt; {...},
    ///     (BetaCodeExecutionToolResultBlock value) =&gt; {...},
    ///     (BetaBashCodeExecutionToolResultBlock value) =&gt; {...},
    ///     (BetaTextEditorCodeExecutionToolResultBlock value) =&gt; {...},
    ///     (BetaToolSearchToolResultBlock value) =&gt; {...},
    ///     (BetaMcpToolUseBlock value) =&gt; {...},
    ///     (BetaMcpToolResultBlock value) =&gt; {...},
    ///     (BetaContainerUploadBlock value) =&gt; {...},
    ///     (BetaCompactionBlock value) =&gt; {...},
    ///     (BetaFallbackBlock value) =&gt; {...},
    ///     (BetaMcpToolListingBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaTextBlock, T> text,
        System::Func<BetaThinkingBlock, T> thinking,
        System::Func<BetaRedactedThinkingBlock, T> redactedThinking,
        System::Func<BetaToolUseBlock, T> toolUse,
        System::Func<BetaServerToolUseBlock, T> serverToolUse,
        System::Func<BetaWebSearchToolResultBlock, T> webSearchToolResult,
        System::Func<BetaWebFetchToolResultBlock, T> webFetchToolResult,
        System::Func<BetaAdvisorToolResultBlock, T> advisorToolResult,
        System::Func<BetaCodeExecutionToolResultBlock, T> codeExecutionToolResult,
        System::Func<BetaBashCodeExecutionToolResultBlock, T> bashCodeExecutionToolResult,
        System::Func<
            BetaTextEditorCodeExecutionToolResultBlock,
            T
        > textEditorCodeExecutionToolResult,
        System::Func<BetaToolSearchToolResultBlock, T> toolSearchToolResult,
        System::Func<BetaMcpToolUseBlock, T> mcpToolUse,
        System::Func<BetaMcpToolResultBlock, T> mcpToolResult,
        System::Func<BetaContainerUploadBlock, T> containerUpload,
        System::Func<BetaCompactionBlock, T> compaction,
        System::Func<BetaFallbackBlock, T> fallback,
        System::Func<BetaMcpToolListingBlock, T> mcpToolListing
    )
    {
        return this.Value switch
        {
            BetaTextBlock value => text(value),
            BetaThinkingBlock value => thinking(value),
            BetaRedactedThinkingBlock value => redactedThinking(value),
            BetaToolUseBlock value => toolUse(value),
            BetaServerToolUseBlock value => serverToolUse(value),
            BetaWebSearchToolResultBlock value => webSearchToolResult(value),
            BetaWebFetchToolResultBlock value => webFetchToolResult(value),
            BetaAdvisorToolResultBlock value => advisorToolResult(value),
            BetaCodeExecutionToolResultBlock value => codeExecutionToolResult(value),
            BetaBashCodeExecutionToolResultBlock value => bashCodeExecutionToolResult(value),
            BetaTextEditorCodeExecutionToolResultBlock value => textEditorCodeExecutionToolResult(
                value
            ),
            BetaToolSearchToolResultBlock value => toolSearchToolResult(value),
            BetaMcpToolUseBlock value => mcpToolUse(value),
            BetaMcpToolResultBlock value => mcpToolResult(value),
            BetaContainerUploadBlock value => containerUpload(value),
            BetaCompactionBlock value => compaction(value),
            BetaFallbackBlock value => fallback(value),
            BetaMcpToolListingBlock value => mcpToolListing(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaContentBlock"
            ),
        };
    }

    public static implicit operator BetaContentBlock(BetaTextBlock value) => new(value);

    public static implicit operator BetaContentBlock(BetaThinkingBlock value) => new(value);

    public static implicit operator BetaContentBlock(BetaRedactedThinkingBlock value) => new(value);

    public static implicit operator BetaContentBlock(BetaToolUseBlock value) => new(value);

    public static implicit operator BetaContentBlock(BetaServerToolUseBlock value) => new(value);

    public static implicit operator BetaContentBlock(BetaWebSearchToolResultBlock value) =>
        new(value);

    public static implicit operator BetaContentBlock(BetaWebFetchToolResultBlock value) =>
        new(value);

    public static implicit operator BetaContentBlock(BetaAdvisorToolResultBlock value) =>
        new(value);

    public static implicit operator BetaContentBlock(BetaCodeExecutionToolResultBlock value) =>
        new(value);

    public static implicit operator BetaContentBlock(BetaBashCodeExecutionToolResultBlock value) =>
        new(value);

    public static implicit operator BetaContentBlock(
        BetaTextEditorCodeExecutionToolResultBlock value
    ) => new(value);

    public static implicit operator BetaContentBlock(BetaToolSearchToolResultBlock value) =>
        new(value);

    public static implicit operator BetaContentBlock(BetaMcpToolUseBlock value) => new(value);

    public static implicit operator BetaContentBlock(BetaMcpToolResultBlock value) => new(value);

    public static implicit operator BetaContentBlock(BetaContainerUploadBlock value) => new(value);

    public static implicit operator BetaContentBlock(BetaCompactionBlock value) => new(value);

    public static implicit operator BetaContentBlock(BetaFallbackBlock value) => new(value);

    public static implicit operator BetaContentBlock(BetaMcpToolListingBlock value) => new(value);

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
                "Data did not match any variant of BetaContentBlock"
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
            (advisorToolResult) => advisorToolResult.Validate(),
            (codeExecutionToolResult) => codeExecutionToolResult.Validate(),
            (bashCodeExecutionToolResult) => bashCodeExecutionToolResult.Validate(),
            (textEditorCodeExecutionToolResult) => textEditorCodeExecutionToolResult.Validate(),
            (toolSearchToolResult) => toolSearchToolResult.Validate(),
            (mcpToolUse) => mcpToolUse.Validate(),
            (mcpToolResult) => mcpToolResult.Validate(),
            (containerUpload) => containerUpload.Validate(),
            (compaction) => compaction.Validate(),
            (fallback) => fallback.Validate(),
            (mcpToolListing) => mcpToolListing.Validate()
        );
    }

    public virtual bool Equals(BetaContentBlock? other) =>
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
            BetaTextBlock _ => 0,
            BetaThinkingBlock _ => 1,
            BetaRedactedThinkingBlock _ => 2,
            BetaToolUseBlock _ => 3,
            BetaServerToolUseBlock _ => 4,
            BetaWebSearchToolResultBlock _ => 5,
            BetaWebFetchToolResultBlock _ => 6,
            BetaAdvisorToolResultBlock _ => 7,
            BetaCodeExecutionToolResultBlock _ => 8,
            BetaBashCodeExecutionToolResultBlock _ => 9,
            BetaTextEditorCodeExecutionToolResultBlock _ => 10,
            BetaToolSearchToolResultBlock _ => 11,
            BetaMcpToolUseBlock _ => 12,
            BetaMcpToolResultBlock _ => 13,
            BetaContainerUploadBlock _ => 14,
            BetaCompactionBlock _ => 15,
            BetaFallbackBlock _ => 16,
            BetaMcpToolListingBlock _ => 17,
            _ => -1,
        };
    }
}

sealed class BetaContentBlockConverter : JsonConverter<BetaContentBlock>
{
    public override BetaContentBlock? Read(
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
                    var deserialized = JsonSerializer.Deserialize<BetaTextBlock>(element, options);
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
                    var deserialized = JsonSerializer.Deserialize<BetaThinkingBlock>(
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
            case "redacted_thinking":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaRedactedThinkingBlock>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaToolUseBlock>(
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
            case "server_tool_use":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaServerToolUseBlock>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaWebSearchToolResultBlock>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaWebFetchToolResultBlock>(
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
            case "advisor_tool_result":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaAdvisorToolResultBlock>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaCodeExecutionToolResultBlock>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaBashCodeExecutionToolResultBlock>(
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
                        JsonSerializer.Deserialize<BetaTextEditorCodeExecutionToolResultBlock>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaToolSearchToolResultBlock>(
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
            case "mcp_tool_use":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaMcpToolUseBlock>(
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
            case "mcp_tool_result":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaMcpToolResultBlock>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaContainerUploadBlock>(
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
            case "compaction":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaCompactionBlock>(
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
            case "fallback":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaFallbackBlock>(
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
            case "mcp_tool_listing":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaMcpToolListingBlock>(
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
                return new BetaContentBlock(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaContentBlock value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaContentBlockTypeConverter))]
public enum BetaContentBlockType
{
    Text = 0,
    Thinking = 1,
    RedactedThinking = 2,
    ToolUse = 3,
    ServerToolUse = 4,
    WebSearchToolResult = 5,
    WebFetchToolResult = 6,
    AdvisorToolResult = 7,
    CodeExecutionToolResult = 8,
    BashCodeExecutionToolResult = 9,
    TextEditorCodeExecutionToolResult = 10,
    ToolSearchToolResult = 11,
    McpToolUse = 12,
    McpToolResult = 13,
    ContainerUpload = 14,
    Compaction = 15,
    Fallback = 16,
    McpToolListing = 17,
}

sealed class BetaContentBlockTypeConverter : JsonConverter<BetaContentBlockType>
{
    public override BetaContentBlockType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text" => BetaContentBlockType.Text,
            "thinking" => BetaContentBlockType.Thinking,
            "redacted_thinking" => BetaContentBlockType.RedactedThinking,
            "tool_use" => BetaContentBlockType.ToolUse,
            "server_tool_use" => BetaContentBlockType.ServerToolUse,
            "web_search_tool_result" => BetaContentBlockType.WebSearchToolResult,
            "web_fetch_tool_result" => BetaContentBlockType.WebFetchToolResult,
            "advisor_tool_result" => BetaContentBlockType.AdvisorToolResult,
            "code_execution_tool_result" => BetaContentBlockType.CodeExecutionToolResult,
            "bash_code_execution_tool_result" => BetaContentBlockType.BashCodeExecutionToolResult,
            "text_editor_code_execution_tool_result" =>
                BetaContentBlockType.TextEditorCodeExecutionToolResult,
            "tool_search_tool_result" => BetaContentBlockType.ToolSearchToolResult,
            "mcp_tool_use" => BetaContentBlockType.McpToolUse,
            "mcp_tool_result" => BetaContentBlockType.McpToolResult,
            "container_upload" => BetaContentBlockType.ContainerUpload,
            "compaction" => BetaContentBlockType.Compaction,
            "fallback" => BetaContentBlockType.Fallback,
            "mcp_tool_listing" => BetaContentBlockType.McpToolListing,
            _ => (BetaContentBlockType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaContentBlockType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaContentBlockType.Text => "text",
                BetaContentBlockType.Thinking => "thinking",
                BetaContentBlockType.RedactedThinking => "redacted_thinking",
                BetaContentBlockType.ToolUse => "tool_use",
                BetaContentBlockType.ServerToolUse => "server_tool_use",
                BetaContentBlockType.WebSearchToolResult => "web_search_tool_result",
                BetaContentBlockType.WebFetchToolResult => "web_fetch_tool_result",
                BetaContentBlockType.AdvisorToolResult => "advisor_tool_result",
                BetaContentBlockType.CodeExecutionToolResult => "code_execution_tool_result",
                BetaContentBlockType.BashCodeExecutionToolResult =>
                    "bash_code_execution_tool_result",
                BetaContentBlockType.TextEditorCodeExecutionToolResult =>
                    "text_editor_code_execution_tool_result",
                BetaContentBlockType.ToolSearchToolResult => "tool_search_tool_result",
                BetaContentBlockType.McpToolUse => "mcp_tool_use",
                BetaContentBlockType.McpToolResult => "mcp_tool_result",
                BetaContentBlockType.ContainerUpload => "container_upload",
                BetaContentBlockType.Compaction => "compaction",
                BetaContentBlockType.Fallback => "fallback",
                BetaContentBlockType.McpToolListing => "mcp_tool_listing",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
