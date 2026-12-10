using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.SpendLimits;

/// <summary>
/// What the revert does: restore the member's earlier per-user amount, or remove
/// this limit so an inherited one applies again.
/// </summary>
[JsonConverter(typeof(SpendLimitAutoRaiseRevertsToConverter))]
public record class SpendLimitAutoRaiseRevertsTo : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, SpendLimitAutoRaiseRevertsToType> Type
    {
        get
        {
            return this.Value switch
            {
                SpendLimitAutoRaiseRevertsToAmount _ => SpendLimitAutoRaiseRevertsToType.Amount,
                SpendLimitAutoRaiseRevertsToInherited _ =>
                    SpendLimitAutoRaiseRevertsToType.Inherited,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, SpendLimitAutoRaiseRevertsToType>
                >(this.Json, "type"),
            };
        }
    }

    public SpendLimitAutoRaiseRevertsTo(
        SpendLimitAutoRaiseRevertsToAmount value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public SpendLimitAutoRaiseRevertsTo(
        SpendLimitAutoRaiseRevertsToInherited value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public SpendLimitAutoRaiseRevertsTo(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SpendLimitAutoRaiseRevertsToAmount"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAmount(out var value)) {
    ///     // `value` is of type `SpendLimitAutoRaiseRevertsToAmount`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAmount([NotNullWhen(true)] out SpendLimitAutoRaiseRevertsToAmount? value)
    {
        value = this.Value as SpendLimitAutoRaiseRevertsToAmount;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SpendLimitAutoRaiseRevertsToInherited"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInherited(out var value)) {
    ///     // `value` is of type `SpendLimitAutoRaiseRevertsToInherited`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInherited(
        [NotNullWhen(true)] out SpendLimitAutoRaiseRevertsToInherited? value
    )
    {
        value = this.Value as SpendLimitAutoRaiseRevertsToInherited;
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
    ///     (SpendLimitAutoRaiseRevertsToAmount value) =&gt; {...},
    ///     (SpendLimitAutoRaiseRevertsToInherited value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<SpendLimitAutoRaiseRevertsToAmount> amount,
        Action<SpendLimitAutoRaiseRevertsToInherited> inherited
    )
    {
        switch (this.Value)
        {
            case SpendLimitAutoRaiseRevertsToAmount value:
                amount(value);
                break;
            case SpendLimitAutoRaiseRevertsToInherited value:
                inherited(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of SpendLimitAutoRaiseRevertsTo"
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
    ///     (SpendLimitAutoRaiseRevertsToAmount value) =&gt; {...},
    ///     (SpendLimitAutoRaiseRevertsToInherited value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<SpendLimitAutoRaiseRevertsToAmount, T> amount,
        Func<SpendLimitAutoRaiseRevertsToInherited, T> inherited
    )
    {
        return this.Value switch
        {
            SpendLimitAutoRaiseRevertsToAmount value => amount(value),
            SpendLimitAutoRaiseRevertsToInherited value => inherited(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of SpendLimitAutoRaiseRevertsTo"
            ),
        };
    }

    public static implicit operator SpendLimitAutoRaiseRevertsTo(
        SpendLimitAutoRaiseRevertsToAmount value
    ) => new(value);

    public static implicit operator SpendLimitAutoRaiseRevertsTo(
        SpendLimitAutoRaiseRevertsToInherited value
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
                "Data did not match any variant of SpendLimitAutoRaiseRevertsTo"
            );
        }
        this.Switch((amount) => amount.Validate(), (inherited) => inherited.Validate());
    }

    public virtual bool Equals(SpendLimitAutoRaiseRevertsTo? other) =>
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
            SpendLimitAutoRaiseRevertsToAmount _ => 0,
            SpendLimitAutoRaiseRevertsToInherited _ => 1,
            _ => -1,
        };
    }
}

sealed class SpendLimitAutoRaiseRevertsToConverter : JsonConverter<SpendLimitAutoRaiseRevertsTo>
{
    public override SpendLimitAutoRaiseRevertsTo? Read(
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
            case "amount":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<SpendLimitAutoRaiseRevertsToAmount>(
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
            case "inherited":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<SpendLimitAutoRaiseRevertsToInherited>(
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
                return new SpendLimitAutoRaiseRevertsTo(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        SpendLimitAutoRaiseRevertsTo value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(SpendLimitAutoRaiseRevertsToTypeConverter))]
public enum SpendLimitAutoRaiseRevertsToType
{
    Amount = 1606807611,
    Inherited = 1267075631,
}

sealed class SpendLimitAutoRaiseRevertsToTypeConverter
    : JsonConverter<SpendLimitAutoRaiseRevertsToType>
{
    public override SpendLimitAutoRaiseRevertsToType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "amount" => SpendLimitAutoRaiseRevertsToType.Amount,
            "inherited" => SpendLimitAutoRaiseRevertsToType.Inherited,
            _ => (SpendLimitAutoRaiseRevertsToType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SpendLimitAutoRaiseRevertsToType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SpendLimitAutoRaiseRevertsToType.Amount => "amount",
                SpendLimitAutoRaiseRevertsToType.Inherited => "inherited",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
