using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Agents;

/// <summary>
/// Resolved `agent` definition for a single `session_thread`. Snapshot of the agent
/// at thread creation time. The multiagent roster is not repeated here; read it
/// from `Session.agent`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsSessionThreadAgent,
        BetaManagedAgentsSessionThreadAgentFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSessionThreadAgent : JsonModel
{
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// Execution principal snapshotted from the agent at session creation. Always
    /// present; `{"type": "service_account"}` when runs carry no customer-named principal.
    /// </summary>
    public required BetaManagedAgentsExecutionIdentity ExecutionIdentity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsExecutionIdentity>(
                "execution_identity"
            );
        }
        init { this._rawData.Set("execution_identity", value); }
    }

    public required IReadOnlyList<BetaManagedAgentsMcpServerUrlDefinition> McpServers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsMcpServerUrlDefinition>
            >("mcp_servers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsMcpServerUrlDefinition>>(
                "mcp_servers",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Model identifier and configuration.
    /// </summary>
    public required BetaManagedAgentsModelConfig Model
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsModelConfig>("model");
        }
        init { this._rawData.Set("model", value); }
    }

    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public required IReadOnlyList<BetaManagedAgentsSessionThreadAgentSkill> Skills
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsSessionThreadAgentSkill>
            >("skills");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsSessionThreadAgentSkill>>(
                "skills",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required string? System
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("system");
        }
        init { this._rawData.Set("system", value); }
    }

    public required IReadOnlyList<BetaManagedAgentsSessionThreadAgentTool> Tools
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsSessionThreadAgentTool>
            >("tools");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsSessionThreadAgentTool>>(
                "tools",
                ImmutableArray.ToImmutableArray(value)
            );
        }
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

    public required int Version
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("version");
        }
        init { this._rawData.Set("version", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Description;
        this.ExecutionIdentity.Validate();
        foreach (var item in this.McpServers)
        {
            item.Validate();
        }
        this.Model.Validate();
        _ = this.Name;
        foreach (var item in this.Skills)
        {
            item.Validate();
        }
        _ = this.System;
        foreach (var item in this.Tools)
        {
            item.Validate();
        }
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("agent")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Version;
    }

    internal override string Redact(string json) =>
        FriendlyJsonPrinter.Redact(json, "mcp_servers.url");

    public BetaManagedAgentsSessionThreadAgent()
    {
        this.Type = JsonSerializer.SerializeToElement("agent");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSessionThreadAgent(
        BetaManagedAgentsSessionThreadAgent betaManagedAgentsSessionThreadAgent
    )
        : base(betaManagedAgentsSessionThreadAgent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSessionThreadAgent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("agent");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSessionThreadAgent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSessionThreadAgentFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSessionThreadAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsSessionThreadAgentFromRaw : IFromRawJson<BetaManagedAgentsSessionThreadAgent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSessionThreadAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSessionThreadAgent.FromRawUnchecked(rawData);
}

/// <summary>
/// Resolved skill as returned in API responses.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsSessionThreadAgentSkillConverter))]
public record class BetaManagedAgentsSessionThreadAgentSkill : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string SkillID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsAnthropicSkill x => x.SkillID,
                BetaManagedAgentsCustomSkill x => x.SkillID,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "skill_id"),
            };
        }
    }

    public ApiEnum<string, BetaManagedAgentsSessionThreadAgentSkillType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsAnthropicSkill _ =>
                    BetaManagedAgentsSessionThreadAgentSkillType.Anthropic,
                BetaManagedAgentsCustomSkill _ =>
                    BetaManagedAgentsSessionThreadAgentSkillType.Custom,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsSessionThreadAgentSkillType>
                >(this.Json, "type"),
            };
        }
    }

    public string Version
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsAnthropicSkill x => x.Version,
                BetaManagedAgentsCustomSkill x => x.Version,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "version"),
            };
        }
    }

    public BetaManagedAgentsSessionThreadAgentSkill(
        BetaManagedAgentsAnthropicSkill value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSessionThreadAgentSkill(
        BetaManagedAgentsCustomSkill value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSessionThreadAgentSkill(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAnthropicSkill"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsAnthropic(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAnthropicSkill`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsAnthropic(
        [NotNullWhen(true)] out BetaManagedAgentsAnthropicSkill? value
    )
    {
        value = this.Value as BetaManagedAgentsAnthropicSkill;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsCustomSkill"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsCustom(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsCustomSkill`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsCustom(
        [NotNullWhen(true)] out BetaManagedAgentsCustomSkill? value
    )
    {
        value = this.Value as BetaManagedAgentsCustomSkill;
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
    ///     (BetaManagedAgentsAnthropicSkill value) =&gt; {...},
    ///     (BetaManagedAgentsCustomSkill value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaManagedAgentsAnthropicSkill> betaManagedAgentsAnthropic,
        System::Action<BetaManagedAgentsCustomSkill> betaManagedAgentsCustom
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsAnthropicSkill value:
                betaManagedAgentsAnthropic(value);
                break;
            case BetaManagedAgentsCustomSkill value:
                betaManagedAgentsCustom(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsSessionThreadAgentSkill"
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
    ///     (BetaManagedAgentsAnthropicSkill value) =&gt; {...},
    ///     (BetaManagedAgentsCustomSkill value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaManagedAgentsAnthropicSkill, T> betaManagedAgentsAnthropic,
        System::Func<BetaManagedAgentsCustomSkill, T> betaManagedAgentsCustom
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsAnthropicSkill value => betaManagedAgentsAnthropic(value),
            BetaManagedAgentsCustomSkill value => betaManagedAgentsCustom(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsSessionThreadAgentSkill"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsSessionThreadAgentSkill(
        BetaManagedAgentsAnthropicSkill value
    ) => new(value);

    public static implicit operator BetaManagedAgentsSessionThreadAgentSkill(
        BetaManagedAgentsCustomSkill value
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
                "Data did not match any variant of BetaManagedAgentsSessionThreadAgentSkill"
            );
        }
        this.Switch(
            (betaManagedAgentsAnthropic) => betaManagedAgentsAnthropic.Validate(),
            (betaManagedAgentsCustom) => betaManagedAgentsCustom.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsSessionThreadAgentSkill? other) =>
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
            BetaManagedAgentsAnthropicSkill _ => 0,
            BetaManagedAgentsCustomSkill _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsSessionThreadAgentSkillConverter
    : JsonConverter<BetaManagedAgentsSessionThreadAgentSkill>
{
    public override BetaManagedAgentsSessionThreadAgentSkill? Read(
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
            case "anthropic":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsAnthropicSkill>(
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
            case "custom":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsCustomSkill>(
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
                return new BetaManagedAgentsSessionThreadAgentSkill(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSessionThreadAgentSkill value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsSessionThreadAgentSkillTypeConverter))]
public enum BetaManagedAgentsSessionThreadAgentSkillType
{
    Anthropic = 0,
    Custom = 1,
}

sealed class BetaManagedAgentsSessionThreadAgentSkillTypeConverter
    : JsonConverter<BetaManagedAgentsSessionThreadAgentSkillType>
{
    public override BetaManagedAgentsSessionThreadAgentSkillType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "anthropic" => BetaManagedAgentsSessionThreadAgentSkillType.Anthropic,
            "custom" => BetaManagedAgentsSessionThreadAgentSkillType.Custom,
            _ => (BetaManagedAgentsSessionThreadAgentSkillType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSessionThreadAgentSkillType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsSessionThreadAgentSkillType.Anthropic => "anthropic",
                BetaManagedAgentsSessionThreadAgentSkillType.Custom => "custom",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Union type for tool configurations returned in API responses.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsSessionThreadAgentToolConverter))]
public record class BetaManagedAgentsSessionThreadAgentTool : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsSessionThreadAgentToolType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsAgentToolset20260401 _ =>
                    BetaManagedAgentsSessionThreadAgentToolType.AgentToolset20260401,
                BetaManagedAgentsMcpToolset _ =>
                    BetaManagedAgentsSessionThreadAgentToolType.McpToolset,
                BetaManagedAgentsCustomTool _ => BetaManagedAgentsSessionThreadAgentToolType.Custom,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsSessionThreadAgentToolType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsSessionThreadAgentTool(
        BetaManagedAgentsAgentToolset20260401 value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSessionThreadAgentTool(
        BetaManagedAgentsMcpToolset value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSessionThreadAgentTool(
        BetaManagedAgentsCustomTool value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSessionThreadAgentTool(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentToolset20260401"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsAgentToolset20260401(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentToolset20260401`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsAgentToolset20260401(
        [NotNullWhen(true)] out BetaManagedAgentsAgentToolset20260401? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentToolset20260401;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMcpToolset"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsMcpToolset(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMcpToolset`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsMcpToolset(
        [NotNullWhen(true)] out BetaManagedAgentsMcpToolset? value
    )
    {
        value = this.Value as BetaManagedAgentsMcpToolset;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsCustomTool"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsCustom(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsCustomTool`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsCustom(
        [NotNullWhen(true)] out BetaManagedAgentsCustomTool? value
    )
    {
        value = this.Value as BetaManagedAgentsCustomTool;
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
    ///     (BetaManagedAgentsAgentToolset20260401 value) =&gt; {...},
    ///     (BetaManagedAgentsMcpToolset value) =&gt; {...},
    ///     (BetaManagedAgentsCustomTool value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaManagedAgentsAgentToolset20260401> betaManagedAgentsAgentToolset20260401,
        System::Action<BetaManagedAgentsMcpToolset> betaManagedAgentsMcpToolset,
        System::Action<BetaManagedAgentsCustomTool> betaManagedAgentsCustom
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsAgentToolset20260401 value:
                betaManagedAgentsAgentToolset20260401(value);
                break;
            case BetaManagedAgentsMcpToolset value:
                betaManagedAgentsMcpToolset(value);
                break;
            case BetaManagedAgentsCustomTool value:
                betaManagedAgentsCustom(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsSessionThreadAgentTool"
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
    ///     (BetaManagedAgentsAgentToolset20260401 value) =&gt; {...},
    ///     (BetaManagedAgentsMcpToolset value) =&gt; {...},
    ///     (BetaManagedAgentsCustomTool value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<
            BetaManagedAgentsAgentToolset20260401,
            T
        > betaManagedAgentsAgentToolset20260401,
        System::Func<BetaManagedAgentsMcpToolset, T> betaManagedAgentsMcpToolset,
        System::Func<BetaManagedAgentsCustomTool, T> betaManagedAgentsCustom
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsAgentToolset20260401 value => betaManagedAgentsAgentToolset20260401(
                value
            ),
            BetaManagedAgentsMcpToolset value => betaManagedAgentsMcpToolset(value),
            BetaManagedAgentsCustomTool value => betaManagedAgentsCustom(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsSessionThreadAgentTool"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsSessionThreadAgentTool(
        BetaManagedAgentsAgentToolset20260401 value
    ) => new(value);

    public static implicit operator BetaManagedAgentsSessionThreadAgentTool(
        BetaManagedAgentsMcpToolset value
    ) => new(value);

    public static implicit operator BetaManagedAgentsSessionThreadAgentTool(
        BetaManagedAgentsCustomTool value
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
                "Data did not match any variant of BetaManagedAgentsSessionThreadAgentTool"
            );
        }
        this.Switch(
            (betaManagedAgentsAgentToolset20260401) =>
                betaManagedAgentsAgentToolset20260401.Validate(),
            (betaManagedAgentsMcpToolset) => betaManagedAgentsMcpToolset.Validate(),
            (betaManagedAgentsCustom) => betaManagedAgentsCustom.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsSessionThreadAgentTool? other) =>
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
            BetaManagedAgentsAgentToolset20260401 _ => 0,
            BetaManagedAgentsMcpToolset _ => 1,
            BetaManagedAgentsCustomTool _ => 2,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsSessionThreadAgentToolConverter
    : JsonConverter<BetaManagedAgentsSessionThreadAgentTool>
{
    public override BetaManagedAgentsSessionThreadAgentTool? Read(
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
            case "agent_toolset_20260401":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentToolset20260401>(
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
            case "mcp_toolset":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpToolset>(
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
            case "custom":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsCustomTool>(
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
                return new BetaManagedAgentsSessionThreadAgentTool(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSessionThreadAgentTool value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsSessionThreadAgentToolTypeConverter))]
public enum BetaManagedAgentsSessionThreadAgentToolType
{
    AgentToolset20260401 = 0,
    McpToolset = 1,
    Custom = 2,
}

sealed class BetaManagedAgentsSessionThreadAgentToolTypeConverter
    : JsonConverter<BetaManagedAgentsSessionThreadAgentToolType>
{
    public override BetaManagedAgentsSessionThreadAgentToolType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "agent_toolset_20260401" =>
                BetaManagedAgentsSessionThreadAgentToolType.AgentToolset20260401,
            "mcp_toolset" => BetaManagedAgentsSessionThreadAgentToolType.McpToolset,
            "custom" => BetaManagedAgentsSessionThreadAgentToolType.Custom,
            _ => (BetaManagedAgentsSessionThreadAgentToolType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSessionThreadAgentToolType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsSessionThreadAgentToolType.AgentToolset20260401 =>
                    "agent_toolset_20260401",
                BetaManagedAgentsSessionThreadAgentToolType.McpToolset => "mcp_toolset",
                BetaManagedAgentsSessionThreadAgentToolType.Custom => "custom",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
