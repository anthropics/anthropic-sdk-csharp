using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// Configuration override for a specific memory tool.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsMemoryToolConfigParams,
        BetaManagedAgentsMemoryToolConfigParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsMemoryToolConfigParams : JsonModel
{
    /// <summary>
    /// The memory tool this entry configures. At most one entry per tool.
    /// </summary>
    public required ApiEnum<string, BetaManagedAgentsMemoryToolName> Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BetaManagedAgentsMemoryToolName>>(
                "name"
            );
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// Whether this tool is enabled and available to Claude. Overrides the default_config setting.
    /// </summary>
    public bool? Enabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("enabled");
        }
        init { this._rawData.Set("enabled", value); }
    }

    /// <summary>
    /// Permission policy for this tool. Overrides the default_config setting.
    /// </summary>
    public BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy? PermissionPolicy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy>(
                "permission_policy"
            );
        }
        init { this._rawData.Set("permission_policy", value); }
    }

    /// <summary>
    /// Optional. Must equal `name`.
    /// </summary>
    public ApiEnum<string, BetaManagedAgentsMemoryToolName>? Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaManagedAgentsMemoryToolName>>(
                "type"
            );
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("type");
                return;
            }

            this._rawData.Set("type", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Name.Validate();
        _ = this.Enabled;
        this.PermissionPolicy?.Validate();
        this.Type?.Validate();
    }

    public BetaManagedAgentsMemoryToolConfigParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMemoryToolConfigParams(
        BetaManagedAgentsMemoryToolConfigParams betaManagedAgentsMemoryToolConfigParams
    )
        : base(betaManagedAgentsMemoryToolConfigParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMemoryToolConfigParams(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMemoryToolConfigParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMemoryToolConfigParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMemoryToolConfigParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsMemoryToolConfigParams(
        ApiEnum<string, BetaManagedAgentsMemoryToolName> name
    )
        : this()
    {
        this.Name = name;
    }
}

class BetaManagedAgentsMemoryToolConfigParamsFromRaw
    : IFromRawJson<BetaManagedAgentsMemoryToolConfigParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMemoryToolConfigParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMemoryToolConfigParams.FromRawUnchecked(rawData);
}

/// <summary>
/// Permission policy for this tool. Overrides the default_config setting.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyConverter))]
public record class BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType> Type
    {
        get
        {
            return this.Value switch
            {
                Agents::BetaManagedAgentsAlwaysAllowPolicy _ =>
                    BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType.AlwaysAllow,
                Agents::BetaManagedAgentsAlwaysAskPolicy _ =>
                    BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType.AlwaysAsk,
                Agents::BetaManagedAgentsAutoPolicy _ =>
                    BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType.Auto,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy(
        Agents::BetaManagedAgentsAlwaysAllowPolicy value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy(
        Agents::BetaManagedAgentsAlwaysAskPolicy value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy(
        Agents::BetaManagedAgentsAutoPolicy value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsAlwaysAllowPolicy"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsAlwaysAllow(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsAlwaysAllowPolicy`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsAlwaysAllow(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsAlwaysAllowPolicy? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsAlwaysAllowPolicy;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsAlwaysAskPolicy"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsAlwaysAsk(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsAlwaysAskPolicy`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsAlwaysAsk(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsAlwaysAskPolicy? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsAlwaysAskPolicy;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsAutoPolicy"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsAuto(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsAutoPolicy`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsAuto(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsAutoPolicy? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsAutoPolicy;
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
    ///     (Agents::BetaManagedAgentsAlwaysAllowPolicy value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsAlwaysAskPolicy value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsAutoPolicy value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<Agents::BetaManagedAgentsAlwaysAllowPolicy> betaManagedAgentsAlwaysAllow,
        Action<Agents::BetaManagedAgentsAlwaysAskPolicy> betaManagedAgentsAlwaysAsk,
        Action<Agents::BetaManagedAgentsAutoPolicy> betaManagedAgentsAuto
    )
    {
        switch (this.Value)
        {
            case Agents::BetaManagedAgentsAlwaysAllowPolicy value:
                betaManagedAgentsAlwaysAllow(value);
                break;
            case Agents::BetaManagedAgentsAlwaysAskPolicy value:
                betaManagedAgentsAlwaysAsk(value);
                break;
            case Agents::BetaManagedAgentsAutoPolicy value:
                betaManagedAgentsAuto(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy"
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
    ///     (Agents::BetaManagedAgentsAlwaysAllowPolicy value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsAlwaysAskPolicy value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsAutoPolicy value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<Agents::BetaManagedAgentsAlwaysAllowPolicy, T> betaManagedAgentsAlwaysAllow,
        Func<Agents::BetaManagedAgentsAlwaysAskPolicy, T> betaManagedAgentsAlwaysAsk,
        Func<Agents::BetaManagedAgentsAutoPolicy, T> betaManagedAgentsAuto
    )
    {
        return this.Value switch
        {
            Agents::BetaManagedAgentsAlwaysAllowPolicy value => betaManagedAgentsAlwaysAllow(value),
            Agents::BetaManagedAgentsAlwaysAskPolicy value => betaManagedAgentsAlwaysAsk(value),
            Agents::BetaManagedAgentsAutoPolicy value => betaManagedAgentsAuto(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy(
        Agents::BetaManagedAgentsAlwaysAllowPolicy value
    ) => new(value);

    public static implicit operator BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy(
        Agents::BetaManagedAgentsAlwaysAskPolicy value
    ) => new(value);

    public static implicit operator BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy(
        Agents::BetaManagedAgentsAutoPolicy value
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
                "Data did not match any variant of BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy"
            );
        }
        this.Switch(
            (betaManagedAgentsAlwaysAllow) => betaManagedAgentsAlwaysAllow.Validate(),
            (betaManagedAgentsAlwaysAsk) => betaManagedAgentsAlwaysAsk.Validate(),
            (betaManagedAgentsAuto) => betaManagedAgentsAuto.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy? other) =>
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
            Agents::BetaManagedAgentsAlwaysAllowPolicy _ => 0,
            Agents::BetaManagedAgentsAlwaysAskPolicy _ => 1,
            Agents::BetaManagedAgentsAutoPolicy _ => 2,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyConverter
    : JsonConverter<BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy?>
{
    public override BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy? Read(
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
            case "always_allow":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsAlwaysAllowPolicy>(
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
            case "always_ask":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsAlwaysAskPolicy>(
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
            case "auto":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsAutoPolicy>(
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
                return new BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMemoryToolConfigParamsPermissionPolicy? value,
        JsonSerializerOptions options
    )
    {
        if (value == null)
        {
            writer.WriteNullValue();
            return;
        }

        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyTypeConverter))]
public enum BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType
{
    AlwaysAllow = 1259002642,
    AlwaysAsk = 1970130969,
    Auto = 832772817,
}

sealed class BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyTypeConverter
    : JsonConverter<BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType>
{
    public override BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "always_allow" =>
                BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType.AlwaysAllow,
            "always_ask" => BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType.AlwaysAsk,
            "auto" => BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType.Auto,
            _ => (BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType.AlwaysAllow =>
                    "always_allow",
                BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType.AlwaysAsk =>
                    "always_ask",
                BetaManagedAgentsMemoryToolConfigParamsPermissionPolicyType.Auto => "auto",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
