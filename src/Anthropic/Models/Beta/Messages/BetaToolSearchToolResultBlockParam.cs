using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(
    typeof(JsonModelConverter<
        BetaToolSearchToolResultBlockParam,
        BetaToolSearchToolResultBlockParamFromRaw
    >)
)]
public sealed record class BetaToolSearchToolResultBlockParam : JsonModel
{
    public required BetaToolSearchToolResultBlockParamContent Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaToolSearchToolResultBlockParamContent>(
                "content"
            );
        }
        init { this._rawData.Set("content", value); }
    }

    public required string ToolUseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("tool_use_id");
        }
        init { this._rawData.Set("tool_use_id", value); }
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

    /// <summary>
    /// Create a cache control breakpoint at this content block.
    /// </summary>
    public BetaCacheControlEphemeral? CacheControl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaCacheControlEphemeral>("cache_control");
        }
        init { this._rawData.Set("cache_control", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Content.Validate();
        _ = this.ToolUseID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("tool_search_tool_result")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        this.CacheControl?.Validate();
    }

    public BetaToolSearchToolResultBlockParam()
    {
        this.Type = JsonSerializer.SerializeToElement("tool_search_tool_result");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaToolSearchToolResultBlockParam(
        BetaToolSearchToolResultBlockParam betaToolSearchToolResultBlockParam
    )
        : base(betaToolSearchToolResultBlockParam) { }
#pragma warning restore CS8618

    public BetaToolSearchToolResultBlockParam(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("tool_search_tool_result");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaToolSearchToolResultBlockParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaToolSearchToolResultBlockParamFromRaw.FromRawUnchecked"/>
    public static BetaToolSearchToolResultBlockParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaToolSearchToolResultBlockParamFromRaw : IFromRawJson<BetaToolSearchToolResultBlockParam>
{
    /// <inheritdoc/>
    public BetaToolSearchToolResultBlockParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaToolSearchToolResultBlockParam.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(BetaToolSearchToolResultBlockParamContentConverter))]
public record class BetaToolSearchToolResultBlockParamContent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public JsonElement Type
    {
        get
        {
            return this.Value switch
            {
                BetaToolSearchToolResultErrorParam x => x.Type,
                BetaToolSearchToolSearchResultBlockParam x => x.Type,
                _ => WrappedJsonSerializer.GetNotNullStructProperty<JsonElement>(this.Json, "type"),
            };
        }
    }

    public BetaToolSearchToolResultBlockParamContent(
        BetaToolSearchToolResultErrorParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaToolSearchToolResultBlockParamContent(
        BetaToolSearchToolSearchResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaToolSearchToolResultBlockParamContent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolSearchToolResultErrorParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolSearchToolResultErrorParam(out var value)) {
    ///     // `value` is of type `BetaToolSearchToolResultErrorParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolSearchToolResultErrorParam(
        [NotNullWhen(true)] out BetaToolSearchToolResultErrorParam? value
    )
    {
        value = this.Value as BetaToolSearchToolResultErrorParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolSearchToolSearchResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolSearchToolSearchResultBlockParam(out var value)) {
    ///     // `value` is of type `BetaToolSearchToolSearchResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolSearchToolSearchResultBlockParam(
        [NotNullWhen(true)] out BetaToolSearchToolSearchResultBlockParam? value
    )
    {
        value = this.Value as BetaToolSearchToolSearchResultBlockParam;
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
    ///     (BetaToolSearchToolResultErrorParam value) =&gt; {...},
    ///     (BetaToolSearchToolSearchResultBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaToolSearchToolResultErrorParam> betaToolSearchToolResultErrorParam,
        System::Action<BetaToolSearchToolSearchResultBlockParam> betaToolSearchToolSearchResultBlockParam
    )
    {
        switch (this.Value)
        {
            case BetaToolSearchToolResultErrorParam value:
                betaToolSearchToolResultErrorParam(value);
                break;
            case BetaToolSearchToolSearchResultBlockParam value:
                betaToolSearchToolSearchResultBlockParam(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaToolSearchToolResultBlockParamContent"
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
    ///     (BetaToolSearchToolResultErrorParam value) =&gt; {...},
    ///     (BetaToolSearchToolSearchResultBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaToolSearchToolResultErrorParam, T> betaToolSearchToolResultErrorParam,
        System::Func<
            BetaToolSearchToolSearchResultBlockParam,
            T
        > betaToolSearchToolSearchResultBlockParam
    )
    {
        return this.Value switch
        {
            BetaToolSearchToolResultErrorParam value => betaToolSearchToolResultErrorParam(value),
            BetaToolSearchToolSearchResultBlockParam value =>
                betaToolSearchToolSearchResultBlockParam(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaToolSearchToolResultBlockParamContent"
            ),
        };
    }

    public static implicit operator BetaToolSearchToolResultBlockParamContent(
        BetaToolSearchToolResultErrorParam value
    ) => new(value);

    public static implicit operator BetaToolSearchToolResultBlockParamContent(
        BetaToolSearchToolSearchResultBlockParam value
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
                "Data did not match any variant of BetaToolSearchToolResultBlockParamContent"
            );
        }
        this.Switch(
            (betaToolSearchToolResultErrorParam) => betaToolSearchToolResultErrorParam.Validate(),
            (betaToolSearchToolSearchResultBlockParam) =>
                betaToolSearchToolSearchResultBlockParam.Validate()
        );
    }

    public virtual bool Equals(BetaToolSearchToolResultBlockParamContent? other) =>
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
            BetaToolSearchToolResultErrorParam _ => 0,
            BetaToolSearchToolSearchResultBlockParam _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaToolSearchToolResultBlockParamContentConverter
    : JsonConverter<BetaToolSearchToolResultBlockParamContent>
{
    public override BetaToolSearchToolResultBlockParamContent? Read(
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
            case "tool_search_tool_result_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaToolSearchToolResultErrorParam>(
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
            case "tool_search_tool_search_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaToolSearchToolSearchResultBlockParam>(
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
                return new BetaToolSearchToolResultBlockParamContent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaToolSearchToolResultBlockParamContent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}
