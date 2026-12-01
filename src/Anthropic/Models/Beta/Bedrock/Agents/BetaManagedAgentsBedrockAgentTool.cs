using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// Union type for tool configurations returned in API responses on Amazon Bedrock.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockAgentToolConverter))]
public record class BetaManagedAgentsBedrockAgentTool : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockAgentToolType> Type
    {
        get
        {
            return this.Value switch
            {
                Agents::BetaManagedAgentsAgentToolset20260401 _ =>
                    BetaManagedAgentsBedrockAgentToolType.AgentToolset20260401,
                Agents::BetaManagedAgentsMcpToolset _ =>
                    BetaManagedAgentsBedrockAgentToolType.McpToolset,
                Agents::BetaManagedAgentsCustomTool _ =>
                    BetaManagedAgentsBedrockAgentToolType.Custom,
                BetaManagedAgentsMemoryToolset20261030 _ =>
                    BetaManagedAgentsBedrockAgentToolType.MemoryToolset20261030,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockAgentToolType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockAgentTool(
        Agents::BetaManagedAgentsAgentToolset20260401 value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockAgentTool(
        Agents::BetaManagedAgentsMcpToolset value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockAgentTool(
        Agents::BetaManagedAgentsCustomTool value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockAgentTool(
        BetaManagedAgentsMemoryToolset20261030 value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockAgentTool(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsAgentToolset20260401"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentToolset20260401(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsAgentToolset20260401`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentToolset20260401(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsAgentToolset20260401? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsAgentToolset20260401;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsMcpToolset"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMcpToolset(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsMcpToolset`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMcpToolset(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsMcpToolset? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsMcpToolset;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsCustomTool"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustom(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsCustomTool`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustom([NotNullWhen(true)] out Agents::BetaManagedAgentsCustomTool? value)
    {
        value = this.Value as Agents::BetaManagedAgentsCustomTool;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMemoryToolset20261030"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMemoryToolset20261030(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMemoryToolset20261030`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMemoryToolset20261030(
        [NotNullWhen(true)] out BetaManagedAgentsMemoryToolset20261030? value
    )
    {
        value = this.Value as BetaManagedAgentsMemoryToolset20261030;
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
    ///     (Agents::BetaManagedAgentsAgentToolset20260401 value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsMcpToolset value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsCustomTool value) =&gt; {...},
    ///     (BetaManagedAgentsMemoryToolset20261030 value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<Agents::BetaManagedAgentsAgentToolset20260401> agentToolset20260401,
        Action<Agents::BetaManagedAgentsMcpToolset> mcpToolset,
        Action<Agents::BetaManagedAgentsCustomTool> custom,
        Action<BetaManagedAgentsMemoryToolset20261030> memoryToolset20261030
    )
    {
        switch (this.Value)
        {
            case Agents::BetaManagedAgentsAgentToolset20260401 value:
                agentToolset20260401(value);
                break;
            case Agents::BetaManagedAgentsMcpToolset value:
                mcpToolset(value);
                break;
            case Agents::BetaManagedAgentsCustomTool value:
                custom(value);
                break;
            case BetaManagedAgentsMemoryToolset20261030 value:
                memoryToolset20261030(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockAgentTool"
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
    ///     (Agents::BetaManagedAgentsAgentToolset20260401 value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsMcpToolset value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsCustomTool value) =&gt; {...},
    ///     (BetaManagedAgentsMemoryToolset20261030 value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<Agents::BetaManagedAgentsAgentToolset20260401, T> agentToolset20260401,
        Func<Agents::BetaManagedAgentsMcpToolset, T> mcpToolset,
        Func<Agents::BetaManagedAgentsCustomTool, T> custom,
        Func<BetaManagedAgentsMemoryToolset20261030, T> memoryToolset20261030
    )
    {
        return this.Value switch
        {
            Agents::BetaManagedAgentsAgentToolset20260401 value => agentToolset20260401(value),
            Agents::BetaManagedAgentsMcpToolset value => mcpToolset(value),
            Agents::BetaManagedAgentsCustomTool value => custom(value),
            BetaManagedAgentsMemoryToolset20261030 value => memoryToolset20261030(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockAgentTool"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockAgentTool(
        Agents::BetaManagedAgentsAgentToolset20260401 value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockAgentTool(
        Agents::BetaManagedAgentsMcpToolset value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockAgentTool(
        Agents::BetaManagedAgentsCustomTool value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockAgentTool(
        BetaManagedAgentsMemoryToolset20261030 value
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
                "Data did not match any variant of BetaManagedAgentsBedrockAgentTool"
            );
        }
        this.Switch(
            (agentToolset20260401) => agentToolset20260401.Validate(),
            (mcpToolset) => mcpToolset.Validate(),
            (custom) => custom.Validate(),
            (memoryToolset20261030) => memoryToolset20261030.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsBedrockAgentTool? other) =>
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
            Agents::BetaManagedAgentsAgentToolset20260401 _ => 0,
            Agents::BetaManagedAgentsMcpToolset _ => 1,
            Agents::BetaManagedAgentsCustomTool _ => 2,
            BetaManagedAgentsMemoryToolset20261030 _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockAgentToolConverter
    : JsonConverter<BetaManagedAgentsBedrockAgentTool>
{
    public override BetaManagedAgentsBedrockAgentTool? Read(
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
            case "agent_toolset_20260401":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsAgentToolset20260401>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsMcpToolset>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsCustomTool>(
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
            case "memory_toolset_20261030":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMemoryToolset20261030>(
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
                return new BetaManagedAgentsBedrockAgentTool(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockAgentTool value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockAgentToolTypeConverter))]
public enum BetaManagedAgentsBedrockAgentToolType
{
    AgentToolset20260401 = 1856841940,
    McpToolset = 1798358468,
    Custom = 201725516,
    MemoryToolset20261030 = 122014188,
}

sealed class BetaManagedAgentsBedrockAgentToolTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockAgentToolType>
{
    public override BetaManagedAgentsBedrockAgentToolType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "agent_toolset_20260401" => BetaManagedAgentsBedrockAgentToolType.AgentToolset20260401,
            "mcp_toolset" => BetaManagedAgentsBedrockAgentToolType.McpToolset,
            "custom" => BetaManagedAgentsBedrockAgentToolType.Custom,
            "memory_toolset_20261030" =>
                BetaManagedAgentsBedrockAgentToolType.MemoryToolset20261030,
            _ => (BetaManagedAgentsBedrockAgentToolType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockAgentToolType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockAgentToolType.AgentToolset20260401 =>
                    "agent_toolset_20260401",
                BetaManagedAgentsBedrockAgentToolType.McpToolset => "mcp_toolset",
                BetaManagedAgentsBedrockAgentToolType.Custom => "custom",
                BetaManagedAgentsBedrockAgentToolType.MemoryToolset20261030 =>
                    "memory_toolset_20261030",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
