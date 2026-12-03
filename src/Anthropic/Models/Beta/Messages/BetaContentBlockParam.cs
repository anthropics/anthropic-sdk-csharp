using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(BetaContentBlockParamConverter))]
public record class BetaContentBlockParam : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaContentBlockParamType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlockParam _ => BetaContentBlockParamType.Text,
                BetaImageBlockParam _ => BetaContentBlockParamType.Image,
                BetaRequestDocumentBlock _ => BetaContentBlockParamType.Document,
                BetaSearchResultBlockParam _ => BetaContentBlockParamType.SearchResult,
                BetaThinkingBlockParam _ => BetaContentBlockParamType.Thinking,
                BetaRedactedThinkingBlockParam _ => BetaContentBlockParamType.RedactedThinking,
                BetaToolUseBlockParam _ => BetaContentBlockParamType.ToolUse,
                BetaToolResultBlockParam _ => BetaContentBlockParamType.ToolResult,
                BetaServerToolUseBlockParam _ => BetaContentBlockParamType.ServerToolUse,
                BetaWebSearchToolResultBlockParam _ =>
                    BetaContentBlockParamType.WebSearchToolResult,
                BetaWebFetchToolResultBlockParam _ => BetaContentBlockParamType.WebFetchToolResult,
                BetaAdvisorToolResultBlockParam _ => BetaContentBlockParamType.AdvisorToolResult,
                BetaCodeExecutionToolResultBlockParam _ =>
                    BetaContentBlockParamType.CodeExecutionToolResult,
                BetaBashCodeExecutionToolResultBlockParam _ =>
                    BetaContentBlockParamType.BashCodeExecutionToolResult,
                BetaTextEditorCodeExecutionToolResultBlockParam _ =>
                    BetaContentBlockParamType.TextEditorCodeExecutionToolResult,
                BetaToolSearchToolResultBlockParam _ =>
                    BetaContentBlockParamType.ToolSearchToolResult,
                BetaMcpToolUseBlockParam _ => BetaContentBlockParamType.McpToolUse,
                BetaRequestMcpToolResultBlockParam _ => BetaContentBlockParamType.McpToolResult,
                BetaContainerUploadBlockParam _ => BetaContentBlockParamType.ContainerUpload,
                BetaCompactionBlockParam _ => BetaContentBlockParamType.Compaction,
                BetaRequestToolAdditionBlock _ => BetaContentBlockParamType.ToolAddition,
                BetaRequestToolRemovalBlock _ => BetaContentBlockParamType.ToolRemoval,
                BetaMcpToolListingBlockParam _ => BetaContentBlockParamType.McpToolListing,
                BetaFallbackBlockParam _ => BetaContentBlockParamType.Fallback,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaContentBlockParamType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaCacheControlEphemeral? CacheControl
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlockParam x => x.CacheControl,
                BetaImageBlockParam x => x.CacheControl,
                BetaRequestDocumentBlock x => x.CacheControl,
                BetaSearchResultBlockParam x => x.CacheControl,
                BetaThinkingBlockParam _ => null,
                BetaRedactedThinkingBlockParam _ => null,
                BetaToolUseBlockParam x => x.CacheControl,
                BetaToolResultBlockParam x => x.CacheControl,
                BetaServerToolUseBlockParam x => x.CacheControl,
                BetaWebSearchToolResultBlockParam x => x.CacheControl,
                BetaWebFetchToolResultBlockParam x => x.CacheControl,
                BetaAdvisorToolResultBlockParam x => x.CacheControl,
                BetaCodeExecutionToolResultBlockParam x => x.CacheControl,
                BetaBashCodeExecutionToolResultBlockParam x => x.CacheControl,
                BetaTextEditorCodeExecutionToolResultBlockParam x => x.CacheControl,
                BetaToolSearchToolResultBlockParam x => x.CacheControl,
                BetaMcpToolUseBlockParam x => x.CacheControl,
                BetaRequestMcpToolResultBlockParam x => x.CacheControl,
                BetaContainerUploadBlockParam x => x.CacheControl,
                BetaCompactionBlockParam x => x.CacheControl,
                BetaRequestToolAdditionBlock x => x.CacheControl,
                BetaRequestToolRemovalBlock x => x.CacheControl,
                BetaMcpToolListingBlockParam _ => null,
                BetaFallbackBlockParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<BetaCacheControlEphemeral>(
                    this.Json,
                    "cache_control"
                ),
            };
        }
    }

    public string? Title
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlockParam _ => null,
                BetaImageBlockParam _ => null,
                BetaRequestDocumentBlock x => x.Title,
                BetaSearchResultBlockParam x => x.Title,
                BetaThinkingBlockParam _ => null,
                BetaRedactedThinkingBlockParam _ => null,
                BetaToolUseBlockParam _ => null,
                BetaToolResultBlockParam _ => null,
                BetaServerToolUseBlockParam _ => null,
                BetaWebSearchToolResultBlockParam _ => null,
                BetaWebFetchToolResultBlockParam _ => null,
                BetaAdvisorToolResultBlockParam _ => null,
                BetaCodeExecutionToolResultBlockParam _ => null,
                BetaBashCodeExecutionToolResultBlockParam _ => null,
                BetaTextEditorCodeExecutionToolResultBlockParam _ => null,
                BetaToolSearchToolResultBlockParam _ => null,
                BetaMcpToolUseBlockParam _ => null,
                BetaRequestMcpToolResultBlockParam _ => null,
                BetaContainerUploadBlockParam _ => null,
                BetaCompactionBlockParam _ => null,
                BetaRequestToolAdditionBlock _ => null,
                BetaRequestToolRemovalBlock _ => null,
                BetaMcpToolListingBlockParam _ => null,
                BetaFallbackBlockParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "title"),
            };
        }
    }

    public string? Signature
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlockParam _ => null,
                BetaImageBlockParam _ => null,
                BetaRequestDocumentBlock _ => null,
                BetaSearchResultBlockParam _ => null,
                BetaThinkingBlockParam x => x.Signature,
                BetaRedactedThinkingBlockParam _ => null,
                BetaToolUseBlockParam _ => null,
                BetaToolResultBlockParam _ => null,
                BetaServerToolUseBlockParam _ => null,
                BetaWebSearchToolResultBlockParam _ => null,
                BetaWebFetchToolResultBlockParam _ => null,
                BetaAdvisorToolResultBlockParam _ => null,
                BetaCodeExecutionToolResultBlockParam _ => null,
                BetaBashCodeExecutionToolResultBlockParam _ => null,
                BetaTextEditorCodeExecutionToolResultBlockParam _ => null,
                BetaToolSearchToolResultBlockParam _ => null,
                BetaMcpToolUseBlockParam _ => null,
                BetaRequestMcpToolResultBlockParam _ => null,
                BetaContainerUploadBlockParam _ => null,
                BetaCompactionBlockParam x => x.Signature,
                BetaRequestToolAdditionBlock _ => null,
                BetaRequestToolRemovalBlock _ => null,
                BetaMcpToolListingBlockParam _ => null,
                BetaFallbackBlockParam _ => null,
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
                BetaTextBlockParam _ => null,
                BetaImageBlockParam _ => null,
                BetaRequestDocumentBlock _ => null,
                BetaSearchResultBlockParam _ => null,
                BetaThinkingBlockParam _ => null,
                BetaRedactedThinkingBlockParam _ => null,
                BetaToolUseBlockParam x => x.ID,
                BetaToolResultBlockParam _ => null,
                BetaServerToolUseBlockParam x => x.ID,
                BetaWebSearchToolResultBlockParam _ => null,
                BetaWebFetchToolResultBlockParam _ => null,
                BetaAdvisorToolResultBlockParam _ => null,
                BetaCodeExecutionToolResultBlockParam _ => null,
                BetaBashCodeExecutionToolResultBlockParam _ => null,
                BetaTextEditorCodeExecutionToolResultBlockParam _ => null,
                BetaToolSearchToolResultBlockParam _ => null,
                BetaMcpToolUseBlockParam x => x.ID,
                BetaRequestMcpToolResultBlockParam _ => null,
                BetaContainerUploadBlockParam _ => null,
                BetaCompactionBlockParam _ => null,
                BetaRequestToolAdditionBlock _ => null,
                BetaRequestToolRemovalBlock _ => null,
                BetaMcpToolListingBlockParam _ => null,
                BetaFallbackBlockParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "id"),
            };
        }
    }

    public string? ToolsetName
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlockParam _ => null,
                BetaImageBlockParam _ => null,
                BetaRequestDocumentBlock _ => null,
                BetaSearchResultBlockParam _ => null,
                BetaThinkingBlockParam _ => null,
                BetaRedactedThinkingBlockParam _ => null,
                BetaToolUseBlockParam x => x.ToolsetName,
                BetaToolResultBlockParam x => x.ToolsetName,
                BetaServerToolUseBlockParam _ => null,
                BetaWebSearchToolResultBlockParam _ => null,
                BetaWebFetchToolResultBlockParam _ => null,
                BetaAdvisorToolResultBlockParam _ => null,
                BetaCodeExecutionToolResultBlockParam _ => null,
                BetaBashCodeExecutionToolResultBlockParam _ => null,
                BetaTextEditorCodeExecutionToolResultBlockParam _ => null,
                BetaToolSearchToolResultBlockParam _ => null,
                BetaMcpToolUseBlockParam _ => null,
                BetaRequestMcpToolResultBlockParam _ => null,
                BetaContainerUploadBlockParam _ => null,
                BetaCompactionBlockParam _ => null,
                BetaRequestToolAdditionBlock _ => null,
                BetaRequestToolRemovalBlock _ => null,
                BetaMcpToolListingBlockParam _ => null,
                BetaFallbackBlockParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "toolset_name"
                ),
            };
        }
    }

    public string? ToolUseID
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlockParam _ => null,
                BetaImageBlockParam _ => null,
                BetaRequestDocumentBlock _ => null,
                BetaSearchResultBlockParam _ => null,
                BetaThinkingBlockParam _ => null,
                BetaRedactedThinkingBlockParam _ => null,
                BetaToolUseBlockParam _ => null,
                BetaToolResultBlockParam x => x.ToolUseID,
                BetaServerToolUseBlockParam _ => null,
                BetaWebSearchToolResultBlockParam x => x.ToolUseID,
                BetaWebFetchToolResultBlockParam x => x.ToolUseID,
                BetaAdvisorToolResultBlockParam x => x.ToolUseID,
                BetaCodeExecutionToolResultBlockParam x => x.ToolUseID,
                BetaBashCodeExecutionToolResultBlockParam x => x.ToolUseID,
                BetaTextEditorCodeExecutionToolResultBlockParam x => x.ToolUseID,
                BetaToolSearchToolResultBlockParam x => x.ToolUseID,
                BetaMcpToolUseBlockParam _ => null,
                BetaRequestMcpToolResultBlockParam x => x.ToolUseID,
                BetaContainerUploadBlockParam _ => null,
                BetaCompactionBlockParam _ => null,
                BetaRequestToolAdditionBlock _ => null,
                BetaRequestToolRemovalBlock _ => null,
                BetaMcpToolListingBlockParam _ => null,
                BetaFallbackBlockParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "tool_use_id"
                ),
            };
        }
    }

    public bool? IsError
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlockParam _ => null,
                BetaImageBlockParam _ => null,
                BetaRequestDocumentBlock _ => null,
                BetaSearchResultBlockParam _ => null,
                BetaThinkingBlockParam _ => null,
                BetaRedactedThinkingBlockParam _ => null,
                BetaToolUseBlockParam _ => null,
                BetaToolResultBlockParam x => x.IsError,
                BetaServerToolUseBlockParam _ => null,
                BetaWebSearchToolResultBlockParam _ => null,
                BetaWebFetchToolResultBlockParam _ => null,
                BetaAdvisorToolResultBlockParam _ => null,
                BetaCodeExecutionToolResultBlockParam _ => null,
                BetaBashCodeExecutionToolResultBlockParam _ => null,
                BetaTextEditorCodeExecutionToolResultBlockParam _ => null,
                BetaToolSearchToolResultBlockParam _ => null,
                BetaMcpToolUseBlockParam _ => null,
                BetaRequestMcpToolResultBlockParam x => x.IsError,
                BetaContainerUploadBlockParam _ => null,
                BetaCompactionBlockParam _ => null,
                BetaRequestToolAdditionBlock _ => null,
                BetaRequestToolRemovalBlock _ => null,
                BetaMcpToolListingBlockParam _ => null,
                BetaFallbackBlockParam _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(this.Json, "is_error"),
            };
        }
    }

    public BetaContentBlockParam(BetaTextBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaImageBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaRequestDocumentBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaSearchResultBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaThinkingBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaRedactedThinkingBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaToolUseBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaToolResultBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaServerToolUseBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(
        BetaWebSearchToolResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(
        BetaWebFetchToolResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaAdvisorToolResultBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(
        BetaCodeExecutionToolResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(
        BetaBashCodeExecutionToolResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(
        BetaTextEditorCodeExecutionToolResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(
        BetaToolSearchToolResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaMcpToolUseBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(
        BetaRequestMcpToolResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaContainerUploadBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaCompactionBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaRequestToolAdditionBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaRequestToolRemovalBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaMcpToolListingBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(BetaFallbackBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaContentBlockParam(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTextBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickText(out var value)) {
    ///     // `value` is of type `BetaTextBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickText([NotNullWhen(true)] out BetaTextBlockParam? value)
    {
        value = this.Value as BetaTextBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaImageBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickImage(out var value)) {
    ///     // `value` is of type `BetaImageBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickImage([NotNullWhen(true)] out BetaImageBlockParam? value)
    {
        value = this.Value as BetaImageBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRequestDocumentBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRequestDocumentBlock(out var value)) {
    ///     // `value` is of type `BetaRequestDocumentBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRequestDocumentBlock([NotNullWhen(true)] out BetaRequestDocumentBlock? value)
    {
        value = this.Value as BetaRequestDocumentBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaSearchResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSearchResult(out var value)) {
    ///     // `value` is of type `BetaSearchResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSearchResult([NotNullWhen(true)] out BetaSearchResultBlockParam? value)
    {
        value = this.Value as BetaSearchResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaThinkingBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickThinking(out var value)) {
    ///     // `value` is of type `BetaThinkingBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickThinking([NotNullWhen(true)] out BetaThinkingBlockParam? value)
    {
        value = this.Value as BetaThinkingBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRedactedThinkingBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRedactedThinking(out var value)) {
    ///     // `value` is of type `BetaRedactedThinkingBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRedactedThinking(
        [NotNullWhen(true)] out BetaRedactedThinkingBlockParam? value
    )
    {
        value = this.Value as BetaRedactedThinkingBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolUseBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolUse(out var value)) {
    ///     // `value` is of type `BetaToolUseBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolUse([NotNullWhen(true)] out BetaToolUseBlockParam? value)
    {
        value = this.Value as BetaToolUseBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolResult(out var value)) {
    ///     // `value` is of type `BetaToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolResult([NotNullWhen(true)] out BetaToolResultBlockParam? value)
    {
        value = this.Value as BetaToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaServerToolUseBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickServerToolUse(out var value)) {
    ///     // `value` is of type `BetaServerToolUseBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickServerToolUse([NotNullWhen(true)] out BetaServerToolUseBlockParam? value)
    {
        value = this.Value as BetaServerToolUseBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWebSearchToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebSearchToolResult(out var value)) {
    ///     // `value` is of type `BetaWebSearchToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebSearchToolResult(
        [NotNullWhen(true)] out BetaWebSearchToolResultBlockParam? value
    )
    {
        value = this.Value as BetaWebSearchToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaWebFetchToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebFetchToolResult(out var value)) {
    ///     // `value` is of type `BetaWebFetchToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebFetchToolResult(
        [NotNullWhen(true)] out BetaWebFetchToolResultBlockParam? value
    )
    {
        value = this.Value as BetaWebFetchToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaAdvisorToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAdvisorToolResult(out var value)) {
    ///     // `value` is of type `BetaAdvisorToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAdvisorToolResult(
        [NotNullWhen(true)] out BetaAdvisorToolResultBlockParam? value
    )
    {
        value = this.Value as BetaAdvisorToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCodeExecutionToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `BetaCodeExecutionToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCodeExecutionToolResult(
        [NotNullWhen(true)] out BetaCodeExecutionToolResultBlockParam? value
    )
    {
        value = this.Value as BetaCodeExecutionToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaBashCodeExecutionToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBashCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `BetaBashCodeExecutionToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBashCodeExecutionToolResult(
        [NotNullWhen(true)] out BetaBashCodeExecutionToolResultBlockParam? value
    )
    {
        value = this.Value as BetaBashCodeExecutionToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTextEditorCodeExecutionToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTextEditorCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `BetaTextEditorCodeExecutionToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTextEditorCodeExecutionToolResult(
        [NotNullWhen(true)] out BetaTextEditorCodeExecutionToolResultBlockParam? value
    )
    {
        value = this.Value as BetaTextEditorCodeExecutionToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolSearchToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolSearchToolResult(out var value)) {
    ///     // `value` is of type `BetaToolSearchToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolSearchToolResult(
        [NotNullWhen(true)] out BetaToolSearchToolResultBlockParam? value
    )
    {
        value = this.Value as BetaToolSearchToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMcpToolUseBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMcpToolUse(out var value)) {
    ///     // `value` is of type `BetaMcpToolUseBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMcpToolUse([NotNullWhen(true)] out BetaMcpToolUseBlockParam? value)
    {
        value = this.Value as BetaMcpToolUseBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRequestMcpToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRequestMcpToolResult(out var value)) {
    ///     // `value` is of type `BetaRequestMcpToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRequestMcpToolResult(
        [NotNullWhen(true)] out BetaRequestMcpToolResultBlockParam? value
    )
    {
        value = this.Value as BetaRequestMcpToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaContainerUploadBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickContainerUpload(out var value)) {
    ///     // `value` is of type `BetaContainerUploadBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickContainerUpload([NotNullWhen(true)] out BetaContainerUploadBlockParam? value)
    {
        value = this.Value as BetaContainerUploadBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCompactionBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompaction(out var value)) {
    ///     // `value` is of type `BetaCompactionBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompaction([NotNullWhen(true)] out BetaCompactionBlockParam? value)
    {
        value = this.Value as BetaCompactionBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRequestToolAdditionBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRequestToolAdditionBlock(out var value)) {
    ///     // `value` is of type `BetaRequestToolAdditionBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRequestToolAdditionBlock(
        [NotNullWhen(true)] out BetaRequestToolAdditionBlock? value
    )
    {
        value = this.Value as BetaRequestToolAdditionBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRequestToolRemovalBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRequestToolRemovalBlock(out var value)) {
    ///     // `value` is of type `BetaRequestToolRemovalBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRequestToolRemovalBlock(
        [NotNullWhen(true)] out BetaRequestToolRemovalBlock? value
    )
    {
        value = this.Value as BetaRequestToolRemovalBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMcpToolListingBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMcpToolListing(out var value)) {
    ///     // `value` is of type `BetaMcpToolListingBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMcpToolListing([NotNullWhen(true)] out BetaMcpToolListingBlockParam? value)
    {
        value = this.Value as BetaMcpToolListingBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaFallbackBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFallback(out var value)) {
    ///     // `value` is of type `BetaFallbackBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFallback([NotNullWhen(true)] out BetaFallbackBlockParam? value)
    {
        value = this.Value as BetaFallbackBlockParam;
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
    ///     (BetaTextBlockParam value) =&gt; {...},
    ///     (BetaImageBlockParam value) =&gt; {...},
    ///     (BetaRequestDocumentBlock value) =&gt; {...},
    ///     (BetaSearchResultBlockParam value) =&gt; {...},
    ///     (BetaThinkingBlockParam value) =&gt; {...},
    ///     (BetaRedactedThinkingBlockParam value) =&gt; {...},
    ///     (BetaToolUseBlockParam value) =&gt; {...},
    ///     (BetaToolResultBlockParam value) =&gt; {...},
    ///     (BetaServerToolUseBlockParam value) =&gt; {...},
    ///     (BetaWebSearchToolResultBlockParam value) =&gt; {...},
    ///     (BetaWebFetchToolResultBlockParam value) =&gt; {...},
    ///     (BetaAdvisorToolResultBlockParam value) =&gt; {...},
    ///     (BetaCodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (BetaBashCodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (BetaTextEditorCodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (BetaToolSearchToolResultBlockParam value) =&gt; {...},
    ///     (BetaMcpToolUseBlockParam value) =&gt; {...},
    ///     (BetaRequestMcpToolResultBlockParam value) =&gt; {...},
    ///     (BetaContainerUploadBlockParam value) =&gt; {...},
    ///     (BetaCompactionBlockParam value) =&gt; {...},
    ///     (BetaRequestToolAdditionBlock value) =&gt; {...},
    ///     (BetaRequestToolRemovalBlock value) =&gt; {...},
    ///     (BetaMcpToolListingBlockParam value) =&gt; {...},
    ///     (BetaFallbackBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaTextBlockParam> text,
        System::Action<BetaImageBlockParam> image,
        System::Action<BetaRequestDocumentBlock> requestDocumentBlock,
        System::Action<BetaSearchResultBlockParam> searchResult,
        System::Action<BetaThinkingBlockParam> thinking,
        System::Action<BetaRedactedThinkingBlockParam> redactedThinking,
        System::Action<BetaToolUseBlockParam> toolUse,
        System::Action<BetaToolResultBlockParam> toolResult,
        System::Action<BetaServerToolUseBlockParam> serverToolUse,
        System::Action<BetaWebSearchToolResultBlockParam> webSearchToolResult,
        System::Action<BetaWebFetchToolResultBlockParam> webFetchToolResult,
        System::Action<BetaAdvisorToolResultBlockParam> advisorToolResult,
        System::Action<BetaCodeExecutionToolResultBlockParam> codeExecutionToolResult,
        System::Action<BetaBashCodeExecutionToolResultBlockParam> bashCodeExecutionToolResult,
        System::Action<BetaTextEditorCodeExecutionToolResultBlockParam> textEditorCodeExecutionToolResult,
        System::Action<BetaToolSearchToolResultBlockParam> toolSearchToolResult,
        System::Action<BetaMcpToolUseBlockParam> mcpToolUse,
        System::Action<BetaRequestMcpToolResultBlockParam> requestMcpToolResult,
        System::Action<BetaContainerUploadBlockParam> containerUpload,
        System::Action<BetaCompactionBlockParam> compaction,
        System::Action<BetaRequestToolAdditionBlock> requestToolAdditionBlock,
        System::Action<BetaRequestToolRemovalBlock> requestToolRemovalBlock,
        System::Action<BetaMcpToolListingBlockParam> mcpToolListing,
        System::Action<BetaFallbackBlockParam> fallback
    )
    {
        switch (this.Value)
        {
            case BetaTextBlockParam value:
                text(value);
                break;
            case BetaImageBlockParam value:
                image(value);
                break;
            case BetaRequestDocumentBlock value:
                requestDocumentBlock(value);
                break;
            case BetaSearchResultBlockParam value:
                searchResult(value);
                break;
            case BetaThinkingBlockParam value:
                thinking(value);
                break;
            case BetaRedactedThinkingBlockParam value:
                redactedThinking(value);
                break;
            case BetaToolUseBlockParam value:
                toolUse(value);
                break;
            case BetaToolResultBlockParam value:
                toolResult(value);
                break;
            case BetaServerToolUseBlockParam value:
                serverToolUse(value);
                break;
            case BetaWebSearchToolResultBlockParam value:
                webSearchToolResult(value);
                break;
            case BetaWebFetchToolResultBlockParam value:
                webFetchToolResult(value);
                break;
            case BetaAdvisorToolResultBlockParam value:
                advisorToolResult(value);
                break;
            case BetaCodeExecutionToolResultBlockParam value:
                codeExecutionToolResult(value);
                break;
            case BetaBashCodeExecutionToolResultBlockParam value:
                bashCodeExecutionToolResult(value);
                break;
            case BetaTextEditorCodeExecutionToolResultBlockParam value:
                textEditorCodeExecutionToolResult(value);
                break;
            case BetaToolSearchToolResultBlockParam value:
                toolSearchToolResult(value);
                break;
            case BetaMcpToolUseBlockParam value:
                mcpToolUse(value);
                break;
            case BetaRequestMcpToolResultBlockParam value:
                requestMcpToolResult(value);
                break;
            case BetaContainerUploadBlockParam value:
                containerUpload(value);
                break;
            case BetaCompactionBlockParam value:
                compaction(value);
                break;
            case BetaRequestToolAdditionBlock value:
                requestToolAdditionBlock(value);
                break;
            case BetaRequestToolRemovalBlock value:
                requestToolRemovalBlock(value);
                break;
            case BetaMcpToolListingBlockParam value:
                mcpToolListing(value);
                break;
            case BetaFallbackBlockParam value:
                fallback(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaContentBlockParam"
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
    ///     (BetaTextBlockParam value) =&gt; {...},
    ///     (BetaImageBlockParam value) =&gt; {...},
    ///     (BetaRequestDocumentBlock value) =&gt; {...},
    ///     (BetaSearchResultBlockParam value) =&gt; {...},
    ///     (BetaThinkingBlockParam value) =&gt; {...},
    ///     (BetaRedactedThinkingBlockParam value) =&gt; {...},
    ///     (BetaToolUseBlockParam value) =&gt; {...},
    ///     (BetaToolResultBlockParam value) =&gt; {...},
    ///     (BetaServerToolUseBlockParam value) =&gt; {...},
    ///     (BetaWebSearchToolResultBlockParam value) =&gt; {...},
    ///     (BetaWebFetchToolResultBlockParam value) =&gt; {...},
    ///     (BetaAdvisorToolResultBlockParam value) =&gt; {...},
    ///     (BetaCodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (BetaBashCodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (BetaTextEditorCodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (BetaToolSearchToolResultBlockParam value) =&gt; {...},
    ///     (BetaMcpToolUseBlockParam value) =&gt; {...},
    ///     (BetaRequestMcpToolResultBlockParam value) =&gt; {...},
    ///     (BetaContainerUploadBlockParam value) =&gt; {...},
    ///     (BetaCompactionBlockParam value) =&gt; {...},
    ///     (BetaRequestToolAdditionBlock value) =&gt; {...},
    ///     (BetaRequestToolRemovalBlock value) =&gt; {...},
    ///     (BetaMcpToolListingBlockParam value) =&gt; {...},
    ///     (BetaFallbackBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaTextBlockParam, T> text,
        System::Func<BetaImageBlockParam, T> image,
        System::Func<BetaRequestDocumentBlock, T> requestDocumentBlock,
        System::Func<BetaSearchResultBlockParam, T> searchResult,
        System::Func<BetaThinkingBlockParam, T> thinking,
        System::Func<BetaRedactedThinkingBlockParam, T> redactedThinking,
        System::Func<BetaToolUseBlockParam, T> toolUse,
        System::Func<BetaToolResultBlockParam, T> toolResult,
        System::Func<BetaServerToolUseBlockParam, T> serverToolUse,
        System::Func<BetaWebSearchToolResultBlockParam, T> webSearchToolResult,
        System::Func<BetaWebFetchToolResultBlockParam, T> webFetchToolResult,
        System::Func<BetaAdvisorToolResultBlockParam, T> advisorToolResult,
        System::Func<BetaCodeExecutionToolResultBlockParam, T> codeExecutionToolResult,
        System::Func<BetaBashCodeExecutionToolResultBlockParam, T> bashCodeExecutionToolResult,
        System::Func<
            BetaTextEditorCodeExecutionToolResultBlockParam,
            T
        > textEditorCodeExecutionToolResult,
        System::Func<BetaToolSearchToolResultBlockParam, T> toolSearchToolResult,
        System::Func<BetaMcpToolUseBlockParam, T> mcpToolUse,
        System::Func<BetaRequestMcpToolResultBlockParam, T> requestMcpToolResult,
        System::Func<BetaContainerUploadBlockParam, T> containerUpload,
        System::Func<BetaCompactionBlockParam, T> compaction,
        System::Func<BetaRequestToolAdditionBlock, T> requestToolAdditionBlock,
        System::Func<BetaRequestToolRemovalBlock, T> requestToolRemovalBlock,
        System::Func<BetaMcpToolListingBlockParam, T> mcpToolListing,
        System::Func<BetaFallbackBlockParam, T> fallback
    )
    {
        return this.Value switch
        {
            BetaTextBlockParam value => text(value),
            BetaImageBlockParam value => image(value),
            BetaRequestDocumentBlock value => requestDocumentBlock(value),
            BetaSearchResultBlockParam value => searchResult(value),
            BetaThinkingBlockParam value => thinking(value),
            BetaRedactedThinkingBlockParam value => redactedThinking(value),
            BetaToolUseBlockParam value => toolUse(value),
            BetaToolResultBlockParam value => toolResult(value),
            BetaServerToolUseBlockParam value => serverToolUse(value),
            BetaWebSearchToolResultBlockParam value => webSearchToolResult(value),
            BetaWebFetchToolResultBlockParam value => webFetchToolResult(value),
            BetaAdvisorToolResultBlockParam value => advisorToolResult(value),
            BetaCodeExecutionToolResultBlockParam value => codeExecutionToolResult(value),
            BetaBashCodeExecutionToolResultBlockParam value => bashCodeExecutionToolResult(value),
            BetaTextEditorCodeExecutionToolResultBlockParam value =>
                textEditorCodeExecutionToolResult(value),
            BetaToolSearchToolResultBlockParam value => toolSearchToolResult(value),
            BetaMcpToolUseBlockParam value => mcpToolUse(value),
            BetaRequestMcpToolResultBlockParam value => requestMcpToolResult(value),
            BetaContainerUploadBlockParam value => containerUpload(value),
            BetaCompactionBlockParam value => compaction(value),
            BetaRequestToolAdditionBlock value => requestToolAdditionBlock(value),
            BetaRequestToolRemovalBlock value => requestToolRemovalBlock(value),
            BetaMcpToolListingBlockParam value => mcpToolListing(value),
            BetaFallbackBlockParam value => fallback(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaContentBlockParam"
            ),
        };
    }

    public static implicit operator BetaContentBlockParam(BetaTextBlockParam value) => new(value);

    public static implicit operator BetaContentBlockParam(BetaImageBlockParam value) => new(value);

    public static implicit operator BetaContentBlockParam(BetaRequestDocumentBlock value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaSearchResultBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaThinkingBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaRedactedThinkingBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaToolUseBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaToolResultBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaServerToolUseBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(
        BetaWebSearchToolResultBlockParam value
    ) => new(value);

    public static implicit operator BetaContentBlockParam(BetaWebFetchToolResultBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaAdvisorToolResultBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(
        BetaCodeExecutionToolResultBlockParam value
    ) => new(value);

    public static implicit operator BetaContentBlockParam(
        BetaBashCodeExecutionToolResultBlockParam value
    ) => new(value);

    public static implicit operator BetaContentBlockParam(
        BetaTextEditorCodeExecutionToolResultBlockParam value
    ) => new(value);

    public static implicit operator BetaContentBlockParam(
        BetaToolSearchToolResultBlockParam value
    ) => new(value);

    public static implicit operator BetaContentBlockParam(BetaMcpToolUseBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(
        BetaRequestMcpToolResultBlockParam value
    ) => new(value);

    public static implicit operator BetaContentBlockParam(BetaContainerUploadBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaCompactionBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaRequestToolAdditionBlock value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaRequestToolRemovalBlock value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaMcpToolListingBlockParam value) =>
        new(value);

    public static implicit operator BetaContentBlockParam(BetaFallbackBlockParam value) =>
        new(value);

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
                "Data did not match any variant of BetaContentBlockParam"
            );
        }
        this.Switch(
            (text) => text.Validate(),
            (image) => image.Validate(),
            (requestDocumentBlock) => requestDocumentBlock.Validate(),
            (searchResult) => searchResult.Validate(),
            (thinking) => thinking.Validate(),
            (redactedThinking) => redactedThinking.Validate(),
            (toolUse) => toolUse.Validate(),
            (toolResult) => toolResult.Validate(),
            (serverToolUse) => serverToolUse.Validate(),
            (webSearchToolResult) => webSearchToolResult.Validate(),
            (webFetchToolResult) => webFetchToolResult.Validate(),
            (advisorToolResult) => advisorToolResult.Validate(),
            (codeExecutionToolResult) => codeExecutionToolResult.Validate(),
            (bashCodeExecutionToolResult) => bashCodeExecutionToolResult.Validate(),
            (textEditorCodeExecutionToolResult) => textEditorCodeExecutionToolResult.Validate(),
            (toolSearchToolResult) => toolSearchToolResult.Validate(),
            (mcpToolUse) => mcpToolUse.Validate(),
            (requestMcpToolResult) => requestMcpToolResult.Validate(),
            (containerUpload) => containerUpload.Validate(),
            (compaction) => compaction.Validate(),
            (requestToolAdditionBlock) => requestToolAdditionBlock.Validate(),
            (requestToolRemovalBlock) => requestToolRemovalBlock.Validate(),
            (mcpToolListing) => mcpToolListing.Validate(),
            (fallback) => fallback.Validate()
        );
    }

    public virtual bool Equals(BetaContentBlockParam? other) =>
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
            BetaTextBlockParam _ => 0,
            BetaImageBlockParam _ => 1,
            BetaRequestDocumentBlock _ => 2,
            BetaSearchResultBlockParam _ => 3,
            BetaThinkingBlockParam _ => 4,
            BetaRedactedThinkingBlockParam _ => 5,
            BetaToolUseBlockParam _ => 6,
            BetaToolResultBlockParam _ => 7,
            BetaServerToolUseBlockParam _ => 8,
            BetaWebSearchToolResultBlockParam _ => 9,
            BetaWebFetchToolResultBlockParam _ => 10,
            BetaAdvisorToolResultBlockParam _ => 11,
            BetaCodeExecutionToolResultBlockParam _ => 12,
            BetaBashCodeExecutionToolResultBlockParam _ => 13,
            BetaTextEditorCodeExecutionToolResultBlockParam _ => 14,
            BetaToolSearchToolResultBlockParam _ => 15,
            BetaMcpToolUseBlockParam _ => 16,
            BetaRequestMcpToolResultBlockParam _ => 17,
            BetaContainerUploadBlockParam _ => 18,
            BetaCompactionBlockParam _ => 19,
            BetaRequestToolAdditionBlock _ => 20,
            BetaRequestToolRemovalBlock _ => 21,
            BetaMcpToolListingBlockParam _ => 22,
            BetaFallbackBlockParam _ => 23,
            _ => -1,
        };
    }
}

sealed class BetaContentBlockParamConverter : JsonConverter<BetaContentBlockParam>
{
    public override BetaContentBlockParam? Read(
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
                    var deserialized = JsonSerializer.Deserialize<BetaTextBlockParam>(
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
            case "image":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaImageBlockParam>(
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
            case "document":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaRequestDocumentBlock>(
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
            case "search_result":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaSearchResultBlockParam>(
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
            case "thinking":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaThinkingBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaRedactedThinkingBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaToolUseBlockParam>(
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
            case "tool_result":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaToolResultBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaServerToolUseBlockParam>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaWebSearchToolResultBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaWebFetchToolResultBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaAdvisorToolResultBlockParam>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCodeExecutionToolResultBlockParam>(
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
                        JsonSerializer.Deserialize<BetaBashCodeExecutionToolResultBlockParam>(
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
                        JsonSerializer.Deserialize<BetaTextEditorCodeExecutionToolResultBlockParam>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaToolSearchToolResultBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaMcpToolUseBlockParam>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRequestMcpToolResultBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaContainerUploadBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaCompactionBlockParam>(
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
            case "tool_addition":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaRequestToolAdditionBlock>(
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
            case "tool_removal":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaRequestToolRemovalBlock>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaMcpToolListingBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaFallbackBlockParam>(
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
                return new BetaContentBlockParam(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaContentBlockParam value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaContentBlockParamTypeConverter))]
public enum BetaContentBlockParamType
{
    Text = 0,
    Image = 1,
    Document = 2,
    SearchResult = 3,
    Thinking = 4,
    RedactedThinking = 5,
    ToolUse = 6,
    ToolResult = 7,
    ServerToolUse = 8,
    WebSearchToolResult = 9,
    WebFetchToolResult = 10,
    AdvisorToolResult = 11,
    CodeExecutionToolResult = 12,
    BashCodeExecutionToolResult = 13,
    TextEditorCodeExecutionToolResult = 14,
    ToolSearchToolResult = 15,
    McpToolUse = 16,
    McpToolResult = 17,
    ContainerUpload = 18,
    Compaction = 19,
    ToolAddition = 20,
    ToolRemoval = 21,
    McpToolListing = 22,
    Fallback = 23,
}

sealed class BetaContentBlockParamTypeConverter : JsonConverter<BetaContentBlockParamType>
{
    public override BetaContentBlockParamType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text" => BetaContentBlockParamType.Text,
            "image" => BetaContentBlockParamType.Image,
            "document" => BetaContentBlockParamType.Document,
            "search_result" => BetaContentBlockParamType.SearchResult,
            "thinking" => BetaContentBlockParamType.Thinking,
            "redacted_thinking" => BetaContentBlockParamType.RedactedThinking,
            "tool_use" => BetaContentBlockParamType.ToolUse,
            "tool_result" => BetaContentBlockParamType.ToolResult,
            "server_tool_use" => BetaContentBlockParamType.ServerToolUse,
            "web_search_tool_result" => BetaContentBlockParamType.WebSearchToolResult,
            "web_fetch_tool_result" => BetaContentBlockParamType.WebFetchToolResult,
            "advisor_tool_result" => BetaContentBlockParamType.AdvisorToolResult,
            "code_execution_tool_result" => BetaContentBlockParamType.CodeExecutionToolResult,
            "bash_code_execution_tool_result" =>
                BetaContentBlockParamType.BashCodeExecutionToolResult,
            "text_editor_code_execution_tool_result" =>
                BetaContentBlockParamType.TextEditorCodeExecutionToolResult,
            "tool_search_tool_result" => BetaContentBlockParamType.ToolSearchToolResult,
            "mcp_tool_use" => BetaContentBlockParamType.McpToolUse,
            "mcp_tool_result" => BetaContentBlockParamType.McpToolResult,
            "container_upload" => BetaContentBlockParamType.ContainerUpload,
            "compaction" => BetaContentBlockParamType.Compaction,
            "tool_addition" => BetaContentBlockParamType.ToolAddition,
            "tool_removal" => BetaContentBlockParamType.ToolRemoval,
            "mcp_tool_listing" => BetaContentBlockParamType.McpToolListing,
            "fallback" => BetaContentBlockParamType.Fallback,
            _ => (BetaContentBlockParamType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaContentBlockParamType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaContentBlockParamType.Text => "text",
                BetaContentBlockParamType.Image => "image",
                BetaContentBlockParamType.Document => "document",
                BetaContentBlockParamType.SearchResult => "search_result",
                BetaContentBlockParamType.Thinking => "thinking",
                BetaContentBlockParamType.RedactedThinking => "redacted_thinking",
                BetaContentBlockParamType.ToolUse => "tool_use",
                BetaContentBlockParamType.ToolResult => "tool_result",
                BetaContentBlockParamType.ServerToolUse => "server_tool_use",
                BetaContentBlockParamType.WebSearchToolResult => "web_search_tool_result",
                BetaContentBlockParamType.WebFetchToolResult => "web_fetch_tool_result",
                BetaContentBlockParamType.AdvisorToolResult => "advisor_tool_result",
                BetaContentBlockParamType.CodeExecutionToolResult => "code_execution_tool_result",
                BetaContentBlockParamType.BashCodeExecutionToolResult =>
                    "bash_code_execution_tool_result",
                BetaContentBlockParamType.TextEditorCodeExecutionToolResult =>
                    "text_editor_code_execution_tool_result",
                BetaContentBlockParamType.ToolSearchToolResult => "tool_search_tool_result",
                BetaContentBlockParamType.McpToolUse => "mcp_tool_use",
                BetaContentBlockParamType.McpToolResult => "mcp_tool_result",
                BetaContentBlockParamType.ContainerUpload => "container_upload",
                BetaContentBlockParamType.Compaction => "compaction",
                BetaContentBlockParamType.ToolAddition => "tool_addition",
                BetaContentBlockParamType.ToolRemoval => "tool_removal",
                BetaContentBlockParamType.McpToolListing => "mcp_tool_listing",
                BetaContentBlockParamType.Fallback => "fallback",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
