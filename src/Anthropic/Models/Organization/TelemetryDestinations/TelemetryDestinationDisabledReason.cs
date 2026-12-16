using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// Why the destination is disabled: `caller` when a caller disabled it, or the reason
/// the API disabled it automatically (`sustained_failure`, `invalid_address`, or
/// `redirect`). Every automatic disable is reversible with an update that sets `state`
/// to `enabled`. An update that sets `disabled` on a destination that is already
/// disabled keeps its reason.
/// </summary>
[JsonConverter(typeof(TelemetryDestinationDisabledReasonConverter))]
public record class TelemetryDestinationDisabledReason : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, TelemetryDestinationDisabledReasonType> Type
    {
        get
        {
            return this.Value switch
            {
                TelemetryDestinationDisabledReasonCaller _ =>
                    TelemetryDestinationDisabledReasonType.Caller,
                TelemetryDestinationDisabledReasonSustainedFailure _ =>
                    TelemetryDestinationDisabledReasonType.SustainedFailure,
                TelemetryDestinationDisabledReasonInvalidAddress _ =>
                    TelemetryDestinationDisabledReasonType.InvalidAddress,
                TelemetryDestinationDisabledReasonRedirect _ =>
                    TelemetryDestinationDisabledReasonType.Redirect,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, TelemetryDestinationDisabledReasonType>
                >(this.Json, "type"),
            };
        }
    }

    public TelemetryDestinationDisabledReason(
        TelemetryDestinationDisabledReasonCaller value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationDisabledReason(
        TelemetryDestinationDisabledReasonSustainedFailure value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationDisabledReason(
        TelemetryDestinationDisabledReasonInvalidAddress value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationDisabledReason(
        TelemetryDestinationDisabledReasonRedirect value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationDisabledReason(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationDisabledReasonCaller"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCaller(out var value)) {
    ///     // `value` is of type `TelemetryDestinationDisabledReasonCaller`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCaller(
        [NotNullWhen(true)] out TelemetryDestinationDisabledReasonCaller? value
    )
    {
        value = this.Value as TelemetryDestinationDisabledReasonCaller;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationDisabledReasonSustainedFailure"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSustainedFailure(out var value)) {
    ///     // `value` is of type `TelemetryDestinationDisabledReasonSustainedFailure`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSustainedFailure(
        [NotNullWhen(true)] out TelemetryDestinationDisabledReasonSustainedFailure? value
    )
    {
        value = this.Value as TelemetryDestinationDisabledReasonSustainedFailure;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationDisabledReasonInvalidAddress"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvalidAddress(out var value)) {
    ///     // `value` is of type `TelemetryDestinationDisabledReasonInvalidAddress`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvalidAddress(
        [NotNullWhen(true)] out TelemetryDestinationDisabledReasonInvalidAddress? value
    )
    {
        value = this.Value as TelemetryDestinationDisabledReasonInvalidAddress;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationDisabledReasonRedirect"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRedirect(out var value)) {
    ///     // `value` is of type `TelemetryDestinationDisabledReasonRedirect`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRedirect(
        [NotNullWhen(true)] out TelemetryDestinationDisabledReasonRedirect? value
    )
    {
        value = this.Value as TelemetryDestinationDisabledReasonRedirect;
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
    ///     (TelemetryDestinationDisabledReasonCaller value) =&gt; {...},
    ///     (TelemetryDestinationDisabledReasonSustainedFailure value) =&gt; {...},
    ///     (TelemetryDestinationDisabledReasonInvalidAddress value) =&gt; {...},
    ///     (TelemetryDestinationDisabledReasonRedirect value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<TelemetryDestinationDisabledReasonCaller> caller,
        Action<TelemetryDestinationDisabledReasonSustainedFailure> sustainedFailure,
        Action<TelemetryDestinationDisabledReasonInvalidAddress> invalidAddress,
        Action<TelemetryDestinationDisabledReasonRedirect> redirect
    )
    {
        switch (this.Value)
        {
            case TelemetryDestinationDisabledReasonCaller value:
                caller(value);
                break;
            case TelemetryDestinationDisabledReasonSustainedFailure value:
                sustainedFailure(value);
                break;
            case TelemetryDestinationDisabledReasonInvalidAddress value:
                invalidAddress(value);
                break;
            case TelemetryDestinationDisabledReasonRedirect value:
                redirect(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of TelemetryDestinationDisabledReason"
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
    ///     (TelemetryDestinationDisabledReasonCaller value) =&gt; {...},
    ///     (TelemetryDestinationDisabledReasonSustainedFailure value) =&gt; {...},
    ///     (TelemetryDestinationDisabledReasonInvalidAddress value) =&gt; {...},
    ///     (TelemetryDestinationDisabledReasonRedirect value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<TelemetryDestinationDisabledReasonCaller, T> caller,
        Func<TelemetryDestinationDisabledReasonSustainedFailure, T> sustainedFailure,
        Func<TelemetryDestinationDisabledReasonInvalidAddress, T> invalidAddress,
        Func<TelemetryDestinationDisabledReasonRedirect, T> redirect
    )
    {
        return this.Value switch
        {
            TelemetryDestinationDisabledReasonCaller value => caller(value),
            TelemetryDestinationDisabledReasonSustainedFailure value => sustainedFailure(value),
            TelemetryDestinationDisabledReasonInvalidAddress value => invalidAddress(value),
            TelemetryDestinationDisabledReasonRedirect value => redirect(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of TelemetryDestinationDisabledReason"
            ),
        };
    }

    public static implicit operator TelemetryDestinationDisabledReason(
        TelemetryDestinationDisabledReasonCaller value
    ) => new(value);

    public static implicit operator TelemetryDestinationDisabledReason(
        TelemetryDestinationDisabledReasonSustainedFailure value
    ) => new(value);

    public static implicit operator TelemetryDestinationDisabledReason(
        TelemetryDestinationDisabledReasonInvalidAddress value
    ) => new(value);

    public static implicit operator TelemetryDestinationDisabledReason(
        TelemetryDestinationDisabledReasonRedirect value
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
                "Data did not match any variant of TelemetryDestinationDisabledReason"
            );
        }
        this.Switch(
            (caller) => caller.Validate(),
            (sustainedFailure) => sustainedFailure.Validate(),
            (invalidAddress) => invalidAddress.Validate(),
            (redirect) => redirect.Validate()
        );
    }

    public virtual bool Equals(TelemetryDestinationDisabledReason? other) =>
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
            TelemetryDestinationDisabledReasonCaller _ => 0,
            TelemetryDestinationDisabledReasonSustainedFailure _ => 1,
            TelemetryDestinationDisabledReasonInvalidAddress _ => 2,
            TelemetryDestinationDisabledReasonRedirect _ => 3,
            _ => -1,
        };
    }
}

sealed class TelemetryDestinationDisabledReasonConverter
    : JsonConverter<TelemetryDestinationDisabledReason>
{
    public override TelemetryDestinationDisabledReason? Read(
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
            case "caller":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<TelemetryDestinationDisabledReasonCaller>(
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
            case "sustained_failure":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<TelemetryDestinationDisabledReasonSustainedFailure>(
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
            case "invalid_address":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<TelemetryDestinationDisabledReasonInvalidAddress>(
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
            case "redirect":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<TelemetryDestinationDisabledReasonRedirect>(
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
                return new TelemetryDestinationDisabledReason(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        TelemetryDestinationDisabledReason value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(TelemetryDestinationDisabledReasonTypeConverter))]
public enum TelemetryDestinationDisabledReasonType
{
    Caller = 419254065,
    SustainedFailure = 444904973,
    InvalidAddress = 197566292,
    Redirect = 385520185,
}

sealed class TelemetryDestinationDisabledReasonTypeConverter
    : JsonConverter<TelemetryDestinationDisabledReasonType>
{
    public override TelemetryDestinationDisabledReasonType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "caller" => TelemetryDestinationDisabledReasonType.Caller,
            "sustained_failure" => TelemetryDestinationDisabledReasonType.SustainedFailure,
            "invalid_address" => TelemetryDestinationDisabledReasonType.InvalidAddress,
            "redirect" => TelemetryDestinationDisabledReasonType.Redirect,
            _ => (TelemetryDestinationDisabledReasonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TelemetryDestinationDisabledReasonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TelemetryDestinationDisabledReasonType.Caller => "caller",
                TelemetryDestinationDisabledReasonType.SustainedFailure => "sustained_failure",
                TelemetryDestinationDisabledReasonType.InvalidAddress => "invalid_address",
                TelemetryDestinationDisabledReasonType.Redirect => "redirect",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
