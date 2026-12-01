using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(MessageBetaContentBlockSourceContentConverter))]
public record class MessageBetaContentBlockSourceContent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, MessageBetaContentBlockSourceContentType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlockParam _ => MessageBetaContentBlockSourceContentType.Text,
                BetaImageBlockParam _ => MessageBetaContentBlockSourceContentType.Image,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, MessageBetaContentBlockSourceContentType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaCacheControlEphemeral? CacheControl
    {
        get
        {
            return this.Value switch
            {
                BetaTextBlockParam x => x.CacheControl,
                BetaImageBlockParam x => x.CacheControl,
                _ => WrappedJsonSerializer.GetNullableClassProperty<BetaCacheControlEphemeral>(
                    this.Json,
                    "cache_control"
                ),
            };
        }
    }

    public MessageBetaContentBlockSourceContent(
        BetaTextBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public MessageBetaContentBlockSourceContent(
        BetaImageBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public MessageBetaContentBlockSourceContent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTextBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTextBlockParam(out var value)) {
    ///     // `value` is of type `BetaTextBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTextBlockParam([NotNullWhen(true)] out BetaTextBlockParam? value)
    {
        value = this.Value as BetaTextBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaImageBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickImageBlockParam(out var value)) {
    ///     // `value` is of type `BetaImageBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickImageBlockParam([NotNullWhen(true)] out BetaImageBlockParam? value)
    {
        value = this.Value as BetaImageBlockParam;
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
    ///     (BetaTextBlockParam value) =&gt; {...},
    ///     (BetaImageBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaTextBlockParam> textBlockParam,
        System::Action<BetaImageBlockParam> imageBlockParam
    )
    {
        switch (this.Value)
        {
            case BetaTextBlockParam value:
                textBlockParam(value);
                break;
            case BetaImageBlockParam value:
                imageBlockParam(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of MessageBetaContentBlockSourceContent"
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
    ///     (BetaTextBlockParam value) =&gt; {...},
    ///     (BetaImageBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaTextBlockParam, T> textBlockParam,
        System::Func<BetaImageBlockParam, T> imageBlockParam
    )
    {
        return this.Value switch
        {
            BetaTextBlockParam value => textBlockParam(value),
            BetaImageBlockParam value => imageBlockParam(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of MessageBetaContentBlockSourceContent"
            ),
        };
    }

    public static implicit operator MessageBetaContentBlockSourceContent(
        BetaTextBlockParam value
    ) => new(value);

    public static implicit operator MessageBetaContentBlockSourceContent(
        BetaImageBlockParam value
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
                "Data did not match any variant of MessageBetaContentBlockSourceContent"
            );
        }
        this.Switch(
            (textBlockParam) => textBlockParam.Validate(),
            (imageBlockParam) => imageBlockParam.Validate()
        );
    }

    public virtual bool Equals(MessageBetaContentBlockSourceContent? other) =>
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
            BetaTextBlockParam _ => 0,
            BetaImageBlockParam _ => 1,
            _ => -1,
        };
    }
}

sealed class MessageBetaContentBlockSourceContentConverter
    : JsonConverter<MessageBetaContentBlockSourceContent>
{
    public override MessageBetaContentBlockSourceContent? Read(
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
            case "text":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaTextBlockParam>(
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
            case "image":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaImageBlockParam>(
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
                return new MessageBetaContentBlockSourceContent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        MessageBetaContentBlockSourceContent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(MessageBetaContentBlockSourceContentTypeConverter))]
public enum MessageBetaContentBlockSourceContentType
{
    Text = 0,
    Image = 1,
}

sealed class MessageBetaContentBlockSourceContentTypeConverter
    : JsonConverter<MessageBetaContentBlockSourceContentType>
{
    public override MessageBetaContentBlockSourceContentType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text" => MessageBetaContentBlockSourceContentType.Text,
            "image" => MessageBetaContentBlockSourceContentType.Image,
            _ => (MessageBetaContentBlockSourceContentType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MessageBetaContentBlockSourceContentType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MessageBetaContentBlockSourceContentType.Text => "text",
                MessageBetaContentBlockSourceContentType.Image => "image",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
