using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(BetaRefusalStopDetailsResumptionConverter))]
public record class BetaRefusalStopDetailsResumption : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaRefusalStopDetailsResumptionType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaResumptionAvailableOnOtherModel _ =>
                    BetaRefusalStopDetailsResumptionType.AvailableOnOtherModel,
                BetaResumptionUnavailable _ => BetaRefusalStopDetailsResumptionType.Unavailable,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaRefusalStopDetailsResumptionType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaRefusalStopDetailsResumption(
        BetaResumptionAvailableOnOtherModel value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRefusalStopDetailsResumption(
        BetaResumptionUnavailable value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRefusalStopDetailsResumption(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaResumptionAvailableOnOtherModel"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickResumptionAvailableOnOtherModel(out var value)) {
    ///     // `value` is of type `BetaResumptionAvailableOnOtherModel`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickResumptionAvailableOnOtherModel(
        [NotNullWhen(true)] out BetaResumptionAvailableOnOtherModel? value
    )
    {
        value = this.Value as BetaResumptionAvailableOnOtherModel;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaResumptionUnavailable"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickResumptionUnavailable(out var value)) {
    ///     // `value` is of type `BetaResumptionUnavailable`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickResumptionUnavailable(
        [NotNullWhen(true)] out BetaResumptionUnavailable? value
    )
    {
        value = this.Value as BetaResumptionUnavailable;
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
    ///     (BetaResumptionAvailableOnOtherModel value) =&gt; {...},
    ///     (BetaResumptionUnavailable value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaResumptionAvailableOnOtherModel> resumptionAvailableOnOtherModel,
        System::Action<BetaResumptionUnavailable> resumptionUnavailable
    )
    {
        switch (this.Value)
        {
            case BetaResumptionAvailableOnOtherModel value:
                resumptionAvailableOnOtherModel(value);
                break;
            case BetaResumptionUnavailable value:
                resumptionUnavailable(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaRefusalStopDetailsResumption"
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
    ///     (BetaResumptionAvailableOnOtherModel value) =&gt; {...},
    ///     (BetaResumptionUnavailable value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaResumptionAvailableOnOtherModel, T> resumptionAvailableOnOtherModel,
        System::Func<BetaResumptionUnavailable, T> resumptionUnavailable
    )
    {
        return this.Value switch
        {
            BetaResumptionAvailableOnOtherModel value => resumptionAvailableOnOtherModel(value),
            BetaResumptionUnavailable value => resumptionUnavailable(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaRefusalStopDetailsResumption"
            ),
        };
    }

    public static implicit operator BetaRefusalStopDetailsResumption(
        BetaResumptionAvailableOnOtherModel value
    ) => new(value);

    public static implicit operator BetaRefusalStopDetailsResumption(
        BetaResumptionUnavailable value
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
                "Data did not match any variant of BetaRefusalStopDetailsResumption"
            );
        }
        this.Switch(
            (resumptionAvailableOnOtherModel) => resumptionAvailableOnOtherModel.Validate(),
            (resumptionUnavailable) => resumptionUnavailable.Validate()
        );
    }

    public virtual bool Equals(BetaRefusalStopDetailsResumption? other) =>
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
            BetaResumptionAvailableOnOtherModel _ => 0,
            BetaResumptionUnavailable _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaRefusalStopDetailsResumptionConverter
    : JsonConverter<BetaRefusalStopDetailsResumption>
{
    public override BetaRefusalStopDetailsResumption? Read(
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
            case "available_on_other_model":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaResumptionAvailableOnOtherModel>(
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
            case "unavailable":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaResumptionUnavailable>(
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
                return new BetaRefusalStopDetailsResumption(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaRefusalStopDetailsResumption value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaRefusalStopDetailsResumptionTypeConverter))]
public enum BetaRefusalStopDetailsResumptionType
{
    AvailableOnOtherModel = 1189712724,
    Unavailable = 1984011660,
}

sealed class BetaRefusalStopDetailsResumptionTypeConverter
    : JsonConverter<BetaRefusalStopDetailsResumptionType>
{
    public override BetaRefusalStopDetailsResumptionType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "available_on_other_model" =>
                BetaRefusalStopDetailsResumptionType.AvailableOnOtherModel,
            "unavailable" => BetaRefusalStopDetailsResumptionType.Unavailable,
            _ => (BetaRefusalStopDetailsResumptionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaRefusalStopDetailsResumptionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaRefusalStopDetailsResumptionType.AvailableOnOtherModel =>
                    "available_on_other_model",
                BetaRefusalStopDetailsResumptionType.Unavailable => "unavailable",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
