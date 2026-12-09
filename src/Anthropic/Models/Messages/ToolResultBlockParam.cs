using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Messages;

[JsonConverter(typeof(JsonModelConverter<ToolResultBlockParam, ToolResultBlockParamFromRaw>))]
public sealed record class ToolResultBlockParam : JsonModel
{
    public required string ToolUseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("tool_use_id");
        }
        init { this._rawData.Set("tool_use_id", value); }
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

    /// <summary>
    /// Create a cache control breakpoint at this content block.
    /// </summary>
    public CacheControlEphemeral? CacheControl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CacheControlEphemeral>("cache_control");
        }
        init { this._rawData.Set("cache_control", value); }
    }

    public ToolResultBlockParamContent? Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ToolResultBlockParamContent>("content");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("content");
                return;
            }

            this._rawData.Set("content", value);
        }
    }

    public bool? IsError
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("is_error");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("is_error");
                return;
            }

            this._rawData.Set("is_error", value);
        }
    }

    /// <summary>
    /// The state of the tool call after this result. `running` keeps the call open,
    /// so that later `user` messages can send more results for it. `running` works
    /// only for a call to a custom tool that the request defines, and only when
    /// the model made that call directly, not from code execution. The request must
    /// then declare the `wait_20261101` tool. `completed` and `failed` end the call,
    /// and `failed` means the same as `is_error: true`. `status` and `is_error` cannot
    /// be sent together. Without `status`, the call ends as `failed` if `is_error`
    /// is true, and as `completed` otherwise.
    /// </summary>
    public ApiEnum<string, ToolResultBlockParamStatus>? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ToolResultBlockParamStatus>>(
                "status"
            );
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("status");
                return;
            }

            this._rawData.Set("status", value);
        }
    }

    /// <summary>
    /// For a toolset member tool_result, the toolset family of the paired tool_use.
    /// </summary>
    public string? ToolsetName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("toolset_name");
        }
        init { this._rawData.Set("toolset_name", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ToolUseID;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("tool_result")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        this.CacheControl?.Validate();
        this.Content?.Validate();
        _ = this.IsError;
        this.Status?.Validate();
        _ = this.ToolsetName;
    }

    public ToolResultBlockParam()
    {
        this.Type = JsonSerializer.SerializeToElement("tool_result");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ToolResultBlockParam(ToolResultBlockParam toolResultBlockParam)
        : base(toolResultBlockParam) { }
#pragma warning restore CS8618

    public ToolResultBlockParam(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("tool_result");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ToolResultBlockParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ToolResultBlockParamFromRaw.FromRawUnchecked"/>
    public static ToolResultBlockParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ToolResultBlockParam(string toolUseID)
        : this()
    {
        this.ToolUseID = toolUseID;
    }
}

class ToolResultBlockParamFromRaw : IFromRawJson<ToolResultBlockParam>
{
    /// <inheritdoc/>
    public ToolResultBlockParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ToolResultBlockParam.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ToolResultBlockParamContentConverter))]
public record class ToolResultBlockParamContent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ToolResultBlockParamContent(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ToolResultBlockParamContent(IReadOnlyList<Block> value, JsonElement? element = null)
    {
        this.Value = ImmutableArray.ToImmutableArray(value);
        this._element = element;
    }

    public ToolResultBlockParamContent(JsonElement element)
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
    /// type <see cref="List{T}"/> where <c>T</c> is a <c>Block</c>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBlocks(out var value)) {
    ///     // `value` is of type `IReadOnlyList&lt;Block&gt;`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBlocks([NotNullWhen(true)] out IReadOnlyList<Block>? value)
    {
        value = this.Value as IReadOnlyList<Block>;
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
    ///     (IReadOnlyList&lt;Block&gt; value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<string> @string, System::Action<IReadOnlyList<Block>> blocks)
    {
        switch (this.Value)
        {
            case string value:
                @string(value);
                break;
            case IReadOnlyList<Block> value:
                blocks(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of ToolResultBlockParamContent"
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
    ///     (IReadOnlyList&lt;Block&gt; value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<string, T> @string, System::Func<IReadOnlyList<Block>, T> blocks)
    {
        return this.Value switch
        {
            string value => @string(value),
            IReadOnlyList<Block> value => blocks(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of ToolResultBlockParamContent"
            ),
        };
    }

    public static implicit operator ToolResultBlockParamContent(string value) => new(value);

    public static implicit operator ToolResultBlockParamContent(List<Block> value) =>
        new((IReadOnlyList<Block>)value);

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
                "Data did not match any variant of ToolResultBlockParamContent"
            );
        }
        this.Switch(
            (_) => { },
            (blocks) =>
            {
                foreach (var item in blocks)
                {
                    item.Validate();
                }
            }
        );
    }

    public virtual bool Equals(ToolResultBlockParamContent? other) =>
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
            IReadOnlyList<Block> _ => 1,
            _ => -1,
        };
    }
}

sealed class ToolResultBlockParamContentConverter : JsonConverter<ToolResultBlockParamContent>
{
    public override ToolResultBlockParamContent? Read(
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
            var deserialized = JsonSerializer.Deserialize<List<Block>>(element, options);
            if (deserialized != null)
            {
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
        ToolResultBlockParamContent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BlockConverter))]
public record class Block : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BlockType> Type
    {
        get
        {
            return this.Value switch
            {
                TextBlockParam _ => BlockType.Text,
                ImageBlockParam _ => BlockType.Image,
                SearchResultBlockParam _ => BlockType.SearchResult,
                DocumentBlockParam _ => BlockType.Document,
                ToolReferenceBlockParam _ => BlockType.ToolReference,
                BrowserStateBlockParam _ => BlockType.BrowserState,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, BlockType>>(
                    this.Json,
                    "type"
                ),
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
                SearchResultBlockParam x => x.CacheControl,
                DocumentBlockParam x => x.CacheControl,
                ToolReferenceBlockParam x => x.CacheControl,
                BrowserStateBlockParam x => x.CacheControl,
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
                SearchResultBlockParam x => x.Title,
                DocumentBlockParam x => x.Title,
                ToolReferenceBlockParam _ => null,
                BrowserStateBlockParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "title"),
            };
        }
    }

    public Block(TextBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Block(ImageBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Block(SearchResultBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Block(DocumentBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Block(ToolReferenceBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Block(BrowserStateBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Block(JsonElement element)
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
    /// if (instance.TryPickTextBlockParam(out var value)) {
    ///     // `value` is of type `TextBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTextBlockParam([NotNullWhen(true)] out TextBlockParam? value)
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
    /// if (instance.TryPickImageBlockParam(out var value)) {
    ///     // `value` is of type `ImageBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickImageBlockParam([NotNullWhen(true)] out ImageBlockParam? value)
    {
        value = this.Value as ImageBlockParam;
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
    /// if (instance.TryPickSearchResultBlockParam(out var value)) {
    ///     // `value` is of type `SearchResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSearchResultBlockParam([NotNullWhen(true)] out SearchResultBlockParam? value)
    {
        value = this.Value as SearchResultBlockParam;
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
    /// if (instance.TryPickDocumentBlockParam(out var value)) {
    ///     // `value` is of type `DocumentBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDocumentBlockParam([NotNullWhen(true)] out DocumentBlockParam? value)
    {
        value = this.Value as DocumentBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolReferenceBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolReferenceBlockParam(out var value)) {
    ///     // `value` is of type `ToolReferenceBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolReferenceBlockParam(
        [NotNullWhen(true)] out ToolReferenceBlockParam? value
    )
    {
        value = this.Value as ToolReferenceBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BrowserStateBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBrowserStateBlockParam(out var value)) {
    ///     // `value` is of type `BrowserStateBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBrowserStateBlockParam([NotNullWhen(true)] out BrowserStateBlockParam? value)
    {
        value = this.Value as BrowserStateBlockParam;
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
    ///     (SearchResultBlockParam value) =&gt; {...},
    ///     (DocumentBlockParam value) =&gt; {...},
    ///     (ToolReferenceBlockParam value) =&gt; {...},
    ///     (BrowserStateBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<TextBlockParam> textBlockParam,
        System::Action<ImageBlockParam> imageBlockParam,
        System::Action<SearchResultBlockParam> searchResultBlockParam,
        System::Action<DocumentBlockParam> documentBlockParam,
        System::Action<ToolReferenceBlockParam> toolReferenceBlockParam,
        System::Action<BrowserStateBlockParam> browserStateBlockParam
    )
    {
        switch (this.Value)
        {
            case TextBlockParam value:
                textBlockParam(value);
                break;
            case ImageBlockParam value:
                imageBlockParam(value);
                break;
            case SearchResultBlockParam value:
                searchResultBlockParam(value);
                break;
            case DocumentBlockParam value:
                documentBlockParam(value);
                break;
            case ToolReferenceBlockParam value:
                toolReferenceBlockParam(value);
                break;
            case BrowserStateBlockParam value:
                browserStateBlockParam(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Block");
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
    ///     (SearchResultBlockParam value) =&gt; {...},
    ///     (DocumentBlockParam value) =&gt; {...},
    ///     (ToolReferenceBlockParam value) =&gt; {...},
    ///     (BrowserStateBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<TextBlockParam, T> textBlockParam,
        System::Func<ImageBlockParam, T> imageBlockParam,
        System::Func<SearchResultBlockParam, T> searchResultBlockParam,
        System::Func<DocumentBlockParam, T> documentBlockParam,
        System::Func<ToolReferenceBlockParam, T> toolReferenceBlockParam,
        System::Func<BrowserStateBlockParam, T> browserStateBlockParam
    )
    {
        return this.Value switch
        {
            TextBlockParam value => textBlockParam(value),
            ImageBlockParam value => imageBlockParam(value),
            SearchResultBlockParam value => searchResultBlockParam(value),
            DocumentBlockParam value => documentBlockParam(value),
            ToolReferenceBlockParam value => toolReferenceBlockParam(value),
            BrowserStateBlockParam value => browserStateBlockParam(value),
            _ => throw new AnthropicInvalidDataException("Data did not match any variant of Block"),
        };
    }

    public static implicit operator Block(TextBlockParam value) => new(value);

    public static implicit operator Block(ImageBlockParam value) => new(value);

    public static implicit operator Block(SearchResultBlockParam value) => new(value);

    public static implicit operator Block(DocumentBlockParam value) => new(value);

    public static implicit operator Block(ToolReferenceBlockParam value) => new(value);

    public static implicit operator Block(BrowserStateBlockParam value) => new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of Block");
        }
        this.Switch(
            (textBlockParam) => textBlockParam.Validate(),
            (imageBlockParam) => imageBlockParam.Validate(),
            (searchResultBlockParam) => searchResultBlockParam.Validate(),
            (documentBlockParam) => documentBlockParam.Validate(),
            (toolReferenceBlockParam) => toolReferenceBlockParam.Validate(),
            (browserStateBlockParam) => browserStateBlockParam.Validate()
        );
    }

    public virtual bool Equals(Block? other) =>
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
            SearchResultBlockParam _ => 2,
            DocumentBlockParam _ => 3,
            ToolReferenceBlockParam _ => 4,
            BrowserStateBlockParam _ => 5,
            _ => -1,
        };
    }
}

sealed class BlockConverter : JsonConverter<Block>
{
    public override Block? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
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
            case "tool_reference":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ToolReferenceBlockParam>(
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
            case "browser_state":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BrowserStateBlockParam>(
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
                return new Block(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Block value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BlockTypeConverter))]
public enum BlockType
{
    Text = 0,
    Image = 1,
    SearchResult = 2,
    Document = 3,
    ToolReference = 4,
    BrowserState = 5,
}

sealed class BlockTypeConverter : JsonConverter<BlockType>
{
    public override BlockType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text" => BlockType.Text,
            "image" => BlockType.Image,
            "search_result" => BlockType.SearchResult,
            "document" => BlockType.Document,
            "tool_reference" => BlockType.ToolReference,
            "browser_state" => BlockType.BrowserState,
            _ => (BlockType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BlockType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BlockType.Text => "text",
                BlockType.Image => "image",
                BlockType.SearchResult => "search_result",
                BlockType.Document => "document",
                BlockType.ToolReference => "tool_reference",
                BlockType.BrowserState => "browser_state",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The state of the tool call after this result. `running` keeps the call open,
/// so that later `user` messages can send more results for it. `running` works only
/// for a call to a custom tool that the request defines, and only when the model
/// made that call directly, not from code execution. The request must then declare
/// the `wait_20261101` tool. `completed` and `failed` end the call, and `failed`
/// means the same as `is_error: true`. `status` and `is_error` cannot be sent together.
/// Without `status`, the call ends as `failed` if `is_error` is true, and as `completed` otherwise.
/// </summary>
[JsonConverter(typeof(ToolResultBlockParamStatusConverter))]
public enum ToolResultBlockParamStatus
{
    Running = 1021872976,
    Completed = 944373460,
    Failed = 434644459,
}

sealed class ToolResultBlockParamStatusConverter : JsonConverter<ToolResultBlockParamStatus>
{
    public override ToolResultBlockParamStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "running" => ToolResultBlockParamStatus.Running,
            "completed" => ToolResultBlockParamStatus.Completed,
            "failed" => ToolResultBlockParamStatus.Failed,
            _ => (ToolResultBlockParamStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ToolResultBlockParamStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ToolResultBlockParamStatus.Running => "running",
                ToolResultBlockParamStatus.Completed => "completed",
                ToolResultBlockParamStatus.Failed => "failed",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
