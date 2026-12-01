using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// An answer to an MCP server's request.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockMcpElicitationResponseConverter))]
public record class BetaManagedAgentsBedrockMcpElicitationResponse : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationResponseType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockMcpElicitationAccept _ =>
                    BetaManagedAgentsBedrockMcpElicitationResponseType.Accept,
                BetaManagedAgentsBedrockMcpElicitationDecline _ =>
                    BetaManagedAgentsBedrockMcpElicitationResponseType.Decline,
                BetaManagedAgentsBedrockMcpElicitationCancel _ =>
                    BetaManagedAgentsBedrockMcpElicitationResponseType.Cancel,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationResponseType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockMcpElicitationResponse(
        BetaManagedAgentsBedrockMcpElicitationAccept value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockMcpElicitationResponse(
        BetaManagedAgentsBedrockMcpElicitationDecline value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockMcpElicitationResponse(
        BetaManagedAgentsBedrockMcpElicitationCancel value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockMcpElicitationResponse(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockMcpElicitationAccept"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAccept(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockMcpElicitationAccept`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAccept(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockMcpElicitationAccept? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockMcpElicitationAccept;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockMcpElicitationDecline"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDecline(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockMcpElicitationDecline`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDecline(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockMcpElicitationDecline? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockMcpElicitationDecline;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockMcpElicitationCancel"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCancel(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockMcpElicitationCancel`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCancel(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockMcpElicitationCancel? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockMcpElicitationCancel;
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
    ///     (BetaManagedAgentsBedrockMcpElicitationAccept value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockMcpElicitationDecline value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockMcpElicitationCancel value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsBedrockMcpElicitationAccept> accept,
        Action<BetaManagedAgentsBedrockMcpElicitationDecline> decline,
        Action<BetaManagedAgentsBedrockMcpElicitationCancel> cancel
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBedrockMcpElicitationAccept value:
                accept(value);
                break;
            case BetaManagedAgentsBedrockMcpElicitationDecline value:
                decline(value);
                break;
            case BetaManagedAgentsBedrockMcpElicitationCancel value:
                cancel(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockMcpElicitationResponse"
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
    ///     (BetaManagedAgentsBedrockMcpElicitationAccept value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockMcpElicitationDecline value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockMcpElicitationCancel value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsBedrockMcpElicitationAccept, T> accept,
        Func<BetaManagedAgentsBedrockMcpElicitationDecline, T> decline,
        Func<BetaManagedAgentsBedrockMcpElicitationCancel, T> cancel
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsBedrockMcpElicitationAccept value => accept(value),
            BetaManagedAgentsBedrockMcpElicitationDecline value => decline(value),
            BetaManagedAgentsBedrockMcpElicitationCancel value => cancel(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockMcpElicitationResponse"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockMcpElicitationResponse(
        BetaManagedAgentsBedrockMcpElicitationAccept value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockMcpElicitationResponse(
        BetaManagedAgentsBedrockMcpElicitationDecline value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockMcpElicitationResponse(
        BetaManagedAgentsBedrockMcpElicitationCancel value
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
                "Data did not match any variant of BetaManagedAgentsBedrockMcpElicitationResponse"
            );
        }
        this.Switch(
            (accept) => accept.Validate(),
            (decline) => decline.Validate(),
            (cancel) => cancel.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsBedrockMcpElicitationResponse? other) =>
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
            BetaManagedAgentsBedrockMcpElicitationAccept _ => 0,
            BetaManagedAgentsBedrockMcpElicitationDecline _ => 1,
            BetaManagedAgentsBedrockMcpElicitationCancel _ => 2,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockMcpElicitationResponseConverter
    : JsonConverter<BetaManagedAgentsBedrockMcpElicitationResponse>
{
    public override BetaManagedAgentsBedrockMcpElicitationResponse? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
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
            case "accept":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationAccept>(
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
            case "decline":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationDecline>(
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
            case "cancel":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationCancel>(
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
                return new BetaManagedAgentsBedrockMcpElicitationResponse(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockMcpElicitationResponse value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockMcpElicitationResponseTypeConverter))]
public enum BetaManagedAgentsBedrockMcpElicitationResponseType
{
    Accept = 399992992,
    Decline = 1742441574,
    Cancel = 759269519,
}

sealed class BetaManagedAgentsBedrockMcpElicitationResponseTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockMcpElicitationResponseType>
{
    public override BetaManagedAgentsBedrockMcpElicitationResponseType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "accept" => BetaManagedAgentsBedrockMcpElicitationResponseType.Accept,
            "decline" => BetaManagedAgentsBedrockMcpElicitationResponseType.Decline,
            "cancel" => BetaManagedAgentsBedrockMcpElicitationResponseType.Cancel,
            _ => (BetaManagedAgentsBedrockMcpElicitationResponseType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockMcpElicitationResponseType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockMcpElicitationResponseType.Accept => "accept",
                BetaManagedAgentsBedrockMcpElicitationResponseType.Decline => "decline",
                BetaManagedAgentsBedrockMcpElicitationResponseType.Cancel => "cancel",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
