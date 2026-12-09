using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

[JsonConverter(typeof(BetaIPAllowlistEnforcementConverter))]
public record class BetaIPAllowlistEnforcement : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaIPAllowlistEnforcementType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaIPAllowlistEnforcementEnabled _ => BetaIPAllowlistEnforcementType.Enabled,
                BetaIPAllowlistEnforcementDisabled _ => BetaIPAllowlistEnforcementType.Disabled,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaIPAllowlistEnforcementType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaIPAllowlistEnforcement(
        BetaIPAllowlistEnforcementEnabled value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaIPAllowlistEnforcement(
        BetaIPAllowlistEnforcementDisabled value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaIPAllowlistEnforcement(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistEnforcementEnabled"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnabled(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistEnforcementEnabled`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnabled([NotNullWhen(true)] out BetaIPAllowlistEnforcementEnabled? value)
    {
        value = this.Value as BetaIPAllowlistEnforcementEnabled;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistEnforcementDisabled"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisabled(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistEnforcementDisabled`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisabled([NotNullWhen(true)] out BetaIPAllowlistEnforcementDisabled? value)
    {
        value = this.Value as BetaIPAllowlistEnforcementDisabled;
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
    ///     (BetaIPAllowlistEnforcementEnabled value) =&gt; {...},
    ///     (BetaIPAllowlistEnforcementDisabled value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaIPAllowlistEnforcementEnabled> enabled,
        Action<BetaIPAllowlistEnforcementDisabled> disabled
    )
    {
        switch (this.Value)
        {
            case BetaIPAllowlistEnforcementEnabled value:
                enabled(value);
                break;
            case BetaIPAllowlistEnforcementDisabled value:
                disabled(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaIPAllowlistEnforcement"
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
    ///     (BetaIPAllowlistEnforcementEnabled value) =&gt; {...},
    ///     (BetaIPAllowlistEnforcementDisabled value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaIPAllowlistEnforcementEnabled, T> enabled,
        Func<BetaIPAllowlistEnforcementDisabled, T> disabled
    )
    {
        return this.Value switch
        {
            BetaIPAllowlistEnforcementEnabled value => enabled(value),
            BetaIPAllowlistEnforcementDisabled value => disabled(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaIPAllowlistEnforcement"
            ),
        };
    }

    public static implicit operator BetaIPAllowlistEnforcement(
        BetaIPAllowlistEnforcementEnabled value
    ) => new(value);

    public static implicit operator BetaIPAllowlistEnforcement(
        BetaIPAllowlistEnforcementDisabled value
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
                "Data did not match any variant of BetaIPAllowlistEnforcement"
            );
        }
        this.Switch((enabled) => enabled.Validate(), (disabled) => disabled.Validate());
    }

    public virtual bool Equals(BetaIPAllowlistEnforcement? other) =>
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
            BetaIPAllowlistEnforcementEnabled _ => 0,
            BetaIPAllowlistEnforcementDisabled _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaIPAllowlistEnforcementConverter : JsonConverter<BetaIPAllowlistEnforcement>
{
    public override BetaIPAllowlistEnforcement? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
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
            case "enabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPAllowlistEnforcementEnabled>(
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
                        JsonSerializer.Deserialize<BetaIPAllowlistEnforcementDisabled>(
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
                return new BetaIPAllowlistEnforcement(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaIPAllowlistEnforcement value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaIPAllowlistEnforcementTypeConverter))]
public enum BetaIPAllowlistEnforcementType
{
    Enabled = 924343854,
    Disabled = 2068438255,
}

sealed class BetaIPAllowlistEnforcementTypeConverter : JsonConverter<BetaIPAllowlistEnforcementType>
{
    public override BetaIPAllowlistEnforcementType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enabled" => BetaIPAllowlistEnforcementType.Enabled,
            "disabled" => BetaIPAllowlistEnforcementType.Disabled,
            _ => (BetaIPAllowlistEnforcementType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaIPAllowlistEnforcementType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaIPAllowlistEnforcementType.Enabled => "enabled",
                BetaIPAllowlistEnforcementType.Disabled => "disabled",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
