using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// Union type for tool configurations in the tools array of an agent on Amazon Bedrock.
///
/// <para>Amazon Bedrock does not support the `web_fetch` and `web_search` tools,
/// so `agent_toolset_20260401` holds only `bash`, `read`, `write`, `edit`, `glob`
/// and `grep`. A request fails with a 400 error if a `configs` entry of an `agent_toolset_20260401`
/// tool names `web_fetch` or `web_search`, even with `enabled: false`.</para>
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockAgentToolParamsConverter))]
public record class BetaManagedAgentsBedrockAgentToolParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockAgentToolParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                Agents::BetaManagedAgentsAgentToolset20260401Params _ =>
                    BetaManagedAgentsBedrockAgentToolParamsType.AgentToolset20260401,
                Agents::BetaManagedAgentsMcpToolsetParams _ =>
                    BetaManagedAgentsBedrockAgentToolParamsType.McpToolset,
                Agents::BetaManagedAgentsCustomToolParams _ =>
                    BetaManagedAgentsBedrockAgentToolParamsType.Custom,
                BetaManagedAgentsMemoryToolset20261030Params _ =>
                    BetaManagedAgentsBedrockAgentToolParamsType.MemoryToolset20261030,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockAgentToolParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockAgentToolParams(
        Agents::BetaManagedAgentsAgentToolset20260401Params value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockAgentToolParams(
        Agents::BetaManagedAgentsMcpToolsetParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockAgentToolParams(
        Agents::BetaManagedAgentsCustomToolParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockAgentToolParams(
        BetaManagedAgentsMemoryToolset20261030Params value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockAgentToolParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsAgentToolset20260401Params"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentToolset20260401(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsAgentToolset20260401Params`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentToolset20260401(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsAgentToolset20260401Params? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsAgentToolset20260401Params;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsMcpToolsetParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMcpToolset(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsMcpToolsetParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMcpToolset(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsMcpToolsetParams? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsMcpToolsetParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsCustomToolParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustom(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsCustomToolParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustom(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsCustomToolParams? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsCustomToolParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMemoryToolset20261030Params"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMemoryToolset20261030(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMemoryToolset20261030Params`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMemoryToolset20261030(
        [NotNullWhen(true)] out BetaManagedAgentsMemoryToolset20261030Params? value
    )
    {
        value = this.Value as BetaManagedAgentsMemoryToolset20261030Params;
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
    ///     (Agents::BetaManagedAgentsAgentToolset20260401Params value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsMcpToolsetParams value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsCustomToolParams value) =&gt; {...},
    ///     (BetaManagedAgentsMemoryToolset20261030Params value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<Agents::BetaManagedAgentsAgentToolset20260401Params> agentToolset20260401,
        Action<Agents::BetaManagedAgentsMcpToolsetParams> mcpToolset,
        Action<Agents::BetaManagedAgentsCustomToolParams> custom,
        Action<BetaManagedAgentsMemoryToolset20261030Params> memoryToolset20261030
    )
    {
        switch (this.Value)
        {
            case Agents::BetaManagedAgentsAgentToolset20260401Params value:
                agentToolset20260401(value);
                break;
            case Agents::BetaManagedAgentsMcpToolsetParams value:
                mcpToolset(value);
                break;
            case Agents::BetaManagedAgentsCustomToolParams value:
                custom(value);
                break;
            case BetaManagedAgentsMemoryToolset20261030Params value:
                memoryToolset20261030(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockAgentToolParams"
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
    ///     (Agents::BetaManagedAgentsAgentToolset20260401Params value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsMcpToolsetParams value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsCustomToolParams value) =&gt; {...},
    ///     (BetaManagedAgentsMemoryToolset20261030Params value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<Agents::BetaManagedAgentsAgentToolset20260401Params, T> agentToolset20260401,
        Func<Agents::BetaManagedAgentsMcpToolsetParams, T> mcpToolset,
        Func<Agents::BetaManagedAgentsCustomToolParams, T> custom,
        Func<BetaManagedAgentsMemoryToolset20261030Params, T> memoryToolset20261030
    )
    {
        return this.Value switch
        {
            Agents::BetaManagedAgentsAgentToolset20260401Params value => agentToolset20260401(
                value
            ),
            Agents::BetaManagedAgentsMcpToolsetParams value => mcpToolset(value),
            Agents::BetaManagedAgentsCustomToolParams value => custom(value),
            BetaManagedAgentsMemoryToolset20261030Params value => memoryToolset20261030(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockAgentToolParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockAgentToolParams(
        Agents::BetaManagedAgentsAgentToolset20260401Params value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockAgentToolParams(
        Agents::BetaManagedAgentsMcpToolsetParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockAgentToolParams(
        Agents::BetaManagedAgentsCustomToolParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockAgentToolParams(
        BetaManagedAgentsMemoryToolset20261030Params value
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
                "Data did not match any variant of BetaManagedAgentsBedrockAgentToolParams"
            );
        }
        this.Switch(
            (agentToolset20260401) => agentToolset20260401.Validate(),
            (mcpToolset) => mcpToolset.Validate(),
            (custom) => custom.Validate(),
            (memoryToolset20261030) => memoryToolset20261030.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsBedrockAgentToolParams? other) =>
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
            Agents::BetaManagedAgentsAgentToolset20260401Params _ => 0,
            Agents::BetaManagedAgentsMcpToolsetParams _ => 1,
            Agents::BetaManagedAgentsCustomToolParams _ => 2,
            BetaManagedAgentsMemoryToolset20261030Params _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockAgentToolParamsConverter
    : JsonConverter<BetaManagedAgentsBedrockAgentToolParams>
{
    public override BetaManagedAgentsBedrockAgentToolParams? Read(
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
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsAgentToolset20260401Params>(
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
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsMcpToolsetParams>(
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
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsCustomToolParams>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsMemoryToolset20261030Params>(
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
                return new BetaManagedAgentsBedrockAgentToolParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockAgentToolParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockAgentToolParamsTypeConverter))]
public enum BetaManagedAgentsBedrockAgentToolParamsType
{
    AgentToolset20260401 = 1856841940,
    McpToolset = 1798358468,
    Custom = 201725516,
    MemoryToolset20261030 = 122014188,
}

sealed class BetaManagedAgentsBedrockAgentToolParamsTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockAgentToolParamsType>
{
    public override BetaManagedAgentsBedrockAgentToolParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "agent_toolset_20260401" =>
                BetaManagedAgentsBedrockAgentToolParamsType.AgentToolset20260401,
            "mcp_toolset" => BetaManagedAgentsBedrockAgentToolParamsType.McpToolset,
            "custom" => BetaManagedAgentsBedrockAgentToolParamsType.Custom,
            "memory_toolset_20261030" =>
                BetaManagedAgentsBedrockAgentToolParamsType.MemoryToolset20261030,
            _ => (BetaManagedAgentsBedrockAgentToolParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockAgentToolParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockAgentToolParamsType.AgentToolset20260401 =>
                    "agent_toolset_20260401",
                BetaManagedAgentsBedrockAgentToolParamsType.McpToolset => "mcp_toolset",
                BetaManagedAgentsBedrockAgentToolParamsType.Custom => "custom",
                BetaManagedAgentsBedrockAgentToolParamsType.MemoryToolset20261030 =>
                    "memory_toolset_20261030",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
