using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(JsonModelConverter<BetaCitationsDelta, BetaCitationsDeltaFromRaw>))]
public sealed record class BetaCitationsDelta : JsonModel
{
    public required Citation Citation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Citation>("citation");
        }
        init { this._rawData.Set("citation", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Citation.Validate();
        if (
            !JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("citations_delta"))
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaCitationsDelta()
    {
        this.Type = JsonSerializer.SerializeToElement("citations_delta");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaCitationsDelta(BetaCitationsDelta betaCitationsDelta)
        : base(betaCitationsDelta) { }
#pragma warning restore CS8618

    public BetaCitationsDelta(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("citations_delta");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaCitationsDelta(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaCitationsDeltaFromRaw.FromRawUnchecked"/>
    public static BetaCitationsDelta FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaCitationsDelta(Citation citation)
        : this()
    {
        this.Citation = citation;
    }
}

class BetaCitationsDeltaFromRaw : IFromRawJson<BetaCitationsDelta>
{
    /// <inheritdoc/>
    public BetaCitationsDelta FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaCitationsDelta.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(CitationConverter))]
public record class Citation : ModelBase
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
                BetaCitationCharLocation x => x.CitedText,
                BetaCitationPageLocation x => x.CitedText,
                BetaCitationContentBlockLocation x => x.CitedText,
                BetaCitationsWebSearchResultLocation x => x.CitedText,
                BetaCitationSearchResultLocation x => x.CitedText,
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
                BetaCitationCharLocation x => x.DocumentIndex,
                BetaCitationPageLocation x => x.DocumentIndex,
                BetaCitationContentBlockLocation x => x.DocumentIndex,
                BetaCitationsWebSearchResultLocation _ => null,
                BetaCitationSearchResultLocation _ => null,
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
                BetaCitationCharLocation x => x.DocumentTitle,
                BetaCitationPageLocation x => x.DocumentTitle,
                BetaCitationContentBlockLocation x => x.DocumentTitle,
                BetaCitationsWebSearchResultLocation _ => null,
                BetaCitationSearchResultLocation _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "document_title"
                ),
            };
        }
    }

    public string? FileID
    {
        get
        {
            return this.Value switch
            {
                BetaCitationCharLocation x => x.FileID,
                BetaCitationPageLocation x => x.FileID,
                BetaCitationContentBlockLocation x => x.FileID,
                BetaCitationsWebSearchResultLocation _ => null,
                BetaCitationSearchResultLocation _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "file_id"),
            };
        }
    }

    public ApiEnum<string, CitationType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaCitationCharLocation _ => CitationType.CharLocation,
                BetaCitationPageLocation _ => CitationType.PageLocation,
                BetaCitationContentBlockLocation _ => CitationType.ContentBlockLocation,
                BetaCitationsWebSearchResultLocation _ => CitationType.WebSearchResultLocation,
                BetaCitationSearchResultLocation _ => CitationType.SearchResultLocation,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, CitationType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public long? EndBlockIndex
    {
        get
        {
            return this.Value switch
            {
                BetaCitationCharLocation _ => null,
                BetaCitationPageLocation _ => null,
                BetaCitationContentBlockLocation x => x.EndBlockIndex,
                BetaCitationsWebSearchResultLocation _ => null,
                BetaCitationSearchResultLocation x => x.EndBlockIndex,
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
                BetaCitationCharLocation _ => null,
                BetaCitationPageLocation _ => null,
                BetaCitationContentBlockLocation x => x.StartBlockIndex,
                BetaCitationsWebSearchResultLocation _ => null,
                BetaCitationSearchResultLocation x => x.StartBlockIndex,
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
                BetaCitationCharLocation _ => null,
                BetaCitationPageLocation _ => null,
                BetaCitationContentBlockLocation _ => null,
                BetaCitationsWebSearchResultLocation x => x.Title,
                BetaCitationSearchResultLocation x => x.Title,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "title"),
            };
        }
    }

    public Citation(BetaCitationCharLocation value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Citation(BetaCitationPageLocation value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Citation(BetaCitationContentBlockLocation value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Citation(BetaCitationsWebSearchResultLocation value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Citation(BetaCitationSearchResultLocation value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Citation(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCitationCharLocation"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCitationCharLocation(out var value)) {
    ///     // `value` is of type `BetaCitationCharLocation`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCitationCharLocation(
        [NotNullWhen(true)] out BetaCitationCharLocation? value
    )
    {
        value = this.Value as BetaCitationCharLocation;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCitationPageLocation"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCitationPageLocation(out var value)) {
    ///     // `value` is of type `BetaCitationPageLocation`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCitationPageLocation(
        [NotNullWhen(true)] out BetaCitationPageLocation? value
    )
    {
        value = this.Value as BetaCitationPageLocation;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCitationContentBlockLocation"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCitationContentBlockLocation(out var value)) {
    ///     // `value` is of type `BetaCitationContentBlockLocation`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCitationContentBlockLocation(
        [NotNullWhen(true)] out BetaCitationContentBlockLocation? value
    )
    {
        value = this.Value as BetaCitationContentBlockLocation;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCitationsWebSearchResultLocation"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCitationsWebSearchResultLocation(out var value)) {
    ///     // `value` is of type `BetaCitationsWebSearchResultLocation`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCitationsWebSearchResultLocation(
        [NotNullWhen(true)] out BetaCitationsWebSearchResultLocation? value
    )
    {
        value = this.Value as BetaCitationsWebSearchResultLocation;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCitationSearchResultLocation"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCitationSearchResultLocation(out var value)) {
    ///     // `value` is of type `BetaCitationSearchResultLocation`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCitationSearchResultLocation(
        [NotNullWhen(true)] out BetaCitationSearchResultLocation? value
    )
    {
        value = this.Value as BetaCitationSearchResultLocation;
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
    ///     (BetaCitationCharLocation value) =&gt; {...},
    ///     (BetaCitationPageLocation value) =&gt; {...},
    ///     (BetaCitationContentBlockLocation value) =&gt; {...},
    ///     (BetaCitationsWebSearchResultLocation value) =&gt; {...},
    ///     (BetaCitationSearchResultLocation value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaCitationCharLocation> betaCitationCharLocation,
        System::Action<BetaCitationPageLocation> betaCitationPageLocation,
        System::Action<BetaCitationContentBlockLocation> betaCitationContentBlockLocation,
        System::Action<BetaCitationsWebSearchResultLocation> betaCitationsWebSearchResultLocation,
        System::Action<BetaCitationSearchResultLocation> betaCitationSearchResultLocation
    )
    {
        switch (this.Value)
        {
            case BetaCitationCharLocation value:
                betaCitationCharLocation(value);
                break;
            case BetaCitationPageLocation value:
                betaCitationPageLocation(value);
                break;
            case BetaCitationContentBlockLocation value:
                betaCitationContentBlockLocation(value);
                break;
            case BetaCitationsWebSearchResultLocation value:
                betaCitationsWebSearchResultLocation(value);
                break;
            case BetaCitationSearchResultLocation value:
                betaCitationSearchResultLocation(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of Citation"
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
    ///     (BetaCitationCharLocation value) =&gt; {...},
    ///     (BetaCitationPageLocation value) =&gt; {...},
    ///     (BetaCitationContentBlockLocation value) =&gt; {...},
    ///     (BetaCitationsWebSearchResultLocation value) =&gt; {...},
    ///     (BetaCitationSearchResultLocation value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaCitationCharLocation, T> betaCitationCharLocation,
        System::Func<BetaCitationPageLocation, T> betaCitationPageLocation,
        System::Func<BetaCitationContentBlockLocation, T> betaCitationContentBlockLocation,
        System::Func<BetaCitationsWebSearchResultLocation, T> betaCitationsWebSearchResultLocation,
        System::Func<BetaCitationSearchResultLocation, T> betaCitationSearchResultLocation
    )
    {
        return this.Value switch
        {
            BetaCitationCharLocation value => betaCitationCharLocation(value),
            BetaCitationPageLocation value => betaCitationPageLocation(value),
            BetaCitationContentBlockLocation value => betaCitationContentBlockLocation(value),
            BetaCitationsWebSearchResultLocation value => betaCitationsWebSearchResultLocation(
                value
            ),
            BetaCitationSearchResultLocation value => betaCitationSearchResultLocation(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of Citation"
            ),
        };
    }

    public static implicit operator Citation(BetaCitationCharLocation value) => new(value);

    public static implicit operator Citation(BetaCitationPageLocation value) => new(value);

    public static implicit operator Citation(BetaCitationContentBlockLocation value) => new(value);

    public static implicit operator Citation(BetaCitationsWebSearchResultLocation value) =>
        new(value);

    public static implicit operator Citation(BetaCitationSearchResultLocation value) => new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of Citation");
        }
        this.Switch(
            (betaCitationCharLocation) => betaCitationCharLocation.Validate(),
            (betaCitationPageLocation) => betaCitationPageLocation.Validate(),
            (betaCitationContentBlockLocation) => betaCitationContentBlockLocation.Validate(),
            (betaCitationsWebSearchResultLocation) =>
                betaCitationsWebSearchResultLocation.Validate(),
            (betaCitationSearchResultLocation) => betaCitationSearchResultLocation.Validate()
        );
    }

    public virtual bool Equals(Citation? other) =>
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
            BetaCitationCharLocation _ => 0,
            BetaCitationPageLocation _ => 1,
            BetaCitationContentBlockLocation _ => 2,
            BetaCitationsWebSearchResultLocation _ => 3,
            BetaCitationSearchResultLocation _ => 4,
            _ => -1,
        };
    }
}

sealed class CitationConverter : JsonConverter<Citation>
{
    public override Citation? Read(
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
                    var deserialized = JsonSerializer.Deserialize<BetaCitationCharLocation>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaCitationPageLocation>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaCitationContentBlockLocation>(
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
                        JsonSerializer.Deserialize<BetaCitationsWebSearchResultLocation>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaCitationSearchResultLocation>(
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
                return new Citation(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Citation value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(CitationTypeConverter))]
public enum CitationType
{
    CharLocation = 0,
    PageLocation = 1,
    ContentBlockLocation = 2,
    WebSearchResultLocation = 3,
    SearchResultLocation = 4,
}

sealed class CitationTypeConverter : JsonConverter<CitationType>
{
    public override CitationType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "char_location" => CitationType.CharLocation,
            "page_location" => CitationType.PageLocation,
            "content_block_location" => CitationType.ContentBlockLocation,
            "web_search_result_location" => CitationType.WebSearchResultLocation,
            "search_result_location" => CitationType.SearchResultLocation,
            _ => (CitationType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CitationType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CitationType.CharLocation => "char_location",
                CitationType.PageLocation => "page_location",
                CitationType.ContentBlockLocation => "content_block_location",
                CitationType.WebSearchResultLocation => "web_search_result_location",
                CitationType.SearchResultLocation => "search_result_location",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
