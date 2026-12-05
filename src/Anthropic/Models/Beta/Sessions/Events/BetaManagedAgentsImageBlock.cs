using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// Image content specified directly as base64 data or as a reference via a URL.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaManagedAgentsImageBlock, BetaManagedAgentsImageBlockFromRaw>)
)]
public sealed record class BetaManagedAgentsImageBlock : JsonModel
{
    /// <summary>
    /// The source of the image data.
    /// </summary>
    public required BetaManagedAgentsImageBlockSource Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsImageBlockSource>("source");
        }
        init { this._rawData.Set("source", value); }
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
        this.Source.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("image")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsImageBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("image");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsImageBlock(BetaManagedAgentsImageBlock betaManagedAgentsImageBlock)
        : base(betaManagedAgentsImageBlock) { }
#pragma warning restore CS8618

    public BetaManagedAgentsImageBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("image");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsImageBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsImageBlockFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsImageBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsImageBlock(BetaManagedAgentsImageBlockSource source)
        : this()
    {
        this.Source = source;
    }
}

class BetaManagedAgentsImageBlockFromRaw : IFromRawJson<BetaManagedAgentsImageBlock>
{
    /// <inheritdoc/>
    public BetaManagedAgentsImageBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsImageBlock.FromRawUnchecked(rawData);
}

/// <summary>
/// The source of the image data.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsImageBlockSourceConverter))]
public record class BetaManagedAgentsImageBlockSource : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsImageBlockSourceType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBase64ImageSource _ =>
                    BetaManagedAgentsImageBlockSourceType.Base64,
                BetaManagedAgentsUrlImageSource _ => BetaManagedAgentsImageBlockSourceType.Url,
                BetaManagedAgentsFileImageSource _ => BetaManagedAgentsImageBlockSourceType.File,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsImageBlockSourceType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsImageBlockSource(
        BetaManagedAgentsBase64ImageSource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsImageBlockSource(
        BetaManagedAgentsUrlImageSource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsImageBlockSource(
        BetaManagedAgentsFileImageSource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsImageBlockSource(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBase64ImageSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsBase64Image(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBase64ImageSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsBase64Image(
        [NotNullWhen(true)] out BetaManagedAgentsBase64ImageSource? value
    )
    {
        value = this.Value as BetaManagedAgentsBase64ImageSource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUrlImageSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsUrlImage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUrlImageSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsUrlImage(
        [NotNullWhen(true)] out BetaManagedAgentsUrlImageSource? value
    )
    {
        value = this.Value as BetaManagedAgentsUrlImageSource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsFileImageSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsFileImage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsFileImageSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsFileImage(
        [NotNullWhen(true)] out BetaManagedAgentsFileImageSource? value
    )
    {
        value = this.Value as BetaManagedAgentsFileImageSource;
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
    ///     (BetaManagedAgentsBase64ImageSource value) =&gt; {...},
    ///     (BetaManagedAgentsUrlImageSource value) =&gt; {...},
    ///     (BetaManagedAgentsFileImageSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsBase64ImageSource> betaManagedAgentsBase64Image,
        Action<BetaManagedAgentsUrlImageSource> betaManagedAgentsUrlImage,
        Action<BetaManagedAgentsFileImageSource> betaManagedAgentsFileImage
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBase64ImageSource value:
                betaManagedAgentsBase64Image(value);
                break;
            case BetaManagedAgentsUrlImageSource value:
                betaManagedAgentsUrlImage(value);
                break;
            case BetaManagedAgentsFileImageSource value:
                betaManagedAgentsFileImage(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsImageBlockSource"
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
    ///     (BetaManagedAgentsBase64ImageSource value) =&gt; {...},
    ///     (BetaManagedAgentsUrlImageSource value) =&gt; {...},
    ///     (BetaManagedAgentsFileImageSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsBase64ImageSource, T> betaManagedAgentsBase64Image,
        Func<BetaManagedAgentsUrlImageSource, T> betaManagedAgentsUrlImage,
        Func<BetaManagedAgentsFileImageSource, T> betaManagedAgentsFileImage
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsBase64ImageSource value => betaManagedAgentsBase64Image(value),
            BetaManagedAgentsUrlImageSource value => betaManagedAgentsUrlImage(value),
            BetaManagedAgentsFileImageSource value => betaManagedAgentsFileImage(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsImageBlockSource"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsImageBlockSource(
        BetaManagedAgentsBase64ImageSource value
    ) => new(value);

    public static implicit operator BetaManagedAgentsImageBlockSource(
        BetaManagedAgentsUrlImageSource value
    ) => new(value);

    public static implicit operator BetaManagedAgentsImageBlockSource(
        BetaManagedAgentsFileImageSource value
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
                "Data did not match any variant of BetaManagedAgentsImageBlockSource"
            );
        }
        this.Switch(
            (betaManagedAgentsBase64Image) => betaManagedAgentsBase64Image.Validate(),
            (betaManagedAgentsUrlImage) => betaManagedAgentsUrlImage.Validate(),
            (betaManagedAgentsFileImage) => betaManagedAgentsFileImage.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsImageBlockSource? other) =>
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
            BetaManagedAgentsBase64ImageSource _ => 0,
            BetaManagedAgentsUrlImageSource _ => 1,
            BetaManagedAgentsFileImageSource _ => 2,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsImageBlockSourceConverter
    : JsonConverter<BetaManagedAgentsImageBlockSource>
{
    public override BetaManagedAgentsImageBlockSource? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBase64ImageSource>(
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
            case "url":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsUrlImageSource>(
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
            case "file":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsFileImageSource>(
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
                return new BetaManagedAgentsImageBlockSource(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsImageBlockSource value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsImageBlockSourceTypeConverter))]
public enum BetaManagedAgentsImageBlockSourceType
{
    Base64 = 0,
    Url = 1,
    File = 2,
}

sealed class BetaManagedAgentsImageBlockSourceTypeConverter
    : JsonConverter<BetaManagedAgentsImageBlockSourceType>
{
    public override BetaManagedAgentsImageBlockSourceType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "base64" => BetaManagedAgentsImageBlockSourceType.Base64,
            "url" => BetaManagedAgentsImageBlockSourceType.Url,
            "file" => BetaManagedAgentsImageBlockSourceType.File,
            _ => (BetaManagedAgentsImageBlockSourceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsImageBlockSourceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsImageBlockSourceType.Base64 => "base64",
                BetaManagedAgentsImageBlockSourceType.Url => "url",
                BetaManagedAgentsImageBlockSourceType.File => "file",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
