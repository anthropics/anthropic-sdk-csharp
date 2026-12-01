using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Messages;

[JsonConverter(typeof(JsonModelConverter<DocumentBlock, DocumentBlockFromRaw>))]
public sealed record class DocumentBlock : JsonModel
{
    /// <summary>
    /// Citation configuration for the document
    /// </summary>
    public required CitationsConfig? Citations
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CitationsConfig>("citations");
        }
        init { this._rawData.Set("citations", value); }
    }

    public required Source Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Source>("source");
        }
        init { this._rawData.Set("source", value); }
    }

    /// <summary>
    /// The title of the document
    /// </summary>
    public required string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init { this._rawData.Set("title", value); }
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
        this.Citations?.Validate();
        this.Source.Validate();
        _ = this.Title;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("document")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public DocumentBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("document");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DocumentBlock(DocumentBlock documentBlock)
        : base(documentBlock) { }
#pragma warning restore CS8618

    public DocumentBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("document");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DocumentBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DocumentBlockFromRaw.FromRawUnchecked"/>
    public static DocumentBlock FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DocumentBlockFromRaw : IFromRawJson<DocumentBlock>
{
    /// <inheritdoc/>
    public DocumentBlock FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DocumentBlock.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(SourceConverter))]
public record class Source : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string Data
    {
        get
        {
            return this.Value switch
            {
                Base64PdfSource x => x.Data,
                PlainTextSource x => x.Data,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "data"),
            };
        }
    }

    public JsonElement MediaType
    {
        get
        {
            return this.Value switch
            {
                Base64PdfSource x => x.MediaType,
                PlainTextSource x => x.MediaType,
                _ => WrappedJsonSerializer.GetNotNullStructProperty<JsonElement>(
                    this.Json,
                    "media_type"
                ),
            };
        }
    }

    public ApiEnum<string, SourceType> Type
    {
        get
        {
            return this.Value switch
            {
                Base64PdfSource _ => SourceType.Base64,
                PlainTextSource _ => SourceType.Text,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, SourceType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public Source(Base64PdfSource value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Source(PlainTextSource value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Source(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Base64PdfSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBase64Pdf(out var value)) {
    ///     // `value` is of type `Base64PdfSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBase64Pdf([NotNullWhen(true)] out Base64PdfSource? value)
    {
        value = this.Value as Base64PdfSource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PlainTextSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPlainText(out var value)) {
    ///     // `value` is of type `PlainTextSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPlainText([NotNullWhen(true)] out PlainTextSource? value)
    {
        value = this.Value as PlainTextSource;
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
    ///     (Base64PdfSource value) =&gt; {...},
    ///     (PlainTextSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<Base64PdfSource> base64Pdf,
        System::Action<PlainTextSource> plainText
    )
    {
        switch (this.Value)
        {
            case Base64PdfSource value:
                base64Pdf(value);
                break;
            case PlainTextSource value:
                plainText(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Source");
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
    ///     (Base64PdfSource value) =&gt; {...},
    ///     (PlainTextSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<Base64PdfSource, T> base64Pdf,
        System::Func<PlainTextSource, T> plainText
    )
    {
        return this.Value switch
        {
            Base64PdfSource value => base64Pdf(value),
            PlainTextSource value => plainText(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of Source"
            ),
        };
    }

    public static implicit operator Source(Base64PdfSource value) => new(value);

    public static implicit operator Source(PlainTextSource value) => new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of Source");
        }
        this.Switch((base64Pdf) => base64Pdf.Validate(), (plainText) => plainText.Validate());
    }

    public virtual bool Equals(Source? other) =>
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
            Base64PdfSource _ => 0,
            PlainTextSource _ => 1,
            _ => -1,
        };
    }
}

sealed class SourceConverter : JsonConverter<Source>
{
    public override Source? Read(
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
            case "base64":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Base64PdfSource>(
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
            case "text":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PlainTextSource>(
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
                return new Source(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Source value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(SourceTypeConverter))]
public enum SourceType
{
    Base64 = 0,
    Text = 1,
}

sealed class SourceTypeConverter : JsonConverter<SourceType>
{
    public override SourceType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "base64" => SourceType.Base64,
            "text" => SourceType.Text,
            _ => (SourceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SourceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SourceType.Base64 => "base64",
                SourceType.Text => "text",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
