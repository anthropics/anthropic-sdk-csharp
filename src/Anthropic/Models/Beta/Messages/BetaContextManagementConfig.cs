using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(
    typeof(JsonModelConverter<BetaContextManagementConfig, BetaContextManagementConfigFromRaw>)
)]
public sealed record class BetaContextManagementConfig : JsonModel
{
    /// <summary>
    /// List of context management edits to apply
    /// </summary>
    public IReadOnlyList<Edit>? Edits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Edit>>("edits");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("edits");
                return;
            }

            this._rawData.Set<ImmutableArray<Edit>?>(
                "edits",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Edits ?? [])
        {
            item.Validate();
        }
    }

    public BetaContextManagementConfig() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaContextManagementConfig(BetaContextManagementConfig betaContextManagementConfig)
        : base(betaContextManagementConfig) { }
#pragma warning restore CS8618

    public BetaContextManagementConfig(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaContextManagementConfig(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaContextManagementConfigFromRaw.FromRawUnchecked"/>
    public static BetaContextManagementConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaContextManagementConfigFromRaw : IFromRawJson<BetaContextManagementConfig>
{
    /// <inheritdoc/>
    public BetaContextManagementConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaContextManagementConfig.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(EditConverter))]
public record class Edit : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, EditType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaClearToolUses20250919Edit _ => EditType.ClearToolUses20250919,
                BetaClearThinking20251015Edit _ => EditType.ClearThinking20251015,
                BetaCompact20260112Edit _ => EditType.Compact20260112,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, EditType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public Edit(BetaClearToolUses20250919Edit value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Edit(BetaClearThinking20251015Edit value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Edit(BetaCompact20260112Edit value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Edit(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClearToolUses20250919Edit"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaClearToolUses20250919(out var value)) {
    ///     // `value` is of type `BetaClearToolUses20250919Edit`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaClearToolUses20250919(
        [NotNullWhen(true)] out BetaClearToolUses20250919Edit? value
    )
    {
        value = this.Value as BetaClearToolUses20250919Edit;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClearThinking20251015Edit"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaClearThinking20251015(out var value)) {
    ///     // `value` is of type `BetaClearThinking20251015Edit`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaClearThinking20251015(
        [NotNullWhen(true)] out BetaClearThinking20251015Edit? value
    )
    {
        value = this.Value as BetaClearThinking20251015Edit;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCompact20260112Edit"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCompact20260112(out var value)) {
    ///     // `value` is of type `BetaCompact20260112Edit`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCompact20260112([NotNullWhen(true)] out BetaCompact20260112Edit? value)
    {
        value = this.Value as BetaCompact20260112Edit;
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
    ///     (BetaClearToolUses20250919Edit value) =&gt; {...},
    ///     (BetaClearThinking20251015Edit value) =&gt; {...},
    ///     (BetaCompact20260112Edit value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaClearToolUses20250919Edit> betaClearToolUses20250919,
        System::Action<BetaClearThinking20251015Edit> betaClearThinking20251015,
        System::Action<BetaCompact20260112Edit> betaCompact20260112
    )
    {
        switch (this.Value)
        {
            case BetaClearToolUses20250919Edit value:
                betaClearToolUses20250919(value);
                break;
            case BetaClearThinking20251015Edit value:
                betaClearThinking20251015(value);
                break;
            case BetaCompact20260112Edit value:
                betaCompact20260112(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Edit");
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
    ///     (BetaClearToolUses20250919Edit value) =&gt; {...},
    ///     (BetaClearThinking20251015Edit value) =&gt; {...},
    ///     (BetaCompact20260112Edit value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaClearToolUses20250919Edit, T> betaClearToolUses20250919,
        System::Func<BetaClearThinking20251015Edit, T> betaClearThinking20251015,
        System::Func<BetaCompact20260112Edit, T> betaCompact20260112
    )
    {
        return this.Value switch
        {
            BetaClearToolUses20250919Edit value => betaClearToolUses20250919(value),
            BetaClearThinking20251015Edit value => betaClearThinking20251015(value),
            BetaCompact20260112Edit value => betaCompact20260112(value),
            _ => throw new AnthropicInvalidDataException("Data did not match any variant of Edit"),
        };
    }

    public static implicit operator Edit(BetaClearToolUses20250919Edit value) => new(value);

    public static implicit operator Edit(BetaClearThinking20251015Edit value) => new(value);

    public static implicit operator Edit(BetaCompact20260112Edit value) => new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of Edit");
        }
        this.Switch(
            (betaClearToolUses20250919) => betaClearToolUses20250919.Validate(),
            (betaClearThinking20251015) => betaClearThinking20251015.Validate(),
            (betaCompact20260112) => betaCompact20260112.Validate()
        );
    }

    public virtual bool Equals(Edit? other) =>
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
            BetaClearToolUses20250919Edit _ => 0,
            BetaClearThinking20251015Edit _ => 1,
            BetaCompact20260112Edit _ => 2,
            _ => -1,
        };
    }
}

sealed class EditConverter : JsonConverter<Edit>
{
    public override Edit? Read(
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
            case "clear_tool_uses_20250919":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaClearToolUses20250919Edit>(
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
            case "clear_thinking_20251015":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaClearThinking20251015Edit>(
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
            case "compact_20260112":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaCompact20260112Edit>(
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
                return new Edit(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Edit value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(EditTypeConverter))]
public enum EditType
{
    ClearToolUses20250919 = 0,
    ClearThinking20251015 = 1,
    Compact20260112 = 2,
}

sealed class EditTypeConverter : JsonConverter<EditType>
{
    public override EditType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "clear_tool_uses_20250919" => EditType.ClearToolUses20250919,
            "clear_thinking_20251015" => EditType.ClearThinking20251015,
            "compact_20260112" => EditType.Compact20260112,
            _ => (EditType)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, EditType value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                EditType.ClearToolUses20250919 => "clear_tool_uses_20250919",
                EditType.ClearThinking20251015 => "clear_thinking_20251015",
                EditType.Compact20260112 => "compact_20260112",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
