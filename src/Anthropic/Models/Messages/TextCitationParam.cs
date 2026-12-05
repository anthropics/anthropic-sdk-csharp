using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Messages;

[JsonConverter(typeof(TextCitationParamConverter))]
public record class TextCitationParam : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string CitedText
    {
        get
        {
            return this.Value switch
            {
                CitationCharLocationParam x => x.CitedText,
                CitationPageLocationParam x => x.CitedText,
                CitationContentBlockLocationParam x => x.CitedText,
                CitationWebSearchResultLocationParam x => x.CitedText,
                CitationSearchResultLocationParam x => x.CitedText,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "cited_text"),
            };
        }
    }

    public long? DocumentIndex
    {
        get
        {
            return this.Value switch
            {
                CitationCharLocationParam x => x.DocumentIndex,
                CitationPageLocationParam x => x.DocumentIndex,
                CitationContentBlockLocationParam x => x.DocumentIndex,
                CitationWebSearchResultLocationParam _ => null,
                CitationSearchResultLocationParam _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(
                    this.Json,
                    "document_index"
                ),
            };
        }
    }

    public string? DocumentTitle
    {
        get
        {
            return this.Value switch
            {
                CitationCharLocationParam x => x.DocumentTitle,
                CitationPageLocationParam x => x.DocumentTitle,
                CitationContentBlockLocationParam x => x.DocumentTitle,
                CitationWebSearchResultLocationParam _ => null,
                CitationSearchResultLocationParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "document_title"
                ),
            };
        }
    }

    public ApiEnum<string, TextCitationParamType> Type
    {
        get
        {
            return this.Value switch
            {
                CitationCharLocationParam _ => TextCitationParamType.CharLocation,
                CitationPageLocationParam _ => TextCitationParamType.PageLocation,
                CitationContentBlockLocationParam _ => TextCitationParamType.ContentBlockLocation,
                CitationWebSearchResultLocationParam _ =>
                    TextCitationParamType.WebSearchResultLocation,
                CitationSearchResultLocationParam _ => TextCitationParamType.SearchResultLocation,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, TextCitationParamType>
                >(this.Json, "type"),
            };
        }
    }

    public long? EndBlockIndex
    {
        get
        {
            return this.Value switch
            {
                CitationCharLocationParam _ => null,
                CitationPageLocationParam _ => null,
                CitationContentBlockLocationParam x => x.EndBlockIndex,
                CitationWebSearchResultLocationParam _ => null,
                CitationSearchResultLocationParam x => x.EndBlockIndex,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(
                    this.Json,
                    "end_block_index"
                ),
            };
        }
    }

    public long? StartBlockIndex
    {
        get
        {
            return this.Value switch
            {
                CitationCharLocationParam _ => null,
                CitationPageLocationParam _ => null,
                CitationContentBlockLocationParam x => x.StartBlockIndex,
                CitationWebSearchResultLocationParam _ => null,
                CitationSearchResultLocationParam x => x.StartBlockIndex,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(
                    this.Json,
                    "start_block_index"
                ),
            };
        }
    }

    public string? Title
    {
        get
        {
            return this.Value switch
            {
                CitationCharLocationParam _ => null,
                CitationPageLocationParam _ => null,
                CitationContentBlockLocationParam _ => null,
                CitationWebSearchResultLocationParam x => x.Title,
                CitationSearchResultLocationParam x => x.Title,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "title"),
            };
        }
    }

    public TextCitationParam(CitationCharLocationParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TextCitationParam(CitationPageLocationParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TextCitationParam(CitationContentBlockLocationParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TextCitationParam(
        CitationWebSearchResultLocationParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TextCitationParam(CitationSearchResultLocationParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TextCitationParam(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CitationCharLocationParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCitationCharLocation(out var value)) {
    ///     // `value` is of type `CitationCharLocationParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCitationCharLocation(
        [NotNullWhen(true)] out CitationCharLocationParam? value
    )
    {
        value = this.Value as CitationCharLocationParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CitationPageLocationParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCitationPageLocation(out var value)) {
    ///     // `value` is of type `CitationPageLocationParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCitationPageLocation(
        [NotNullWhen(true)] out CitationPageLocationParam? value
    )
    {
        value = this.Value as CitationPageLocationParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CitationContentBlockLocationParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCitationContentBlockLocation(out var value)) {
    ///     // `value` is of type `CitationContentBlockLocationParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCitationContentBlockLocation(
        [NotNullWhen(true)] out CitationContentBlockLocationParam? value
    )
    {
        value = this.Value as CitationContentBlockLocationParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CitationWebSearchResultLocationParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCitationWebSearchResultLocation(out var value)) {
    ///     // `value` is of type `CitationWebSearchResultLocationParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCitationWebSearchResultLocation(
        [NotNullWhen(true)] out CitationWebSearchResultLocationParam? value
    )
    {
        value = this.Value as CitationWebSearchResultLocationParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CitationSearchResultLocationParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCitationSearchResultLocation(out var value)) {
    ///     // `value` is of type `CitationSearchResultLocationParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCitationSearchResultLocation(
        [NotNullWhen(true)] out CitationSearchResultLocationParam? value
    )
    {
        value = this.Value as CitationSearchResultLocationParam;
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
    ///     (CitationCharLocationParam value) =&gt; {...},
    ///     (CitationPageLocationParam value) =&gt; {...},
    ///     (CitationContentBlockLocationParam value) =&gt; {...},
    ///     (CitationWebSearchResultLocationParam value) =&gt; {...},
    ///     (CitationSearchResultLocationParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<CitationCharLocationParam> citationCharLocation,
        System::Action<CitationPageLocationParam> citationPageLocation,
        System::Action<CitationContentBlockLocationParam> citationContentBlockLocation,
        System::Action<CitationWebSearchResultLocationParam> citationWebSearchResultLocation,
        System::Action<CitationSearchResultLocationParam> citationSearchResultLocation
    )
    {
        switch (this.Value)
        {
            case CitationCharLocationParam value:
                citationCharLocation(value);
                break;
            case CitationPageLocationParam value:
                citationPageLocation(value);
                break;
            case CitationContentBlockLocationParam value:
                citationContentBlockLocation(value);
                break;
            case CitationWebSearchResultLocationParam value:
                citationWebSearchResultLocation(value);
                break;
            case CitationSearchResultLocationParam value:
                citationSearchResultLocation(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of TextCitationParam"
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
    ///     (CitationCharLocationParam value) =&gt; {...},
    ///     (CitationPageLocationParam value) =&gt; {...},
    ///     (CitationContentBlockLocationParam value) =&gt; {...},
    ///     (CitationWebSearchResultLocationParam value) =&gt; {...},
    ///     (CitationSearchResultLocationParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<CitationCharLocationParam, T> citationCharLocation,
        System::Func<CitationPageLocationParam, T> citationPageLocation,
        System::Func<CitationContentBlockLocationParam, T> citationContentBlockLocation,
        System::Func<CitationWebSearchResultLocationParam, T> citationWebSearchResultLocation,
        System::Func<CitationSearchResultLocationParam, T> citationSearchResultLocation
    )
    {
        return this.Value switch
        {
            CitationCharLocationParam value => citationCharLocation(value),
            CitationPageLocationParam value => citationPageLocation(value),
            CitationContentBlockLocationParam value => citationContentBlockLocation(value),
            CitationWebSearchResultLocationParam value => citationWebSearchResultLocation(value),
            CitationSearchResultLocationParam value => citationSearchResultLocation(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of TextCitationParam"
            ),
        };
    }

    public static implicit operator TextCitationParam(CitationCharLocationParam value) =>
        new(value);

    public static implicit operator TextCitationParam(CitationPageLocationParam value) =>
        new(value);

    public static implicit operator TextCitationParam(CitationContentBlockLocationParam value) =>
        new(value);

    public static implicit operator TextCitationParam(CitationWebSearchResultLocationParam value) =>
        new(value);

    public static implicit operator TextCitationParam(CitationSearchResultLocationParam value) =>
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
                "Data did not match any variant of TextCitationParam"
            );
        }
        this.Switch(
            (citationCharLocation) => citationCharLocation.Validate(),
            (citationPageLocation) => citationPageLocation.Validate(),
            (citationContentBlockLocation) => citationContentBlockLocation.Validate(),
            (citationWebSearchResultLocation) => citationWebSearchResultLocation.Validate(),
            (citationSearchResultLocation) => citationSearchResultLocation.Validate()
        );
    }

    public virtual bool Equals(TextCitationParam? other) =>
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
            CitationCharLocationParam _ => 0,
            CitationPageLocationParam _ => 1,
            CitationContentBlockLocationParam _ => 2,
            CitationWebSearchResultLocationParam _ => 3,
            CitationSearchResultLocationParam _ => 4,
            _ => -1,
        };
    }
}

sealed class TextCitationParamConverter : JsonConverter<TextCitationParam>
{
    public override TextCitationParam? Read(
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
            case "char_location":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CitationCharLocationParam>(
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
            case "page_location":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CitationPageLocationParam>(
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
            case "content_block_location":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CitationContentBlockLocationParam>(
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
            case "web_search_result_location":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CitationWebSearchResultLocationParam>(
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
            case "search_result_location":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CitationSearchResultLocationParam>(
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
                return new TextCitationParam(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        TextCitationParam value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(TextCitationParamTypeConverter))]
public enum TextCitationParamType
{
    CharLocation = 0,
    PageLocation = 1,
    ContentBlockLocation = 2,
    WebSearchResultLocation = 3,
    SearchResultLocation = 4,
}

sealed class TextCitationParamTypeConverter : JsonConverter<TextCitationParamType>
{
    public override TextCitationParamType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "char_location" => TextCitationParamType.CharLocation,
            "page_location" => TextCitationParamType.PageLocation,
            "content_block_location" => TextCitationParamType.ContentBlockLocation,
            "web_search_result_location" => TextCitationParamType.WebSearchResultLocation,
            "search_result_location" => TextCitationParamType.SearchResultLocation,
            _ => (TextCitationParamType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TextCitationParamType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TextCitationParamType.CharLocation => "char_location",
                TextCitationParamType.PageLocation => "page_location",
                TextCitationParamType.ContentBlockLocation => "content_block_location",
                TextCitationParamType.WebSearchResultLocation => "web_search_result_location",
                TextCitationParamType.SearchResultLocation => "search_result_location",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
