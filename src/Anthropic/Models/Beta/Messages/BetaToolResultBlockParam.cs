using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(
    typeof(JsonModelConverter<BetaToolResultBlockParam, BetaToolResultBlockParamFromRaw>)
)]
public sealed record class BetaToolResultBlockParam : JsonModel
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
    public BetaCacheControlEphemeral? CacheControl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaCacheControlEphemeral>("cache_control");
        }
        init { this._rawData.Set("cache_control", value); }
    }

    public BetaToolResultBlockParamContent? Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaToolResultBlockParamContent>("content");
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
    public ApiEnum<string, BetaToolResultBlockParamStatus>? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaToolResultBlockParamStatus>>(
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

    public BetaToolResultBlockParam()
    {
        this.Type = JsonSerializer.SerializeToElement("tool_result");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaToolResultBlockParam(BetaToolResultBlockParam betaToolResultBlockParam)
        : base(betaToolResultBlockParam) { }
#pragma warning restore CS8618

    public BetaToolResultBlockParam(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("tool_result");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaToolResultBlockParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaToolResultBlockParamFromRaw.FromRawUnchecked"/>
    public static BetaToolResultBlockParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaToolResultBlockParam(string toolUseID)
        : this()
    {
        this.ToolUseID = toolUseID;
    }
}

class BetaToolResultBlockParamFromRaw : IFromRawJson<BetaToolResultBlockParam>
{
    /// <inheritdoc/>
    public BetaToolResultBlockParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaToolResultBlockParam.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(BetaToolResultBlockParamContentConverter))]
public record class BetaToolResultBlockParamContent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public BetaToolResultBlockParamContent(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaToolResultBlockParamContent(IReadOnlyList<Block> value, JsonElement? element = null)
    {
        this.Value = ImmutableArray.ToImmutableArray(value);
        this._element = element;
    }

    public BetaToolResultBlockParamContent(JsonElement element)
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
                    "Data did not match any variant of BetaToolResultBlockParamContent"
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
                "Data did not match any variant of BetaToolResultBlockParamContent"
            ),
        };
    }

    public static implicit operator BetaToolResultBlockParamContent(string value) => new(value);

    public static implicit operator BetaToolResultBlockParamContent(List<Block> value) =>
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
                "Data did not match any variant of BetaToolResultBlockParamContent"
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

    public virtual bool Equals(BetaToolResultBlockParamContent? other) =>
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

sealed class BetaToolResultBlockParamContentConverter
    : JsonConverter<BetaToolResultBlockParamContent>
{
    public override BetaToolResultBlockParamContent? Read(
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
        BetaToolResultBlockParamContent value,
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
                BetaTextBlockParam _ => BlockType.Text,
                BetaImageBlockParam _ => BlockType.Image,
                BetaSearchResultBlockParam _ => BlockType.SearchResult,
                BetaRequestDocumentBlock _ => BlockType.Document,
                BetaToolReferenceBlockParam _ => BlockType.ToolReference,
                BetaBrowserStateBlockParam _ => BlockType.BrowserState,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, BlockType>>(
                    this.Json,
                    "type"
                ),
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
                BetaSearchResultBlockParam x => x.CacheControl,
                BetaRequestDocumentBlock x => x.CacheControl,
                BetaToolReferenceBlockParam x => x.CacheControl,
                BetaBrowserStateBlockParam x => x.CacheControl,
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
                BetaSearchResultBlockParam x => x.Title,
                BetaRequestDocumentBlock x => x.Title,
                BetaToolReferenceBlockParam _ => null,
                BetaBrowserStateBlockParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "title"),
            };
        }
    }

    public Block(BetaTextBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Block(BetaImageBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Block(BetaSearchResultBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Block(BetaRequestDocumentBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Block(BetaToolReferenceBlockParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Block(BetaBrowserStateBlockParam value, JsonElement? element = null)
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
    /// type <see cref="BetaTextBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTextBlockParam(out var value)) {
    ///     // `value` is of type `BetaTextBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTextBlockParam([NotNullWhen(true)] out BetaTextBlockParam? value)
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
    /// if (instance.TryPickBetaImageBlockParam(out var value)) {
    ///     // `value` is of type `BetaImageBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaImageBlockParam([NotNullWhen(true)] out BetaImageBlockParam? value)
    {
        value = this.Value as BetaImageBlockParam;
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
    /// if (instance.TryPickBetaSearchResultBlockParam(out var value)) {
    ///     // `value` is of type `BetaSearchResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaSearchResultBlockParam(
        [NotNullWhen(true)] out BetaSearchResultBlockParam? value
    )
    {
        value = this.Value as BetaSearchResultBlockParam;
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
    /// if (instance.TryPickBetaRequestDocument(out var value)) {
    ///     // `value` is of type `BetaRequestDocumentBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRequestDocument([NotNullWhen(true)] out BetaRequestDocumentBlock? value)
    {
        value = this.Value as BetaRequestDocumentBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolReferenceBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolReferenceBlockParam(out var value)) {
    ///     // `value` is of type `BetaToolReferenceBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolReferenceBlockParam(
        [NotNullWhen(true)] out BetaToolReferenceBlockParam? value
    )
    {
        value = this.Value as BetaToolReferenceBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaBrowserStateBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaBrowserStateBlockParam(out var value)) {
    ///     // `value` is of type `BetaBrowserStateBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaBrowserStateBlockParam(
        [NotNullWhen(true)] out BetaBrowserStateBlockParam? value
    )
    {
        value = this.Value as BetaBrowserStateBlockParam;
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
    ///     (BetaSearchResultBlockParam value) =&gt; {...},
    ///     (BetaRequestDocumentBlock value) =&gt; {...},
    ///     (BetaToolReferenceBlockParam value) =&gt; {...},
    ///     (BetaBrowserStateBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaTextBlockParam> betaTextBlockParam,
        System::Action<BetaImageBlockParam> betaImageBlockParam,
        System::Action<BetaSearchResultBlockParam> betaSearchResultBlockParam,
        System::Action<BetaRequestDocumentBlock> betaRequestDocument,
        System::Action<BetaToolReferenceBlockParam> betaToolReferenceBlockParam,
        System::Action<BetaBrowserStateBlockParam> betaBrowserStateBlockParam
    )
    {
        switch (this.Value)
        {
            case BetaTextBlockParam value:
                betaTextBlockParam(value);
                break;
            case BetaImageBlockParam value:
                betaImageBlockParam(value);
                break;
            case BetaSearchResultBlockParam value:
                betaSearchResultBlockParam(value);
                break;
            case BetaRequestDocumentBlock value:
                betaRequestDocument(value);
                break;
            case BetaToolReferenceBlockParam value:
                betaToolReferenceBlockParam(value);
                break;
            case BetaBrowserStateBlockParam value:
                betaBrowserStateBlockParam(value);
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
    ///     (BetaTextBlockParam value) =&gt; {...},
    ///     (BetaImageBlockParam value) =&gt; {...},
    ///     (BetaSearchResultBlockParam value) =&gt; {...},
    ///     (BetaRequestDocumentBlock value) =&gt; {...},
    ///     (BetaToolReferenceBlockParam value) =&gt; {...},
    ///     (BetaBrowserStateBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaTextBlockParam, T> betaTextBlockParam,
        System::Func<BetaImageBlockParam, T> betaImageBlockParam,
        System::Func<BetaSearchResultBlockParam, T> betaSearchResultBlockParam,
        System::Func<BetaRequestDocumentBlock, T> betaRequestDocument,
        System::Func<BetaToolReferenceBlockParam, T> betaToolReferenceBlockParam,
        System::Func<BetaBrowserStateBlockParam, T> betaBrowserStateBlockParam
    )
    {
        return this.Value switch
        {
            BetaTextBlockParam value => betaTextBlockParam(value),
            BetaImageBlockParam value => betaImageBlockParam(value),
            BetaSearchResultBlockParam value => betaSearchResultBlockParam(value),
            BetaRequestDocumentBlock value => betaRequestDocument(value),
            BetaToolReferenceBlockParam value => betaToolReferenceBlockParam(value),
            BetaBrowserStateBlockParam value => betaBrowserStateBlockParam(value),
            _ => throw new AnthropicInvalidDataException("Data did not match any variant of Block"),
        };
    }

    public static implicit operator Block(BetaTextBlockParam value) => new(value);

    public static implicit operator Block(BetaImageBlockParam value) => new(value);

    public static implicit operator Block(BetaSearchResultBlockParam value) => new(value);

    public static implicit operator Block(BetaRequestDocumentBlock value) => new(value);

    public static implicit operator Block(BetaToolReferenceBlockParam value) => new(value);

    public static implicit operator Block(BetaBrowserStateBlockParam value) => new(value);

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
            (betaTextBlockParam) => betaTextBlockParam.Validate(),
            (betaImageBlockParam) => betaImageBlockParam.Validate(),
            (betaSearchResultBlockParam) => betaSearchResultBlockParam.Validate(),
            (betaRequestDocument) => betaRequestDocument.Validate(),
            (betaToolReferenceBlockParam) => betaToolReferenceBlockParam.Validate(),
            (betaBrowserStateBlockParam) => betaBrowserStateBlockParam.Validate()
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
            BetaTextBlockParam _ => 0,
            BetaImageBlockParam _ => 1,
            BetaSearchResultBlockParam _ => 2,
            BetaRequestDocumentBlock _ => 3,
            BetaToolReferenceBlockParam _ => 4,
            BetaBrowserStateBlockParam _ => 5,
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
            case "tool_reference":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaToolReferenceBlockParam>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaBrowserStateBlockParam>(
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
[JsonConverter(typeof(BetaToolResultBlockParamStatusConverter))]
public enum BetaToolResultBlockParamStatus
{
    Running = 1021872976,
    Completed = 944373460,
    Failed = 434644459,
}

sealed class BetaToolResultBlockParamStatusConverter : JsonConverter<BetaToolResultBlockParamStatus>
{
    public override BetaToolResultBlockParamStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "running" => BetaToolResultBlockParamStatus.Running,
            "completed" => BetaToolResultBlockParamStatus.Completed,
            "failed" => BetaToolResultBlockParamStatus.Failed,
            _ => (BetaToolResultBlockParamStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaToolResultBlockParamStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaToolResultBlockParamStatus.Running => "running",
                BetaToolResultBlockParamStatus.Completed => "completed",
                BetaToolResultBlockParamStatus.Failed => "failed",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
