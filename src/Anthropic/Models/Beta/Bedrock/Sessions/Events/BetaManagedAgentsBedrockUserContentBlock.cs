using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Content block in a user message. Can be `text`, `image`, or `document`.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockUserContentBlockConverter))]
public record class BetaManagedAgentsBedrockUserContentBlock : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockUserContentBlockType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsTextBlock _ => BetaManagedAgentsBedrockUserContentBlockType.Text,
                BetaManagedAgentsBedrockImageBlock _ =>
                    BetaManagedAgentsBedrockUserContentBlockType.Image,
                BetaManagedAgentsBedrockDocumentBlock _ =>
                    BetaManagedAgentsBedrockUserContentBlockType.Document,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockUserContentBlockType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockUserContentBlock(
        BetaManagedAgentsTextBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockUserContentBlock(
        BetaManagedAgentsBedrockImageBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockUserContentBlock(
        BetaManagedAgentsBedrockDocumentBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockUserContentBlock(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsTextBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickText(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsTextBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickText([NotNullWhen(true)] out BetaManagedAgentsTextBlock? value)
    {
        value = this.Value as BetaManagedAgentsTextBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockImageBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickImage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockImageBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickImage([NotNullWhen(true)] out BetaManagedAgentsBedrockImageBlock? value)
    {
        value = this.Value as BetaManagedAgentsBedrockImageBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockDocumentBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDocument(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockDocumentBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDocument(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockDocumentBlock? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockDocumentBlock;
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
    ///     (BetaManagedAgentsTextBlock value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockImageBlock value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockDocumentBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsTextBlock> text,
        Action<BetaManagedAgentsBedrockImageBlock> image,
        Action<BetaManagedAgentsBedrockDocumentBlock> document
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsTextBlock value:
                text(value);
                break;
            case BetaManagedAgentsBedrockImageBlock value:
                image(value);
                break;
            case BetaManagedAgentsBedrockDocumentBlock value:
                document(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockUserContentBlock"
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
    ///     (BetaManagedAgentsTextBlock value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockImageBlock value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockDocumentBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsTextBlock, T> text,
        Func<BetaManagedAgentsBedrockImageBlock, T> image,
        Func<BetaManagedAgentsBedrockDocumentBlock, T> document
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsTextBlock value => text(value),
            BetaManagedAgentsBedrockImageBlock value => image(value),
            BetaManagedAgentsBedrockDocumentBlock value => document(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockUserContentBlock"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockUserContentBlock(
        BetaManagedAgentsTextBlock value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockUserContentBlock(
        BetaManagedAgentsBedrockImageBlock value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockUserContentBlock(
        BetaManagedAgentsBedrockDocumentBlock value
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
                "Data did not match any variant of BetaManagedAgentsBedrockUserContentBlock"
            );
        }
        this.Switch(
            (text) => text.Validate(),
            (image) => image.Validate(),
            (document) => document.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsBedrockUserContentBlock? other) =>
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
            BetaManagedAgentsTextBlock _ => 0,
            BetaManagedAgentsBedrockImageBlock _ => 1,
            BetaManagedAgentsBedrockDocumentBlock _ => 2,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockUserContentBlockConverter
    : JsonConverter<BetaManagedAgentsBedrockUserContentBlock>
{
    public override BetaManagedAgentsBedrockUserContentBlock? Read(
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
            case "text":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsTextBlock>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockImageBlock>(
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
            case "document":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockDocumentBlock>(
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
                return new BetaManagedAgentsBedrockUserContentBlock(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockUserContentBlock value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockUserContentBlockTypeConverter))]
public enum BetaManagedAgentsBedrockUserContentBlockType
{
    Text = 252610450,
    Image = 1476211389,
    Document = 844515120,
}

sealed class BetaManagedAgentsBedrockUserContentBlockTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockUserContentBlockType>
{
    public override BetaManagedAgentsBedrockUserContentBlockType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text" => BetaManagedAgentsBedrockUserContentBlockType.Text,
            "image" => BetaManagedAgentsBedrockUserContentBlockType.Image,
            "document" => BetaManagedAgentsBedrockUserContentBlockType.Document,
            _ => (BetaManagedAgentsBedrockUserContentBlockType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockUserContentBlockType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockUserContentBlockType.Text => "text",
                BetaManagedAgentsBedrockUserContentBlockType.Image => "image",
                BetaManagedAgentsBedrockUserContentBlockType.Document => "document",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
