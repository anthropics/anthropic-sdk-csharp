using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// The outcome of a test: `success`, or `failure` with the reason.
/// </summary>
[JsonConverter(typeof(TelemetryDestinationTestResultConverter))]
public record class TelemetryDestinationTestResult : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, TelemetryDestinationTestResultType> Type
    {
        get
        {
            return this.Value switch
            {
                TelemetryDestinationTestSuccess _ => TelemetryDestinationTestResultType.Success,
                TelemetryDestinationTestFailure _ => TelemetryDestinationTestResultType.Failure,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, TelemetryDestinationTestResultType>
                >(this.Json, "type"),
            };
        }
    }

    public TelemetryDestinationTestResult(
        TelemetryDestinationTestSuccess value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationTestResult(
        TelemetryDestinationTestFailure value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationTestResult(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationTestSuccess"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSuccess(out var value)) {
    ///     // `value` is of type `TelemetryDestinationTestSuccess`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSuccess([NotNullWhen(true)] out TelemetryDestinationTestSuccess? value)
    {
        value = this.Value as TelemetryDestinationTestSuccess;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationTestFailure"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFailure(out var value)) {
    ///     // `value` is of type `TelemetryDestinationTestFailure`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFailure([NotNullWhen(true)] out TelemetryDestinationTestFailure? value)
    {
        value = this.Value as TelemetryDestinationTestFailure;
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
    ///     (TelemetryDestinationTestSuccess value) =&gt; {...},
    ///     (TelemetryDestinationTestFailure value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<TelemetryDestinationTestSuccess> success,
        Action<TelemetryDestinationTestFailure> failure
    )
    {
        switch (this.Value)
        {
            case TelemetryDestinationTestSuccess value:
                success(value);
                break;
            case TelemetryDestinationTestFailure value:
                failure(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of TelemetryDestinationTestResult"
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
    ///     (TelemetryDestinationTestSuccess value) =&gt; {...},
    ///     (TelemetryDestinationTestFailure value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<TelemetryDestinationTestSuccess, T> success,
        Func<TelemetryDestinationTestFailure, T> failure
    )
    {
        return this.Value switch
        {
            TelemetryDestinationTestSuccess value => success(value),
            TelemetryDestinationTestFailure value => failure(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of TelemetryDestinationTestResult"
            ),
        };
    }

    public static implicit operator TelemetryDestinationTestResult(
        TelemetryDestinationTestSuccess value
    ) => new(value);

    public static implicit operator TelemetryDestinationTestResult(
        TelemetryDestinationTestFailure value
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
                "Data did not match any variant of TelemetryDestinationTestResult"
            );
        }
        this.Switch((success) => success.Validate(), (failure) => failure.Validate());
    }

    public virtual bool Equals(TelemetryDestinationTestResult? other) =>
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
            TelemetryDestinationTestSuccess _ => 0,
            TelemetryDestinationTestFailure _ => 1,
            _ => -1,
        };
    }
}

sealed class TelemetryDestinationTestResultConverter : JsonConverter<TelemetryDestinationTestResult>
{
    public override TelemetryDestinationTestResult? Read(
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
            case "success":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<TelemetryDestinationTestSuccess>(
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
            case "failure":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<TelemetryDestinationTestFailure>(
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
                return new TelemetryDestinationTestResult(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        TelemetryDestinationTestResult value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(TelemetryDestinationTestResultTypeConverter))]
public enum TelemetryDestinationTestResultType
{
    Success = 880005964,
    Failure = 404937444,
}

sealed class TelemetryDestinationTestResultTypeConverter
    : JsonConverter<TelemetryDestinationTestResultType>
{
    public override TelemetryDestinationTestResultType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "success" => TelemetryDestinationTestResultType.Success,
            "failure" => TelemetryDestinationTestResultType.Failure,
            _ => (TelemetryDestinationTestResultType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TelemetryDestinationTestResultType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TelemetryDestinationTestResultType.Success => "success",
                TelemetryDestinationTestResultType.Failure => "failure",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
