using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Organization.ComplianceSettings;

[JsonConverter(typeof(BetaComplianceSettingsStateParamConverter))]
public record class BetaComplianceSettingsStateParam : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaComplianceSettingsStateParamType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaComplianceSettingsStateEnabledParam _ =>
                    BetaComplianceSettingsStateParamType.Enabled,
                BetaComplianceSettingsStateDisabledParam _ =>
                    BetaComplianceSettingsStateParamType.Disabled,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaComplianceSettingsStateParamType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaComplianceSettingsStateParam(
        BetaComplianceSettingsStateEnabledParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaComplianceSettingsStateParam(
        BetaComplianceSettingsStateDisabledParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaComplianceSettingsStateParam(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaComplianceSettingsStateEnabledParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnabled(out var value)) {
    ///     // `value` is of type `BetaComplianceSettingsStateEnabledParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnabled(
        [NotNullWhen(true)] out BetaComplianceSettingsStateEnabledParam? value
    )
    {
        value = this.Value as BetaComplianceSettingsStateEnabledParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaComplianceSettingsStateDisabledParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisabled(out var value)) {
    ///     // `value` is of type `BetaComplianceSettingsStateDisabledParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisabled(
        [NotNullWhen(true)] out BetaComplianceSettingsStateDisabledParam? value
    )
    {
        value = this.Value as BetaComplianceSettingsStateDisabledParam;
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
    ///     (BetaComplianceSettingsStateEnabledParam value) =&gt; {...},
    ///     (BetaComplianceSettingsStateDisabledParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaComplianceSettingsStateEnabledParam> enabled,
        System::Action<BetaComplianceSettingsStateDisabledParam> disabled
    )
    {
        switch (this.Value)
        {
            case BetaComplianceSettingsStateEnabledParam value:
                enabled(value);
                break;
            case BetaComplianceSettingsStateDisabledParam value:
                disabled(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaComplianceSettingsStateParam"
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
    ///     (BetaComplianceSettingsStateEnabledParam value) =&gt; {...},
    ///     (BetaComplianceSettingsStateDisabledParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaComplianceSettingsStateEnabledParam, T> enabled,
        System::Func<BetaComplianceSettingsStateDisabledParam, T> disabled
    )
    {
        return this.Value switch
        {
            BetaComplianceSettingsStateEnabledParam value => enabled(value),
            BetaComplianceSettingsStateDisabledParam value => disabled(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaComplianceSettingsStateParam"
            ),
        };
    }

    public static implicit operator BetaComplianceSettingsStateParam(
        BetaComplianceSettingsStateEnabledParam value
    ) => new(value);

    public static implicit operator BetaComplianceSettingsStateParam(
        BetaComplianceSettingsStateDisabledParam value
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
                "Data did not match any variant of BetaComplianceSettingsStateParam"
            );
        }
        this.Switch((enabled) => enabled.Validate(), (disabled) => disabled.Validate());
    }

    public virtual bool Equals(BetaComplianceSettingsStateParam? other) =>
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
            BetaComplianceSettingsStateEnabledParam _ => 0,
            BetaComplianceSettingsStateDisabledParam _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaComplianceSettingsStateParamConverter
    : JsonConverter<BetaComplianceSettingsStateParam>
{
    public override BetaComplianceSettingsStateParam? Read(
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
            case "enabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaComplianceSettingsStateEnabledParam>(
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
            case "disabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaComplianceSettingsStateDisabledParam>(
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
                return new BetaComplianceSettingsStateParam(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaComplianceSettingsStateParam value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaComplianceSettingsStateParamTypeConverter))]
public enum BetaComplianceSettingsStateParamType
{
    Enabled = 0,
    Disabled = 1,
}

sealed class BetaComplianceSettingsStateParamTypeConverter
    : JsonConverter<BetaComplianceSettingsStateParamType>
{
    public override BetaComplianceSettingsStateParamType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enabled" => BetaComplianceSettingsStateParamType.Enabled,
            "disabled" => BetaComplianceSettingsStateParamType.Disabled,
            _ => (BetaComplianceSettingsStateParamType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaComplianceSettingsStateParamType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaComplianceSettingsStateParamType.Enabled => "enabled",
                BetaComplianceSettingsStateParamType.Disabled => "disabled",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
