using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// An image from an MCP tool's result, sent back from an earlier response.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaMcpToolResultImageBlockParam,
        BetaMcpToolResultImageBlockParamFromRaw
    >)
)]
public sealed record class BetaMcpToolResultImageBlockParam : JsonModel
{
    /// <summary>
    /// The image's media type and base64 data.
    /// </summary>
    public required BetaMcpToolResultImageBlockParamSource Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaMcpToolResultImageBlockParamSource>("source");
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
    /// Configures the transformations the server applies to this image before the
    /// model observes it.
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
        this.Transformations?.Validate();
    }

    public BetaMcpToolResultImageBlockParam()
    {
        this.Type = JsonSerializer.SerializeToElement("image");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaMcpToolResultImageBlockParam(
        BetaMcpToolResultImageBlockParam betaMcpToolResultImageBlockParam
    )
        : base(betaMcpToolResultImageBlockParam) { }
#pragma warning restore CS8618

    public BetaMcpToolResultImageBlockParam(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("image");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaMcpToolResultImageBlockParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaMcpToolResultImageBlockParamFromRaw.FromRawUnchecked"/>
    public static BetaMcpToolResultImageBlockParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaMcpToolResultImageBlockParam(BetaMcpToolResultImageBlockParamSource source)
        : this()
    {
        this.Source = source;
    }
}

class BetaMcpToolResultImageBlockParamFromRaw : IFromRawJson<BetaMcpToolResultImageBlockParam>
{
    /// <inheritdoc/>
    public BetaMcpToolResultImageBlockParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaMcpToolResultImageBlockParam.FromRawUnchecked(rawData);
}

/// <summary>
/// The image's media type and base64 data.
/// </summary>
[JsonConverter(typeof(BetaMcpToolResultImageBlockParamSourceConverter))]
public record class BetaMcpToolResultImageBlockParamSource : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaMcpToolResultImageBlockParamSourceType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaBase64ImageSource _ => BetaMcpToolResultImageBlockParamSourceType.Base64,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaMcpToolResultImageBlockParamSourceType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaMcpToolResultImageBlockParamSource(
        BetaBase64ImageSource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaMcpToolResultImageBlockParamSource(JsonElement element)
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
    ///     (BetaBase64ImageSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<BetaBase64ImageSource> betaBase64Image)
    {
        switch (this.Value)
        {
            case BetaBase64ImageSource value:
                betaBase64Image(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaMcpToolResultImageBlockParamSource"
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
    ///     (BetaBase64ImageSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<BetaBase64ImageSource, T> betaBase64Image)
    {
        return this.Value switch
        {
            BetaBase64ImageSource value => betaBase64Image(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaMcpToolResultImageBlockParamSource"
            ),
        };
    }

    public static implicit operator BetaMcpToolResultImageBlockParamSource(
        BetaBase64ImageSource value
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
                "Data did not match any variant of BetaMcpToolResultImageBlockParamSource"
            );
        }
        this.Switch((betaBase64Image) => betaBase64Image.Validate());
    }

    public virtual bool Equals(BetaMcpToolResultImageBlockParamSource? other) =>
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
            _ => -1,
        };
    }
}

sealed class BetaMcpToolResultImageBlockParamSourceConverter
    : JsonConverter<BetaMcpToolResultImageBlockParamSource>
{
    public override BetaMcpToolResultImageBlockParamSource? Read(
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
            default:
            {
                return new BetaMcpToolResultImageBlockParamSource(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaMcpToolResultImageBlockParamSource value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaMcpToolResultImageBlockParamSourceTypeConverter))]
public enum BetaMcpToolResultImageBlockParamSourceType
{
    Base64 = 1706223616,
}

sealed class BetaMcpToolResultImageBlockParamSourceTypeConverter
    : JsonConverter<BetaMcpToolResultImageBlockParamSourceType>
{
    public override BetaMcpToolResultImageBlockParamSourceType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "base64" => BetaMcpToolResultImageBlockParamSourceType.Base64,
            _ => (BetaMcpToolResultImageBlockParamSourceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaMcpToolResultImageBlockParamSourceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaMcpToolResultImageBlockParamSourceType.Base64 => "base64",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
