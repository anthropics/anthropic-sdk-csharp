using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// A request from an MCP server to the person who created the session.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockMcpElicitationRequestConverter))]
public record class BetaManagedAgentsBedrockMcpElicitationRequest : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationRequestType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockMcpElicitationUrlRequest _ =>
                    BetaManagedAgentsBedrockMcpElicitationRequestType.Url,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationRequestType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockMcpElicitationRequest(
        BetaManagedAgentsBedrockMcpElicitationUrlRequest value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockMcpElicitationRequest(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockMcpElicitationUrlRequest"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUrl(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockMcpElicitationUrlRequest`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUrl(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockMcpElicitationUrlRequest? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockMcpElicitationUrlRequest;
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
    ///     (BetaManagedAgentsBedrockMcpElicitationUrlRequest value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<BetaManagedAgentsBedrockMcpElicitationUrlRequest> url)
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBedrockMcpElicitationUrlRequest value:
                url(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockMcpElicitationRequest"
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
    ///     (BetaManagedAgentsBedrockMcpElicitationUrlRequest value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<BetaManagedAgentsBedrockMcpElicitationUrlRequest, T> url)
    {
        return this.Value switch
        {
            BetaManagedAgentsBedrockMcpElicitationUrlRequest value => url(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockMcpElicitationRequest"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockMcpElicitationRequest(
        BetaManagedAgentsBedrockMcpElicitationUrlRequest value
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
                "Data did not match any variant of BetaManagedAgentsBedrockMcpElicitationRequest"
            );
        }
        this.Switch((url) => url.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsBedrockMcpElicitationRequest? other) =>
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
            BetaManagedAgentsBedrockMcpElicitationUrlRequest _ => 0,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockMcpElicitationRequestConverter
    : JsonConverter<BetaManagedAgentsBedrockMcpElicitationRequest>
{
    public override BetaManagedAgentsBedrockMcpElicitationRequest? Read(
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
            case "url":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationUrlRequest>(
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
                return new BetaManagedAgentsBedrockMcpElicitationRequest(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockMcpElicitationRequest value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockMcpElicitationRequestTypeConverter))]
public enum BetaManagedAgentsBedrockMcpElicitationRequestType
{
    Url = 1415020059,
}

sealed class BetaManagedAgentsBedrockMcpElicitationRequestTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockMcpElicitationRequestType>
{
    public override BetaManagedAgentsBedrockMcpElicitationRequestType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "url" => BetaManagedAgentsBedrockMcpElicitationRequestType.Url,
            _ => (BetaManagedAgentsBedrockMcpElicitationRequestType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockMcpElicitationRequestType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockMcpElicitationRequestType.Url => "url",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
