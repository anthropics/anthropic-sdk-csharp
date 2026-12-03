using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Messages;

[JsonConverter(typeof(ContentBlockParamConverter))]
public record class ContentBlockParam : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, ContentBlockParamType> Type
    {
        get
        {
            return this.Value switch
            {
                TextBlockParam _ => ContentBlockParamType.Text,
                ImageBlockParam _ => ContentBlockParamType.Image,
                DocumentBlockParam _ => ContentBlockParamType.Document,
                SearchResultBlockParam _ => ContentBlockParamType.SearchResult,
                ThinkingBlockParam _ => ContentBlockParamType.Thinking,
                RedactedThinkingBlockParam _ => ContentBlockParamType.RedactedThinking,
                ToolUseBlockParam _ => ContentBlockParamType.ToolUse,
                ToolResultBlockParam _ => ContentBlockParamType.ToolResult,
                ServerToolUseBlockParam _ => ContentBlockParamType.ServerToolUse,
                WebSearchToolResultBlockParam _ => ContentBlockParamType.WebSearchToolResult,
                WebFetchToolResultBlockParam _ => ContentBlockParamType.WebFetchToolResult,
                CodeExecutionToolResultBlockParam _ =>
                    ContentBlockParamType.CodeExecutionToolResult,
                BashCodeExecutionToolResultBlockParam _ =>
                    ContentBlockParamType.BashCodeExecutionToolResult,
                TextEditorCodeExecutionToolResultBlockParam _ =>
                    ContentBlockParamType.TextEditorCodeExecutionToolResult,
                ToolSearchToolResultBlockParam _ => ContentBlockParamType.ToolSearchToolResult,
                ContainerUploadBlockParam _ => ContentBlockParamType.ContainerUpload,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, ContentBlockParamType>
                >(this.Json, "type"),
            };
        }
    }

    public CacheControlEphemeral? CacheControl
    {
        get
        {
            return this.Value switch
            {
                TextBlockParam x => x.CacheControl,
                ImageBlockParam x => x.CacheControl,
                DocumentBlockParam x => x.CacheControl,
                SearchResultBlockParam x => x.CacheControl,
                ThinkingBlockParam _ => null,
                RedactedThinkingBlockParam _ => null,
                ToolUseBlockParam x => x.CacheControl,
                ToolResultBlockParam x => x.CacheControl,
                ServerToolUseBlockParam x => x.CacheControl,
                WebSearchToolResultBlockParam x => x.CacheControl,
                WebFetchToolResultBlockParam x => x.CacheControl,
                CodeExecutionToolResultBlockParam x => x.CacheControl,
                BashCodeExecutionToolResultBlockParam x => x.CacheControl,
                TextEditorCodeExecutionToolResultBlockParam x => x.CacheControl,
                ToolSearchToolResultBlockParam x => x.CacheControl,
                ContainerUploadBlockParam x => x.CacheControl,
                _ => WrappedJsonSerializer.GetNullableClassProperty<CacheControlEphemeral>(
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
                TextBlockParam _ => null,
                ImageBlockParam _ => null,
                DocumentBlockParam x => x.Title,
                SearchResultBlockParam x => x.Title,
                ThinkingBlockParam _ => null,
                RedactedThinkingBlockParam _ => null,
                ToolUseBlockParam _ => null,
                ToolResultBlockParam _ => null,
                ServerToolUseBlockParam _ => null,
                WebSearchToolResultBlockParam _ => null,
                WebFetchToolResultBlockParam _ => null,
                CodeExecutionToolResultBlockParam _ => null,
                BashCodeExecutionToolResultBlockParam _ => null,
                TextEditorCodeExecutionToolResultBlockParam _ => null,
                ToolSearchToolResultBlockParam _ => null,
                ContainerUploadBlockParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "title"),
            };
        }
    }

    public string? ID
    {
        get
        {
            return this.Value switch
            {
                TextBlockParam _ => null,
                ImageBlockParam _ => null,
                DocumentBlockParam _ => null,
                SearchResultBlockParam _ => null,
                ThinkingBlockParam _ => null,
                RedactedThinkingBlockParam _ => null,
                ToolUseBlockParam x => x.ID,
                ToolResultBlockParam _ => null,
                ServerToolUseBlockParam x => x.ID,
                WebSearchToolResultBlockParam _ => null,
                WebFetchToolResultBlockParam _ => null,
                CodeExecutionToolResultBlockParam _ => null,
                BashCodeExecutionToolResultBlockParam _ => null,
                TextEditorCodeExecutionToolResultBlockParam _ => null,
                ToolSearchToolResultBlockParam _ => null,
                ContainerUploadBlockParam _ => null,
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
                TextBlockParam _ => null,
                ImageBlockParam _ => null,
                DocumentBlockParam _ => null,
                SearchResultBlockParam _ => null,
                ThinkingBlockParam _ => null,
                RedactedThinkingBlockParam _ => null,
                ToolUseBlockParam x => x.ToolsetName,
                ToolResultBlockParam x => x.ToolsetName,
                ServerToolUseBlockParam _ => null,
                WebSearchToolResultBlockParam _ => null,
                WebFetchToolResultBlockParam _ => null,
                CodeExecutionToolResultBlockParam _ => null,
                BashCodeExecutionToolResultBlockParam _ => null,
                TextEditorCodeExecutionToolResultBlockParam _ => null,
                ToolSearchToolResultBlockParam _ => null,
                ContainerUploadBlockParam _ => null,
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
                TextBlockParam _ => null,
                ImageBlockParam _ => null,
                DocumentBlockParam _ => null,
                SearchResultBlockParam _ => null,
                ThinkingBlockParam _ => null,
                RedactedThinkingBlockParam _ => null,
                ToolUseBlockParam _ => null,
                ToolResultBlockParam x => x.ToolUseID,
                ServerToolUseBlockParam _ => null,
                WebSearchToolResultBlockParam x => x.ToolUseID,
                WebFetchToolResultBlockParam x => x.ToolUseID,
                CodeExecutionToolResultBlockParam x => x.ToolUseID,
                BashCodeExecutionToolResultBlockParam x => x.ToolUseID,
                TextEditorCodeExecutionToolResultBlockParam x => x.ToolUseID,
                ToolSearchToolResultBlockParam x => x.ToolUseID,
                ContainerUploadBlockParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "tool_use_id"
                ),
            };
        }
    }

    public ContentBlockParam(TextBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(ImageBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(DocumentBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(SearchResultBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(ThinkingBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(RedactedThinkingBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(ToolUseBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(ToolResultBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(ServerToolUseBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(WebSearchToolResultBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(WebFetchToolResultBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(CodeExecutionToolResultBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(
        BashCodeExecutionToolResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(
        TextEditorCodeExecutionToolResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(ToolSearchToolResultBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(ContainerUploadBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ContentBlockParam(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TextBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickText(out var value)) {
    ///     // `value` is of type `TextBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickText([NotNullWhen(true)] out TextBlockParam? value)
    {
        value = this.Value as TextBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ImageBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickImage(out var value)) {
    ///     // `value` is of type `ImageBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickImage([NotNullWhen(true)] out ImageBlockParam? value)
    {
        value = this.Value as ImageBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DocumentBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDocument(out var value)) {
    ///     // `value` is of type `DocumentBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDocument([NotNullWhen(true)] out DocumentBlockParam? value)
    {
        value = this.Value as DocumentBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SearchResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSearchResult(out var value)) {
    ///     // `value` is of type `SearchResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSearchResult([NotNullWhen(true)] out SearchResultBlockParam? value)
    {
        value = this.Value as SearchResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ThinkingBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickThinking(out var value)) {
    ///     // `value` is of type `ThinkingBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickThinking([NotNullWhen(true)] out ThinkingBlockParam? value)
    {
        value = this.Value as ThinkingBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RedactedThinkingBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRedactedThinking(out var value)) {
    ///     // `value` is of type `RedactedThinkingBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRedactedThinking([NotNullWhen(true)] out RedactedThinkingBlockParam? value)
    {
        value = this.Value as RedactedThinkingBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolUseBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolUse(out var value)) {
    ///     // `value` is of type `ToolUseBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolUse([NotNullWhen(true)] out ToolUseBlockParam? value)
    {
        value = this.Value as ToolUseBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolResult(out var value)) {
    ///     // `value` is of type `ToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolResult([NotNullWhen(true)] out ToolResultBlockParam? value)
    {
        value = this.Value as ToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ServerToolUseBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickServerToolUse(out var value)) {
    ///     // `value` is of type `ServerToolUseBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickServerToolUse([NotNullWhen(true)] out ServerToolUseBlockParam? value)
    {
        value = this.Value as ServerToolUseBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WebSearchToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebSearchToolResult(out var value)) {
    ///     // `value` is of type `WebSearchToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebSearchToolResult(
        [NotNullWhen(true)] out WebSearchToolResultBlockParam? value
    )
    {
        value = this.Value as WebSearchToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WebFetchToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebFetchToolResult(out var value)) {
    ///     // `value` is of type `WebFetchToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebFetchToolResult(
        [NotNullWhen(true)] out WebFetchToolResultBlockParam? value
    )
    {
        value = this.Value as WebFetchToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CodeExecutionToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `CodeExecutionToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCodeExecutionToolResult(
        [NotNullWhen(true)] out CodeExecutionToolResultBlockParam? value
    )
    {
        value = this.Value as CodeExecutionToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BashCodeExecutionToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBashCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `BashCodeExecutionToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBashCodeExecutionToolResult(
        [NotNullWhen(true)] out BashCodeExecutionToolResultBlockParam? value
    )
    {
        value = this.Value as BashCodeExecutionToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TextEditorCodeExecutionToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTextEditorCodeExecutionToolResult(out var value)) {
    ///     // `value` is of type `TextEditorCodeExecutionToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTextEditorCodeExecutionToolResult(
        [NotNullWhen(true)] out TextEditorCodeExecutionToolResultBlockParam? value
    )
    {
        value = this.Value as TextEditorCodeExecutionToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolSearchToolResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolSearchToolResult(out var value)) {
    ///     // `value` is of type `ToolSearchToolResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolSearchToolResult(
        [NotNullWhen(true)] out ToolSearchToolResultBlockParam? value
    )
    {
        value = this.Value as ToolSearchToolResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ContainerUploadBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickContainerUpload(out var value)) {
    ///     // `value` is of type `ContainerUploadBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickContainerUpload([NotNullWhen(true)] out ContainerUploadBlockParam? value)
    {
        value = this.Value as ContainerUploadBlockParam;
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
    ///     (TextBlockParam value) =&gt; {...},
    ///     (ImageBlockParam value) =&gt; {...},
    ///     (DocumentBlockParam value) =&gt; {...},
    ///     (SearchResultBlockParam value) =&gt; {...},
    ///     (ThinkingBlockParam value) =&gt; {...},
    ///     (RedactedThinkingBlockParam value) =&gt; {...},
    ///     (ToolUseBlockParam value) =&gt; {...},
    ///     (ToolResultBlockParam value) =&gt; {...},
    ///     (ServerToolUseBlockParam value) =&gt; {...},
    ///     (WebSearchToolResultBlockParam value) =&gt; {...},
    ///     (WebFetchToolResultBlockParam value) =&gt; {...},
    ///     (CodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (BashCodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (TextEditorCodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (ToolSearchToolResultBlockParam value) =&gt; {...},
    ///     (ContainerUploadBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<TextBlockParam> text,
        System::Action<ImageBlockParam> image,
        System::Action<DocumentBlockParam> document,
        System::Action<SearchResultBlockParam> searchResult,
        System::Action<ThinkingBlockParam> thinking,
        System::Action<RedactedThinkingBlockParam> redactedThinking,
        System::Action<ToolUseBlockParam> toolUse,
        System::Action<ToolResultBlockParam> toolResult,
        System::Action<ServerToolUseBlockParam> serverToolUse,
        System::Action<WebSearchToolResultBlockParam> webSearchToolResult,
        System::Action<WebFetchToolResultBlockParam> webFetchToolResult,
        System::Action<CodeExecutionToolResultBlockParam> codeExecutionToolResult,
        System::Action<BashCodeExecutionToolResultBlockParam> bashCodeExecutionToolResult,
        System::Action<TextEditorCodeExecutionToolResultBlockParam> textEditorCodeExecutionToolResult,
        System::Action<ToolSearchToolResultBlockParam> toolSearchToolResult,
        System::Action<ContainerUploadBlockParam> containerUpload
    )
    {
        switch (this.Value)
        {
            case TextBlockParam value:
                text(value);
                break;
            case ImageBlockParam value:
                image(value);
                break;
            case DocumentBlockParam value:
                document(value);
                break;
            case SearchResultBlockParam value:
                searchResult(value);
                break;
            case ThinkingBlockParam value:
                thinking(value);
                break;
            case RedactedThinkingBlockParam value:
                redactedThinking(value);
                break;
            case ToolUseBlockParam value:
                toolUse(value);
                break;
            case ToolResultBlockParam value:
                toolResult(value);
                break;
            case ServerToolUseBlockParam value:
                serverToolUse(value);
                break;
            case WebSearchToolResultBlockParam value:
                webSearchToolResult(value);
                break;
            case WebFetchToolResultBlockParam value:
                webFetchToolResult(value);
                break;
            case CodeExecutionToolResultBlockParam value:
                codeExecutionToolResult(value);
                break;
            case BashCodeExecutionToolResultBlockParam value:
                bashCodeExecutionToolResult(value);
                break;
            case TextEditorCodeExecutionToolResultBlockParam value:
                textEditorCodeExecutionToolResult(value);
                break;
            case ToolSearchToolResultBlockParam value:
                toolSearchToolResult(value);
                break;
            case ContainerUploadBlockParam value:
                containerUpload(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of ContentBlockParam"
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
    ///     (TextBlockParam value) =&gt; {...},
    ///     (ImageBlockParam value) =&gt; {...},
    ///     (DocumentBlockParam value) =&gt; {...},
    ///     (SearchResultBlockParam value) =&gt; {...},
    ///     (ThinkingBlockParam value) =&gt; {...},
    ///     (RedactedThinkingBlockParam value) =&gt; {...},
    ///     (ToolUseBlockParam value) =&gt; {...},
    ///     (ToolResultBlockParam value) =&gt; {...},
    ///     (ServerToolUseBlockParam value) =&gt; {...},
    ///     (WebSearchToolResultBlockParam value) =&gt; {...},
    ///     (WebFetchToolResultBlockParam value) =&gt; {...},
    ///     (CodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (BashCodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (TextEditorCodeExecutionToolResultBlockParam value) =&gt; {...},
    ///     (ToolSearchToolResultBlockParam value) =&gt; {...},
    ///     (ContainerUploadBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<TextBlockParam, T> text,
        System::Func<ImageBlockParam, T> image,
        System::Func<DocumentBlockParam, T> document,
        System::Func<SearchResultBlockParam, T> searchResult,
        System::Func<ThinkingBlockParam, T> thinking,
        System::Func<RedactedThinkingBlockParam, T> redactedThinking,
        System::Func<ToolUseBlockParam, T> toolUse,
        System::Func<ToolResultBlockParam, T> toolResult,
        System::Func<ServerToolUseBlockParam, T> serverToolUse,
        System::Func<WebSearchToolResultBlockParam, T> webSearchToolResult,
        System::Func<WebFetchToolResultBlockParam, T> webFetchToolResult,
        System::Func<CodeExecutionToolResultBlockParam, T> codeExecutionToolResult,
        System::Func<BashCodeExecutionToolResultBlockParam, T> bashCodeExecutionToolResult,
        System::Func<
            TextEditorCodeExecutionToolResultBlockParam,
            T
        > textEditorCodeExecutionToolResult,
        System::Func<ToolSearchToolResultBlockParam, T> toolSearchToolResult,
        System::Func<ContainerUploadBlockParam, T> containerUpload
    )
    {
        return this.Value switch
        {
            TextBlockParam value => text(value),
            ImageBlockParam value => image(value),
            DocumentBlockParam value => document(value),
            SearchResultBlockParam value => searchResult(value),
            ThinkingBlockParam value => thinking(value),
            RedactedThinkingBlockParam value => redactedThinking(value),
            ToolUseBlockParam value => toolUse(value),
            ToolResultBlockParam value => toolResult(value),
            ServerToolUseBlockParam value => serverToolUse(value),
            WebSearchToolResultBlockParam value => webSearchToolResult(value),
            WebFetchToolResultBlockParam value => webFetchToolResult(value),
            CodeExecutionToolResultBlockParam value => codeExecutionToolResult(value),
            BashCodeExecutionToolResultBlockParam value => bashCodeExecutionToolResult(value),
            TextEditorCodeExecutionToolResultBlockParam value => textEditorCodeExecutionToolResult(
                value
            ),
            ToolSearchToolResultBlockParam value => toolSearchToolResult(value),
            ContainerUploadBlockParam value => containerUpload(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of ContentBlockParam"
            ),
        };
    }

    public static implicit operator ContentBlockParam(TextBlockParam value) => new(value);

    public static implicit operator ContentBlockParam(ImageBlockParam value) => new(value);

    public static implicit operator ContentBlockParam(DocumentBlockParam value) => new(value);

    public static implicit operator ContentBlockParam(SearchResultBlockParam value) => new(value);

    public static implicit operator ContentBlockParam(ThinkingBlockParam value) => new(value);

    public static implicit operator ContentBlockParam(RedactedThinkingBlockParam value) =>
        new(value);

    public static implicit operator ContentBlockParam(ToolUseBlockParam value) => new(value);

    public static implicit operator ContentBlockParam(ToolResultBlockParam value) => new(value);

    public static implicit operator ContentBlockParam(ServerToolUseBlockParam value) => new(value);

    public static implicit operator ContentBlockParam(WebSearchToolResultBlockParam value) =>
        new(value);

    public static implicit operator ContentBlockParam(WebFetchToolResultBlockParam value) =>
        new(value);

    public static implicit operator ContentBlockParam(CodeExecutionToolResultBlockParam value) =>
        new(value);

    public static implicit operator ContentBlockParam(
        BashCodeExecutionToolResultBlockParam value
    ) => new(value);

    public static implicit operator ContentBlockParam(
        TextEditorCodeExecutionToolResultBlockParam value
    ) => new(value);

    public static implicit operator ContentBlockParam(ToolSearchToolResultBlockParam value) =>
        new(value);

    public static implicit operator ContentBlockParam(ContainerUploadBlockParam value) =>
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
                "Data did not match any variant of ContentBlockParam"
            );
        }
        this.Switch(
            (text) => text.Validate(),
            (image) => image.Validate(),
            (document) => document.Validate(),
            (searchResult) => searchResult.Validate(),
            (thinking) => thinking.Validate(),
            (redactedThinking) => redactedThinking.Validate(),
            (toolUse) => toolUse.Validate(),
            (toolResult) => toolResult.Validate(),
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

    public virtual bool Equals(ContentBlockParam? other) =>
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
            TextBlockParam _ => 0,
            ImageBlockParam _ => 1,
            DocumentBlockParam _ => 2,
            SearchResultBlockParam _ => 3,
            ThinkingBlockParam _ => 4,
            RedactedThinkingBlockParam _ => 5,
            ToolUseBlockParam _ => 6,
            ToolResultBlockParam _ => 7,
            ServerToolUseBlockParam _ => 8,
            WebSearchToolResultBlockParam _ => 9,
            WebFetchToolResultBlockParam _ => 10,
            CodeExecutionToolResultBlockParam _ => 11,
            BashCodeExecutionToolResultBlockParam _ => 12,
            TextEditorCodeExecutionToolResultBlockParam _ => 13,
            ToolSearchToolResultBlockParam _ => 14,
            ContainerUploadBlockParam _ => 15,
            _ => -1,
        };
    }
}

sealed class ContentBlockParamConverter : JsonConverter<ContentBlockParam>
{
    public override ContentBlockParam? Read(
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
                    var deserialized = JsonSerializer.Deserialize<TextBlockParam>(element, options);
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
                    var deserialized = JsonSerializer.Deserialize<ImageBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<DocumentBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<SearchResultBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<ThinkingBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<RedactedThinkingBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<ToolUseBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<ToolResultBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<ServerToolUseBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<WebSearchToolResultBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<WebFetchToolResultBlockParam>(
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
                        JsonSerializer.Deserialize<CodeExecutionToolResultBlockParam>(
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
                        JsonSerializer.Deserialize<BashCodeExecutionToolResultBlockParam>(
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
                        JsonSerializer.Deserialize<TextEditorCodeExecutionToolResultBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<ToolSearchToolResultBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<ContainerUploadBlockParam>(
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
                return new ContentBlockParam(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        ContentBlockParam value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(ContentBlockParamTypeConverter))]
public enum ContentBlockParamType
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
    CodeExecutionToolResult = 11,
    BashCodeExecutionToolResult = 12,
    TextEditorCodeExecutionToolResult = 13,
    ToolSearchToolResult = 14,
    ContainerUpload = 15,
}

sealed class ContentBlockParamTypeConverter : JsonConverter<ContentBlockParamType>
{
    public override ContentBlockParamType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text" => ContentBlockParamType.Text,
            "image" => ContentBlockParamType.Image,
            "document" => ContentBlockParamType.Document,
            "search_result" => ContentBlockParamType.SearchResult,
            "thinking" => ContentBlockParamType.Thinking,
            "redacted_thinking" => ContentBlockParamType.RedactedThinking,
            "tool_use" => ContentBlockParamType.ToolUse,
            "tool_result" => ContentBlockParamType.ToolResult,
            "server_tool_use" => ContentBlockParamType.ServerToolUse,
            "web_search_tool_result" => ContentBlockParamType.WebSearchToolResult,
            "web_fetch_tool_result" => ContentBlockParamType.WebFetchToolResult,
            "code_execution_tool_result" => ContentBlockParamType.CodeExecutionToolResult,
            "bash_code_execution_tool_result" => ContentBlockParamType.BashCodeExecutionToolResult,
            "text_editor_code_execution_tool_result" =>
                ContentBlockParamType.TextEditorCodeExecutionToolResult,
            "tool_search_tool_result" => ContentBlockParamType.ToolSearchToolResult,
            "container_upload" => ContentBlockParamType.ContainerUpload,
            _ => (ContentBlockParamType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ContentBlockParamType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ContentBlockParamType.Text => "text",
                ContentBlockParamType.Image => "image",
                ContentBlockParamType.Document => "document",
                ContentBlockParamType.SearchResult => "search_result",
                ContentBlockParamType.Thinking => "thinking",
                ContentBlockParamType.RedactedThinking => "redacted_thinking",
                ContentBlockParamType.ToolUse => "tool_use",
                ContentBlockParamType.ToolResult => "tool_result",
                ContentBlockParamType.ServerToolUse => "server_tool_use",
                ContentBlockParamType.WebSearchToolResult => "web_search_tool_result",
                ContentBlockParamType.WebFetchToolResult => "web_fetch_tool_result",
                ContentBlockParamType.CodeExecutionToolResult => "code_execution_tool_result",
                ContentBlockParamType.BashCodeExecutionToolResult =>
                    "bash_code_execution_tool_result",
                ContentBlockParamType.TextEditorCodeExecutionToolResult =>
                    "text_editor_code_execution_tool_result",
                ContentBlockParamType.ToolSearchToolResult => "tool_search_tool_result",
                ContentBlockParamType.ContainerUpload => "container_upload",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
