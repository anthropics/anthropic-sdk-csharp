using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages.Batches;

/// <summary>
/// Processing result for this request.
///
/// <para>Contains a Message output if processing was successful, an error response
/// if processing failed, or the reason why processing was not attempted, such as
/// cancellation or expiration.</para>
/// </summary>
[JsonConverter(typeof(BetaMessageBatchResultConverter))]
public record class BetaMessageBatchResult : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaMessageBatchResultType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaMessageBatchSucceededResult _ => BetaMessageBatchResultType.Succeeded,
                BetaMessageBatchErroredResult _ => BetaMessageBatchResultType.Errored,
                BetaMessageBatchCanceledResult _ => BetaMessageBatchResultType.Canceled,
                BetaMessageBatchExpiredResult _ => BetaMessageBatchResultType.Expired,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaMessageBatchResultType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaMessageBatchResult(
        BetaMessageBatchSucceededResult value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaMessageBatchResult(BetaMessageBatchErroredResult value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaMessageBatchResult(BetaMessageBatchCanceledResult value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaMessageBatchResult(BetaMessageBatchExpiredResult value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaMessageBatchResult(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMessageBatchSucceededResult"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSucceeded(out var value)) {
    ///     // `value` is of type `BetaMessageBatchSucceededResult`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSucceeded([NotNullWhen(true)] out BetaMessageBatchSucceededResult? value)
    {
        value = this.Value as BetaMessageBatchSucceededResult;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMessageBatchErroredResult"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickErrored(out var value)) {
    ///     // `value` is of type `BetaMessageBatchErroredResult`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickErrored([NotNullWhen(true)] out BetaMessageBatchErroredResult? value)
    {
        value = this.Value as BetaMessageBatchErroredResult;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMessageBatchCanceledResult"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCanceled(out var value)) {
    ///     // `value` is of type `BetaMessageBatchCanceledResult`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCanceled([NotNullWhen(true)] out BetaMessageBatchCanceledResult? value)
    {
        value = this.Value as BetaMessageBatchCanceledResult;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMessageBatchExpiredResult"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickExpired(out var value)) {
    ///     // `value` is of type `BetaMessageBatchExpiredResult`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickExpired([NotNullWhen(true)] out BetaMessageBatchExpiredResult? value)
    {
        value = this.Value as BetaMessageBatchExpiredResult;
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
    ///     (BetaMessageBatchSucceededResult value) =&gt; {...},
    ///     (BetaMessageBatchErroredResult value) =&gt; {...},
    ///     (BetaMessageBatchCanceledResult value) =&gt; {...},
    ///     (BetaMessageBatchExpiredResult value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaMessageBatchSucceededResult> succeeded,
        System::Action<BetaMessageBatchErroredResult> errored,
        System::Action<BetaMessageBatchCanceledResult> canceled,
        System::Action<BetaMessageBatchExpiredResult> expired
    )
    {
        switch (this.Value)
        {
            case BetaMessageBatchSucceededResult value:
                succeeded(value);
                break;
            case BetaMessageBatchErroredResult value:
                errored(value);
                break;
            case BetaMessageBatchCanceledResult value:
                canceled(value);
                break;
            case BetaMessageBatchExpiredResult value:
                expired(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaMessageBatchResult"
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
    ///     (BetaMessageBatchSucceededResult value) =&gt; {...},
    ///     (BetaMessageBatchErroredResult value) =&gt; {...},
    ///     (BetaMessageBatchCanceledResult value) =&gt; {...},
    ///     (BetaMessageBatchExpiredResult value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaMessageBatchSucceededResult, T> succeeded,
        System::Func<BetaMessageBatchErroredResult, T> errored,
        System::Func<BetaMessageBatchCanceledResult, T> canceled,
        System::Func<BetaMessageBatchExpiredResult, T> expired
    )
    {
        return this.Value switch
        {
            BetaMessageBatchSucceededResult value => succeeded(value),
            BetaMessageBatchErroredResult value => errored(value),
            BetaMessageBatchCanceledResult value => canceled(value),
            BetaMessageBatchExpiredResult value => expired(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaMessageBatchResult"
            ),
        };
    }

    public static implicit operator BetaMessageBatchResult(BetaMessageBatchSucceededResult value) =>
        new(value);

    public static implicit operator BetaMessageBatchResult(BetaMessageBatchErroredResult value) =>
        new(value);

    public static implicit operator BetaMessageBatchResult(BetaMessageBatchCanceledResult value) =>
        new(value);

    public static implicit operator BetaMessageBatchResult(BetaMessageBatchExpiredResult value) =>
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
                "Data did not match any variant of BetaMessageBatchResult"
            );
        }
        this.Switch(
            (succeeded) => succeeded.Validate(),
            (errored) => errored.Validate(),
            (canceled) => canceled.Validate(),
            (expired) => expired.Validate()
        );
    }

    public virtual bool Equals(BetaMessageBatchResult? other) =>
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
            BetaMessageBatchSucceededResult _ => 0,
            BetaMessageBatchErroredResult _ => 1,
            BetaMessageBatchCanceledResult _ => 2,
            BetaMessageBatchExpiredResult _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaMessageBatchResultConverter : JsonConverter<BetaMessageBatchResult>
{
    public override BetaMessageBatchResult? Read(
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
            case "succeeded":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaMessageBatchSucceededResult>(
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
            case "errored":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaMessageBatchErroredResult>(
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
            case "canceled":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaMessageBatchCanceledResult>(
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
            case "expired":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaMessageBatchExpiredResult>(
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
                return new BetaMessageBatchResult(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaMessageBatchResult value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaMessageBatchResultTypeConverter))]
public enum BetaMessageBatchResultType
{
    Succeeded = 0,
    Errored = 1,
    Canceled = 2,
    Expired = 3,
}

sealed class BetaMessageBatchResultTypeConverter : JsonConverter<BetaMessageBatchResultType>
{
    public override BetaMessageBatchResultType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "succeeded" => BetaMessageBatchResultType.Succeeded,
            "errored" => BetaMessageBatchResultType.Errored,
            "canceled" => BetaMessageBatchResultType.Canceled,
            "expired" => BetaMessageBatchResultType.Expired,
            _ => (BetaMessageBatchResultType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaMessageBatchResultType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaMessageBatchResultType.Succeeded => "succeeded",
                BetaMessageBatchResultType.Errored => "errored",
                BetaMessageBatchResultType.Canceled => "canceled",
                BetaMessageBatchResultType.Expired => "expired",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
