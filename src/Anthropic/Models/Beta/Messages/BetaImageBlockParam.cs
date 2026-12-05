using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(JsonModelConverter<BetaImageBlockParam, BetaImageBlockParamFromRaw>))]
public sealed record class BetaImageBlockParam : JsonModel
{
    public required BetaImageBlockParamSource Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaImageBlockParamSource>("source");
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

    /// <summary>
    /// Configures the transformations the server applies to this image before the
    /// model observes it. Each key names a condition the server transforms images
    /// for; its value selects the transformation applied. Omitted keys keep their
    /// default behavior, and an empty object is equivalent to omitting the field.
    /// </summary>
    public BetaImageTransformationsParam? Transformations
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaImageTransformationsParam>("transformations");
        }
        init { this._rawData.Set("transformations", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Source.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("image")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        this.CacheControl?.Validate();
        this.Transformations?.Validate();
    }

    public BetaImageBlockParam()
    {
        this.Type = JsonSerializer.SerializeToElement("image");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaImageBlockParam(BetaImageBlockParam betaImageBlockParam)
        : base(betaImageBlockParam) { }
#pragma warning restore CS8618

    public BetaImageBlockParam(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("image");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaImageBlockParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaImageBlockParamFromRaw.FromRawUnchecked"/>
    public static BetaImageBlockParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaImageBlockParam(BetaImageBlockParamSource source)
        : this()
    {
        this.Source = source;
    }
}

class BetaImageBlockParamFromRaw : IFromRawJson<BetaImageBlockParam>
{
    /// <inheritdoc/>
    public BetaImageBlockParam FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaImageBlockParam.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(BetaImageBlockParamSourceConverter))]
public record class BetaImageBlockParamSource : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaImageBlockParamSourceType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaBase64ImageSource _ => BetaImageBlockParamSourceType.Base64,
                BetaUrlImageSource _ => BetaImageBlockParamSourceType.Url,
                BetaFileImageSource _ => BetaImageBlockParamSourceType.File,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaImageBlockParamSourceType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaImageBlockParamSource(BetaBase64ImageSource value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaImageBlockParamSource(BetaUrlImageSource value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaImageBlockParamSource(BetaFileImageSource value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaImageBlockParamSource(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaBase64ImageSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaBase64Image(out var value)) {
    ///     // `value` is of type `BetaBase64ImageSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaBase64Image([NotNullWhen(true)] out BetaBase64ImageSource? value)
    {
        value = this.Value as BetaBase64ImageSource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaUrlImageSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaUrlImage(out var value)) {
    ///     // `value` is of type `BetaUrlImageSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaUrlImage([NotNullWhen(true)] out BetaUrlImageSource? value)
    {
        value = this.Value as BetaUrlImageSource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaFileImageSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaFileImage(out var value)) {
    ///     // `value` is of type `BetaFileImageSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaFileImage([NotNullWhen(true)] out BetaFileImageSource? value)
    {
        value = this.Value as BetaFileImageSource;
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
    ///     (BetaBase64ImageSource value) =&gt; {...},
    ///     (BetaUrlImageSource value) =&gt; {...},
    ///     (BetaFileImageSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaBase64ImageSource> betaBase64Image,
        System::Action<BetaUrlImageSource> betaUrlImage,
        System::Action<BetaFileImageSource> betaFileImage
    )
    {
        switch (this.Value)
        {
            case BetaBase64ImageSource value:
                betaBase64Image(value);
                break;
            case BetaUrlImageSource value:
                betaUrlImage(value);
                break;
            case BetaFileImageSource value:
                betaFileImage(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaImageBlockParamSource"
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
    ///     (BetaBase64ImageSource value) =&gt; {...},
    ///     (BetaUrlImageSource value) =&gt; {...},
    ///     (BetaFileImageSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaBase64ImageSource, T> betaBase64Image,
        System::Func<BetaUrlImageSource, T> betaUrlImage,
        System::Func<BetaFileImageSource, T> betaFileImage
    )
    {
        return this.Value switch
        {
            BetaBase64ImageSource value => betaBase64Image(value),
            BetaUrlImageSource value => betaUrlImage(value),
            BetaFileImageSource value => betaFileImage(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaImageBlockParamSource"
            ),
        };
    }

    public static implicit operator BetaImageBlockParamSource(BetaBase64ImageSource value) =>
        new(value);

    public static implicit operator BetaImageBlockParamSource(BetaUrlImageSource value) =>
        new(value);

    public static implicit operator BetaImageBlockParamSource(BetaFileImageSource value) =>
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
                "Data did not match any variant of BetaImageBlockParamSource"
            );
        }
        this.Switch(
            (betaBase64Image) => betaBase64Image.Validate(),
            (betaUrlImage) => betaUrlImage.Validate(),
            (betaFileImage) => betaFileImage.Validate()
        );
    }

    public virtual bool Equals(BetaImageBlockParamSource? other) =>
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
            BetaBase64ImageSource _ => 0,
            BetaUrlImageSource _ => 1,
            BetaFileImageSource _ => 2,
            _ => -1,
        };
    }
}

sealed class BetaImageBlockParamSourceConverter : JsonConverter<BetaImageBlockParamSource>
{
    public override BetaImageBlockParamSource? Read(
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
                    var deserialized = JsonSerializer.Deserialize<BetaBase64ImageSource>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaUrlImageSource>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaFileImageSource>(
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
                return new BetaImageBlockParamSource(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaImageBlockParamSource value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaImageBlockParamSourceTypeConverter))]
public enum BetaImageBlockParamSourceType
{
    Base64 = 0,
    Url = 1,
    File = 2,
}

sealed class BetaImageBlockParamSourceTypeConverter : JsonConverter<BetaImageBlockParamSourceType>
{
    public override BetaImageBlockParamSourceType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "base64" => BetaImageBlockParamSourceType.Base64,
            "url" => BetaImageBlockParamSourceType.Url,
            "file" => BetaImageBlockParamSourceType.File,
            _ => (BetaImageBlockParamSourceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaImageBlockParamSourceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaImageBlockParamSourceType.Base64 => "base64",
                BetaImageBlockParamSourceType.Url => "url",
                BetaImageBlockParamSourceType.File => "file",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
