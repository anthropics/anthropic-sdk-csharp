using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// The state to set on a telemetry destination, by `type` alone.
///
/// <para>A caller can't set the `reason` of a disabled state. Only the API sets it.</para>
/// </summary>
[JsonConverter(typeof(TelemetryDestinationStateParamsConverter))]
public record class TelemetryDestinationStateParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, TelemetryDestinationStateParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                TelemetryDestinationStateEnabledParams _ =>
                    TelemetryDestinationStateParamsType.Enabled,
                TelemetryDestinationStateDisabledParams _ =>
                    TelemetryDestinationStateParamsType.Disabled,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, TelemetryDestinationStateParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public TelemetryDestinationStateParams(
        TelemetryDestinationStateEnabledParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationStateParams(
        TelemetryDestinationStateDisabledParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationStateParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationStateEnabledParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnabled(out var value)) {
    ///     // `value` is of type `TelemetryDestinationStateEnabledParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnabled(
        [NotNullWhen(true)] out TelemetryDestinationStateEnabledParams? value
    )
    {
        value = this.Value as TelemetryDestinationStateEnabledParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationStateDisabledParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisabled(out var value)) {
    ///     // `value` is of type `TelemetryDestinationStateDisabledParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisabled(
        [NotNullWhen(true)] out TelemetryDestinationStateDisabledParams? value
    )
    {
        value = this.Value as TelemetryDestinationStateDisabledParams;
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
    ///     (TelemetryDestinationStateEnabledParams value) =&gt; {...},
    ///     (TelemetryDestinationStateDisabledParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<TelemetryDestinationStateEnabledParams> enabled,
        Action<TelemetryDestinationStateDisabledParams> disabled
    )
    {
        switch (this.Value)
        {
            case TelemetryDestinationStateEnabledParams value:
                enabled(value);
                break;
            case TelemetryDestinationStateDisabledParams value:
                disabled(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of TelemetryDestinationStateParams"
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
    ///     (TelemetryDestinationStateEnabledParams value) =&gt; {...},
    ///     (TelemetryDestinationStateDisabledParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<TelemetryDestinationStateEnabledParams, T> enabled,
        Func<TelemetryDestinationStateDisabledParams, T> disabled
    )
    {
        return this.Value switch
        {
            TelemetryDestinationStateEnabledParams value => enabled(value),
            TelemetryDestinationStateDisabledParams value => disabled(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of TelemetryDestinationStateParams"
            ),
        };
    }

    public static implicit operator TelemetryDestinationStateParams(
        TelemetryDestinationStateEnabledParams value
    ) => new(value);

    public static implicit operator TelemetryDestinationStateParams(
        TelemetryDestinationStateDisabledParams value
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
                "Data did not match any variant of TelemetryDestinationStateParams"
            );
        }
        this.Switch((enabled) => enabled.Validate(), (disabled) => disabled.Validate());
    }

    public virtual bool Equals(TelemetryDestinationStateParams? other) =>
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
            TelemetryDestinationStateEnabledParams _ => 0,
            TelemetryDestinationStateDisabledParams _ => 1,
            _ => -1,
        };
    }
}

sealed class TelemetryDestinationStateParamsConverter
    : JsonConverter<TelemetryDestinationStateParams>
{
    public override TelemetryDestinationStateParams? Read(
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
                        JsonSerializer.Deserialize<TelemetryDestinationStateEnabledParams>(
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
                        JsonSerializer.Deserialize<TelemetryDestinationStateDisabledParams>(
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
                return new TelemetryDestinationStateParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        TelemetryDestinationStateParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(TelemetryDestinationStateParamsTypeConverter))]
public enum TelemetryDestinationStateParamsType
{
    Enabled = 924343854,
    Disabled = 2068438255,
}

sealed class TelemetryDestinationStateParamsTypeConverter
    : JsonConverter<TelemetryDestinationStateParamsType>
{
    public override TelemetryDestinationStateParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enabled" => TelemetryDestinationStateParamsType.Enabled,
            "disabled" => TelemetryDestinationStateParamsType.Disabled,
            _ => (TelemetryDestinationStateParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TelemetryDestinationStateParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TelemetryDestinationStateParamsType.Enabled => "enabled",
                TelemetryDestinationStateParamsType.Disabled => "disabled",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
