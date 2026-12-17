using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// Content block in a tool result. Can be `text`, `image`, `document`, or `search_result`.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsMcpSkillReadContentConverter))]
public record class BetaManagedAgentsMcpSkillReadContent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsMcpSkillReadContentType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsTextBlock _ => BetaManagedAgentsMcpSkillReadContentType.Text,
                BetaManagedAgentsImageBlock _ => BetaManagedAgentsMcpSkillReadContentType.Image,
                BetaManagedAgentsDocumentBlock _ =>
                    BetaManagedAgentsMcpSkillReadContentType.Document,
                BetaManagedAgentsSearchResultBlock _ =>
                    BetaManagedAgentsMcpSkillReadContentType.SearchResult,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsMcpSkillReadContentType>
                >(this.Json, "type"),
            };
        }
    }

    public string? Title
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsTextBlock _ => null,
                BetaManagedAgentsImageBlock _ => null,
                BetaManagedAgentsDocumentBlock x => x.Title,
                BetaManagedAgentsSearchResultBlock x => x.Title,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "title"),
            };
        }
    }

    public BetaManagedAgentsMcpSkillReadContent(
        BetaManagedAgentsTextBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMcpSkillReadContent(
        BetaManagedAgentsImageBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMcpSkillReadContent(
        BetaManagedAgentsDocumentBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMcpSkillReadContent(
        BetaManagedAgentsSearchResultBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMcpSkillReadContent(JsonElement element)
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
    /// if (instance.TryPickTextBlock(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsTextBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTextBlock([NotNullWhen(true)] out BetaManagedAgentsTextBlock? value)
    {
        value = this.Value as BetaManagedAgentsTextBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsImageBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickImageBlock(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsImageBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickImageBlock([NotNullWhen(true)] out BetaManagedAgentsImageBlock? value)
    {
        value = this.Value as BetaManagedAgentsImageBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsDocumentBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDocumentBlock(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsDocumentBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDocumentBlock([NotNullWhen(true)] out BetaManagedAgentsDocumentBlock? value)
    {
        value = this.Value as BetaManagedAgentsDocumentBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSearchResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSearchResultBlock(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSearchResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSearchResultBlock(
        [NotNullWhen(true)] out BetaManagedAgentsSearchResultBlock? value
    )
    {
        value = this.Value as BetaManagedAgentsSearchResultBlock;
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
    ///     (BetaManagedAgentsImageBlock value) =&gt; {...},
    ///     (BetaManagedAgentsDocumentBlock value) =&gt; {...},
    ///     (BetaManagedAgentsSearchResultBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsTextBlock> textBlock,
        Action<BetaManagedAgentsImageBlock> imageBlock,
        Action<BetaManagedAgentsDocumentBlock> documentBlock,
        Action<BetaManagedAgentsSearchResultBlock> searchResultBlock
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsTextBlock value:
                textBlock(value);
                break;
            case BetaManagedAgentsImageBlock value:
                imageBlock(value);
                break;
            case BetaManagedAgentsDocumentBlock value:
                documentBlock(value);
                break;
            case BetaManagedAgentsSearchResultBlock value:
                searchResultBlock(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsMcpSkillReadContent"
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
    ///     (BetaManagedAgentsImageBlock value) =&gt; {...},
    ///     (BetaManagedAgentsDocumentBlock value) =&gt; {...},
    ///     (BetaManagedAgentsSearchResultBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsTextBlock, T> textBlock,
        Func<BetaManagedAgentsImageBlock, T> imageBlock,
        Func<BetaManagedAgentsDocumentBlock, T> documentBlock,
        Func<BetaManagedAgentsSearchResultBlock, T> searchResultBlock
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsTextBlock value => textBlock(value),
            BetaManagedAgentsImageBlock value => imageBlock(value),
            BetaManagedAgentsDocumentBlock value => documentBlock(value),
            BetaManagedAgentsSearchResultBlock value => searchResultBlock(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsMcpSkillReadContent"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsMcpSkillReadContent(
        BetaManagedAgentsTextBlock value
    ) => new(value);

    public static implicit operator BetaManagedAgentsMcpSkillReadContent(
        BetaManagedAgentsImageBlock value
    ) => new(value);

    public static implicit operator BetaManagedAgentsMcpSkillReadContent(
        BetaManagedAgentsDocumentBlock value
    ) => new(value);

    public static implicit operator BetaManagedAgentsMcpSkillReadContent(
        BetaManagedAgentsSearchResultBlock value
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
                "Data did not match any variant of BetaManagedAgentsMcpSkillReadContent"
            );
        }
        this.Switch(
            (textBlock) => textBlock.Validate(),
            (imageBlock) => imageBlock.Validate(),
            (documentBlock) => documentBlock.Validate(),
            (searchResultBlock) => searchResultBlock.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsMcpSkillReadContent? other) =>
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
            BetaManagedAgentsImageBlock _ => 1,
            BetaManagedAgentsDocumentBlock _ => 2,
            BetaManagedAgentsSearchResultBlock _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsMcpSkillReadContentConverter
    : JsonConverter<BetaManagedAgentsMcpSkillReadContent>
{
    public override BetaManagedAgentsMcpSkillReadContent? Read(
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
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsImageBlock>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsDocumentBlock>(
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
            case "search_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSearchResultBlock>(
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
                return new BetaManagedAgentsMcpSkillReadContent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMcpSkillReadContent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsMcpSkillReadContentTypeConverter))]
public enum BetaManagedAgentsMcpSkillReadContentType
{
    Text = 252610450,
    Image = 1476211389,
    Document = 844515120,
    SearchResult = 44596033,
}

sealed class BetaManagedAgentsMcpSkillReadContentTypeConverter
    : JsonConverter<BetaManagedAgentsMcpSkillReadContentType>
{
    public override BetaManagedAgentsMcpSkillReadContentType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text" => BetaManagedAgentsMcpSkillReadContentType.Text,
            "image" => BetaManagedAgentsMcpSkillReadContentType.Image,
            "document" => BetaManagedAgentsMcpSkillReadContentType.Document,
            "search_result" => BetaManagedAgentsMcpSkillReadContentType.SearchResult,
            _ => (BetaManagedAgentsMcpSkillReadContentType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMcpSkillReadContentType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsMcpSkillReadContentType.Text => "text",
                BetaManagedAgentsMcpSkillReadContentType.Image => "image",
                BetaManagedAgentsMcpSkillReadContentType.Document => "document",
                BetaManagedAgentsMcpSkillReadContentType.SearchResult => "search_result",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
