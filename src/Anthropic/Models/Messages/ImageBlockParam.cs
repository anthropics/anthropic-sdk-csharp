using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Messages;

[JsonConverter(typeof(JsonModelConverter<ImageBlockParam, ImageBlockParamFromRaw>))]
public sealed record class ImageBlockParam : JsonModel
{
    public required ImageBlockParamSource Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ImageBlockParamSource>("source");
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
    public CacheControlEphemeral? CacheControl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CacheControlEphemeral>("cache_control");
        }
        init { this._rawData.Set("cache_control", value); }
    }

    /// <summary>
    /// Configures the transformations the server applies to this image before the
    /// model observes it. Each key names a condition the server transforms images
    /// for; its value selects the transformation applied. Omitted keys keep their
    /// default behavior, and an empty object is equivalent to omitting the field.
    /// </summary>
    public ImageTransformationsParam? Transformations
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ImageTransformationsParam>("transformations");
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

    public ImageBlockParam()
    {
        this.Type = JsonSerializer.SerializeToElement("image");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ImageBlockParam(ImageBlockParam imageBlockParam)
        : base(imageBlockParam) { }
#pragma warning restore CS8618

    public ImageBlockParam(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("image");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ImageBlockParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ImageBlockParamFromRaw.FromRawUnchecked"/>
    public static ImageBlockParam FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ImageBlockParam(ImageBlockParamSource source)
        : this()
    {
        this.Source = source;
    }
}

class ImageBlockParamFromRaw : IFromRawJson<ImageBlockParam>
{
    /// <inheritdoc/>
    public ImageBlockParam FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ImageBlockParam.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ImageBlockParamSourceConverter))]
public record class ImageBlockParamSource : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, ImageBlockParamSourceType> Type
    {
        get
        {
            return this.Value switch
            {
                Base64ImageSource _ => ImageBlockParamSourceType.Base64,
                UrlImageSource _ => ImageBlockParamSourceType.Url,
                FileImageSource _ => ImageBlockParamSourceType.File,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, ImageBlockParamSourceType>
                >(this.Json, "type"),
            };
        }
    }

    public ImageBlockParamSource(Base64ImageSource value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ImageBlockParamSource(UrlImageSource value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ImageBlockParamSource(FileImageSource value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ImageBlockParamSource(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Base64ImageSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBase64Image(out var value)) {
    ///     // `value` is of type `Base64ImageSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBase64Image([NotNullWhen(true)] out Base64ImageSource? value)
    {
        value = this.Value as Base64ImageSource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UrlImageSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUrlImage(out var value)) {
    ///     // `value` is of type `UrlImageSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUrlImage([NotNullWhen(true)] out UrlImageSource? value)
    {
        value = this.Value as UrlImageSource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="FileImageSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFileImage(out var value)) {
    ///     // `value` is of type `FileImageSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFileImage([NotNullWhen(true)] out FileImageSource? value)
    {
        value = this.Value as FileImageSource;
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
    ///     (Base64ImageSource value) =&gt; {...},
    ///     (UrlImageSource value) =&gt; {...},
    ///     (FileImageSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<Base64ImageSource> base64Image,
        System::Action<UrlImageSource> urlImage,
        System::Action<FileImageSource> fileImage
    )
    {
        switch (this.Value)
        {
            case Base64ImageSource value:
                base64Image(value);
                break;
            case UrlImageSource value:
                urlImage(value);
                break;
            case FileImageSource value:
                fileImage(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of ImageBlockParamSource"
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
    ///     (Base64ImageSource value) =&gt; {...},
    ///     (UrlImageSource value) =&gt; {...},
    ///     (FileImageSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<Base64ImageSource, T> base64Image,
        System::Func<UrlImageSource, T> urlImage,
        System::Func<FileImageSource, T> fileImage
    )
    {
        return this.Value switch
        {
            Base64ImageSource value => base64Image(value),
            UrlImageSource value => urlImage(value),
            FileImageSource value => fileImage(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of ImageBlockParamSource"
            ),
        };
    }

    public static implicit operator ImageBlockParamSource(Base64ImageSource value) => new(value);

    public static implicit operator ImageBlockParamSource(UrlImageSource value) => new(value);

    public static implicit operator ImageBlockParamSource(FileImageSource value) => new(value);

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
                "Data did not match any variant of ImageBlockParamSource"
            );
        }
        this.Switch(
            (base64Image) => base64Image.Validate(),
            (urlImage) => urlImage.Validate(),
            (fileImage) => fileImage.Validate()
        );
    }

    public virtual bool Equals(ImageBlockParamSource? other) =>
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
            Base64ImageSource _ => 0,
            UrlImageSource _ => 1,
            FileImageSource _ => 2,
            _ => -1,
        };
    }
}

sealed class ImageBlockParamSourceConverter : JsonConverter<ImageBlockParamSource>
{
    public override ImageBlockParamSource? Read(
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
                    var deserialized = JsonSerializer.Deserialize<Base64ImageSource>(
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
                    var deserialized = JsonSerializer.Deserialize<UrlImageSource>(element, options);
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
                    var deserialized = JsonSerializer.Deserialize<FileImageSource>(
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
                return new ImageBlockParamSource(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        ImageBlockParamSource value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(ImageBlockParamSourceTypeConverter))]
public enum ImageBlockParamSourceType
{
    Base64 = 0,
    Url = 1,
    File = 2,
}

sealed class ImageBlockParamSourceTypeConverter : JsonConverter<ImageBlockParamSourceType>
{
    public override ImageBlockParamSourceType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "base64" => ImageBlockParamSourceType.Base64,
            "url" => ImageBlockParamSourceType.Url,
            "file" => ImageBlockParamSourceType.File,
            _ => (ImageBlockParamSourceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ImageBlockParamSourceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ImageBlockParamSourceType.Base64 => "base64",
                ImageBlockParamSourceType.Url => "url",
                ImageBlockParamSourceType.File => "file",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
