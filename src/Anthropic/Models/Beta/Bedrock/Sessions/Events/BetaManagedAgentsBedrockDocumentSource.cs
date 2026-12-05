using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Union type for document source variants on Amazon Bedrock.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockDocumentSourceConverter))]
public record class BetaManagedAgentsBedrockDocumentSource : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string Data
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBase64DocumentSource x => x.Data,
                BetaManagedAgentsPlainTextDocumentSource x => x.Data,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "data"),
            };
        }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockDocumentSourceType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBase64DocumentSource _ =>
                    BetaManagedAgentsBedrockDocumentSourceType.Base64,
                BetaManagedAgentsPlainTextDocumentSource _ =>
                    BetaManagedAgentsBedrockDocumentSourceType.Text,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockDocumentSourceType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockDocumentSource(
        BetaManagedAgentsBase64DocumentSource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockDocumentSource(
        BetaManagedAgentsPlainTextDocumentSource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockDocumentSource(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBase64DocumentSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBase64(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBase64DocumentSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBase64([NotNullWhen(true)] out BetaManagedAgentsBase64DocumentSource? value)
    {
        value = this.Value as BetaManagedAgentsBase64DocumentSource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsPlainTextDocumentSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPlainText(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsPlainTextDocumentSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPlainText(
        [NotNullWhen(true)] out BetaManagedAgentsPlainTextDocumentSource? value
    )
    {
        value = this.Value as BetaManagedAgentsPlainTextDocumentSource;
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
    ///     (BetaManagedAgentsBase64DocumentSource value) =&gt; {...},
    ///     (BetaManagedAgentsPlainTextDocumentSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsBase64DocumentSource> base64,
        Action<BetaManagedAgentsPlainTextDocumentSource> plainText
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBase64DocumentSource value:
                base64(value);
                break;
            case BetaManagedAgentsPlainTextDocumentSource value:
                plainText(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockDocumentSource"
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
    ///     (BetaManagedAgentsBase64DocumentSource value) =&gt; {...},
    ///     (BetaManagedAgentsPlainTextDocumentSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsBase64DocumentSource, T> base64,
        Func<BetaManagedAgentsPlainTextDocumentSource, T> plainText
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsBase64DocumentSource value => base64(value),
            BetaManagedAgentsPlainTextDocumentSource value => plainText(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockDocumentSource"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockDocumentSource(
        BetaManagedAgentsBase64DocumentSource value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockDocumentSource(
        BetaManagedAgentsPlainTextDocumentSource value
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
                "Data did not match any variant of BetaManagedAgentsBedrockDocumentSource"
            );
        }
        this.Switch((base64) => base64.Validate(), (plainText) => plainText.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsBedrockDocumentSource? other) =>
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
            BetaManagedAgentsBase64DocumentSource _ => 0,
            BetaManagedAgentsPlainTextDocumentSource _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockDocumentSourceConverter
    : JsonConverter<BetaManagedAgentsBedrockDocumentSource>
{
    public override BetaManagedAgentsBedrockDocumentSource? Read(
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
            case "base64":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBase64DocumentSource>(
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
            case "text":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsPlainTextDocumentSource>(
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
                return new BetaManagedAgentsBedrockDocumentSource(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockDocumentSource value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockDocumentSourceTypeConverter))]
public enum BetaManagedAgentsBedrockDocumentSourceType
{
    Base64 = 1706223616,
    Text = 252610450,
}

sealed class BetaManagedAgentsBedrockDocumentSourceTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockDocumentSourceType>
{
    public override BetaManagedAgentsBedrockDocumentSourceType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "base64" => BetaManagedAgentsBedrockDocumentSourceType.Base64,
            "text" => BetaManagedAgentsBedrockDocumentSourceType.Text,
            _ => (BetaManagedAgentsBedrockDocumentSourceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockDocumentSourceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockDocumentSourceType.Base64 => "base64",
                BetaManagedAgentsBedrockDocumentSourceType.Text => "text",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
