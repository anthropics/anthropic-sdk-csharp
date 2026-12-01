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
/// Configuration for a specific memory tool, with every default filled in.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsMemoryToolConfig,
        BetaManagedAgentsMemoryToolConfigFromRaw
    >)
)]
public sealed record class BetaManagedAgentsMemoryToolConfig : JsonModel
{
    public required bool Enabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("enabled");
        }
        init { this._rawData.Set("enabled", value); }
    }

    /// <summary>
    /// Memory tool identifier. `memory_list`, `memory_read` and `memory_search` read.
    /// `memory_write`, `memory_str_replace`, `memory_append` and `memory_delete` write.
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
    /// Permission policy for tool execution.
    /// </summary>
    public required PermissionPolicy PermissionPolicy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PermissionPolicy>("permission_policy");
        }
        init { this._rawData.Set("permission_policy", value); }
    }

    /// <summary>
    /// The same value as `name`.
    /// </summary>
    public required ApiEnum<string, BetaManagedAgentsMemoryToolName> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BetaManagedAgentsMemoryToolName>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Enabled;
        this.Name.Validate();
        this.PermissionPolicy.Validate();
        this.Type.Validate();
    }

    public BetaManagedAgentsMemoryToolConfig() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMemoryToolConfig(
        BetaManagedAgentsMemoryToolConfig betaManagedAgentsMemoryToolConfig
    )
        : base(betaManagedAgentsMemoryToolConfig) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMemoryToolConfig(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMemoryToolConfig(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMemoryToolConfigFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMemoryToolConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsMemoryToolConfigFromRaw : IFromRawJson<BetaManagedAgentsMemoryToolConfig>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMemoryToolConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMemoryToolConfig.FromRawUnchecked(rawData);
}

/// <summary>
/// Permission policy for tool execution.
/// </summary>
[JsonConverter(typeof(PermissionPolicyConverter))]
public record class PermissionPolicy : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, PermissionPolicyType> Type
    {
        get
        {
            return this.Value switch
            {
                Agents::BetaManagedAgentsAlwaysAllowPolicy _ => PermissionPolicyType.AlwaysAllow,
                Agents::BetaManagedAgentsAlwaysAskPolicy _ => PermissionPolicyType.AlwaysAsk,
                Agents::BetaManagedAgentsAutoPolicy _ => PermissionPolicyType.Auto,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, PermissionPolicyType>
                >(this.Json, "type"),
            };
        }
    }

    public PermissionPolicy(
        Agents::BetaManagedAgentsAlwaysAllowPolicy value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public PermissionPolicy(
        Agents::BetaManagedAgentsAlwaysAskPolicy value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public PermissionPolicy(Agents::BetaManagedAgentsAutoPolicy value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public PermissionPolicy(JsonElement element)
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
                    "Data did not match any variant of PermissionPolicy"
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
                "Data did not match any variant of PermissionPolicy"
            ),
        };
    }

    public static implicit operator PermissionPolicy(
        Agents::BetaManagedAgentsAlwaysAllowPolicy value
    ) => new(value);

    public static implicit operator PermissionPolicy(
        Agents::BetaManagedAgentsAlwaysAskPolicy value
    ) => new(value);

    public static implicit operator PermissionPolicy(Agents::BetaManagedAgentsAutoPolicy value) =>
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
                "Data did not match any variant of PermissionPolicy"
            );
        }
        this.Switch(
            (betaManagedAgentsAlwaysAllow) => betaManagedAgentsAlwaysAllow.Validate(),
            (betaManagedAgentsAlwaysAsk) => betaManagedAgentsAlwaysAsk.Validate(),
            (betaManagedAgentsAuto) => betaManagedAgentsAuto.Validate()
        );
    }

    public virtual bool Equals(PermissionPolicy? other) =>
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

sealed class PermissionPolicyConverter : JsonConverter<PermissionPolicy>
{
    public override PermissionPolicy? Read(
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
                return new PermissionPolicy(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        PermissionPolicy value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(PermissionPolicyTypeConverter))]
public enum PermissionPolicyType
{
    AlwaysAllow = 1259002642,
    AlwaysAsk = 1970130969,
    Auto = 832772817,
}

sealed class PermissionPolicyTypeConverter : JsonConverter<PermissionPolicyType>
{
    public override PermissionPolicyType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "always_allow" => PermissionPolicyType.AlwaysAllow,
            "always_ask" => PermissionPolicyType.AlwaysAsk,
            "auto" => PermissionPolicyType.Auto,
            _ => (PermissionPolicyType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PermissionPolicyType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PermissionPolicyType.AlwaysAllow => "always_allow",
                PermissionPolicyType.AlwaysAsk => "always_ask",
                PermissionPolicyType.Auto => "auto",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
