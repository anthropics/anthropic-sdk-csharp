using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// An entry of a `compaction` block's `tool_changes`: a tool the compacted range
/// made available, as a reference to a `tools` entry or MCP toolset, or as the tool
/// definition in effect at the end of the range, by value. Send it back unchanged.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaResponseToolAdditionBlock, BetaResponseToolAdditionBlockFromRaw>)
)]
public sealed record class BetaResponseToolAdditionBlock : JsonModel
{
    /// <summary>
    /// The tool made available: a reference to a `tools` entry or MCP toolset, or
    /// a `tool_definition` carrying the definition by value.
    /// </summary>
    public required BetaResponseToolAdditionBlockTool Tool
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaResponseToolAdditionBlockTool>("tool");
        }
        init { this._rawData.Set("tool", value); }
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
        this.Tool.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("tool_addition")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaResponseToolAdditionBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("tool_addition");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaResponseToolAdditionBlock(
        BetaResponseToolAdditionBlock betaResponseToolAdditionBlock
    )
        : base(betaResponseToolAdditionBlock) { }
#pragma warning restore CS8618

    public BetaResponseToolAdditionBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("tool_addition");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaResponseToolAdditionBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaResponseToolAdditionBlockFromRaw.FromRawUnchecked"/>
    public static BetaResponseToolAdditionBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaResponseToolAdditionBlock(BetaResponseToolAdditionBlockTool tool)
        : this()
    {
        this.Tool = tool;
    }
}

class BetaResponseToolAdditionBlockFromRaw : IFromRawJson<BetaResponseToolAdditionBlock>
{
    /// <inheritdoc/>
    public BetaResponseToolAdditionBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaResponseToolAdditionBlock.FromRawUnchecked(rawData);
}

/// <summary>
/// The tool made available: a reference to a `tools` entry or MCP toolset, or a `tool_definition`
/// carrying the definition by value.
/// </summary>
[JsonConverter(typeof(BetaResponseToolAdditionBlockToolConverter))]
public record class BetaResponseToolAdditionBlockTool : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string? Name
    {
        get
        {
            return this.Value switch
            {
                BetaResponseToolChangeToolReference x => x.Name,
                BetaResponseToolChangeMcpToolReference x => x.Name,
                BetaResponseToolChangeMcpToolsetReference _ => null,
                BetaToolChangeToolDefinition _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "name"),
            };
        }
    }

    public ApiEnum<string, BetaResponseToolAdditionBlockToolType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaResponseToolChangeToolReference _ =>
                    BetaResponseToolAdditionBlockToolType.ToolReference,
                BetaResponseToolChangeMcpToolReference _ =>
                    BetaResponseToolAdditionBlockToolType.McpToolReference,
                BetaResponseToolChangeMcpToolsetReference _ =>
                    BetaResponseToolAdditionBlockToolType.McpToolsetReference,
                BetaToolChangeToolDefinition _ =>
                    BetaResponseToolAdditionBlockToolType.ToolDefinition,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaResponseToolAdditionBlockToolType>
                >(this.Json, "type"),
            };
        }
    }

    public string? ServerName
    {
        get
        {
            return this.Value switch
            {
                BetaResponseToolChangeToolReference _ => null,
                BetaResponseToolChangeMcpToolReference x => x.ServerName,
                BetaResponseToolChangeMcpToolsetReference x => x.ServerName,
                BetaToolChangeToolDefinition _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "server_name"
                ),
            };
        }
    }

    public BetaResponseToolAdditionBlockTool(
        BetaResponseToolChangeToolReference value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaResponseToolAdditionBlockTool(
        BetaResponseToolChangeMcpToolReference value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaResponseToolAdditionBlockTool(
        BetaResponseToolChangeMcpToolsetReference value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaResponseToolAdditionBlockTool(
        BetaToolChangeToolDefinition value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaResponseToolAdditionBlockTool(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaResponseToolChangeToolReference"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaResponseToolChangeToolReference(out var value)) {
    ///     // `value` is of type `BetaResponseToolChangeToolReference`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaResponseToolChangeToolReference(
        [NotNullWhen(true)] out BetaResponseToolChangeToolReference? value
    )
    {
        value = this.Value as BetaResponseToolChangeToolReference;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaResponseToolChangeMcpToolReference"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaResponseToolChangeMcpToolReference(out var value)) {
    ///     // `value` is of type `BetaResponseToolChangeMcpToolReference`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaResponseToolChangeMcpToolReference(
        [NotNullWhen(true)] out BetaResponseToolChangeMcpToolReference? value
    )
    {
        value = this.Value as BetaResponseToolChangeMcpToolReference;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaResponseToolChangeMcpToolsetReference"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaResponseToolChangeMcpToolsetReference(out var value)) {
    ///     // `value` is of type `BetaResponseToolChangeMcpToolsetReference`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaResponseToolChangeMcpToolsetReference(
        [NotNullWhen(true)] out BetaResponseToolChangeMcpToolsetReference? value
    )
    {
        value = this.Value as BetaResponseToolChangeMcpToolsetReference;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolChangeToolDefinition"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolChangeToolDefinition(out var value)) {
    ///     // `value` is of type `BetaToolChangeToolDefinition`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolChangeToolDefinition(
        [NotNullWhen(true)] out BetaToolChangeToolDefinition? value
    )
    {
        value = this.Value as BetaToolChangeToolDefinition;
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
    ///     (BetaResponseToolChangeToolReference value) =&gt; {...},
    ///     (BetaResponseToolChangeMcpToolReference value) =&gt; {...},
    ///     (BetaResponseToolChangeMcpToolsetReference value) =&gt; {...},
    ///     (BetaToolChangeToolDefinition value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaResponseToolChangeToolReference> betaResponseToolChangeToolReference,
        System::Action<BetaResponseToolChangeMcpToolReference> betaResponseToolChangeMcpToolReference,
        System::Action<BetaResponseToolChangeMcpToolsetReference> betaResponseToolChangeMcpToolsetReference,
        System::Action<BetaToolChangeToolDefinition> betaToolChangeToolDefinition
    )
    {
        switch (this.Value)
        {
            case BetaResponseToolChangeToolReference value:
                betaResponseToolChangeToolReference(value);
                break;
            case BetaResponseToolChangeMcpToolReference value:
                betaResponseToolChangeMcpToolReference(value);
                break;
            case BetaResponseToolChangeMcpToolsetReference value:
                betaResponseToolChangeMcpToolsetReference(value);
                break;
            case BetaToolChangeToolDefinition value:
                betaToolChangeToolDefinition(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaResponseToolAdditionBlockTool"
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
    ///     (BetaResponseToolChangeToolReference value) =&gt; {...},
    ///     (BetaResponseToolChangeMcpToolReference value) =&gt; {...},
    ///     (BetaResponseToolChangeMcpToolsetReference value) =&gt; {...},
    ///     (BetaToolChangeToolDefinition value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaResponseToolChangeToolReference, T> betaResponseToolChangeToolReference,
        System::Func<
            BetaResponseToolChangeMcpToolReference,
            T
        > betaResponseToolChangeMcpToolReference,
        System::Func<
            BetaResponseToolChangeMcpToolsetReference,
            T
        > betaResponseToolChangeMcpToolsetReference,
        System::Func<BetaToolChangeToolDefinition, T> betaToolChangeToolDefinition
    )
    {
        return this.Value switch
        {
            BetaResponseToolChangeToolReference value => betaResponseToolChangeToolReference(value),
            BetaResponseToolChangeMcpToolReference value => betaResponseToolChangeMcpToolReference(
                value
            ),
            BetaResponseToolChangeMcpToolsetReference value =>
                betaResponseToolChangeMcpToolsetReference(value),
            BetaToolChangeToolDefinition value => betaToolChangeToolDefinition(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaResponseToolAdditionBlockTool"
            ),
        };
    }

    public static implicit operator BetaResponseToolAdditionBlockTool(
        BetaResponseToolChangeToolReference value
    ) => new(value);

    public static implicit operator BetaResponseToolAdditionBlockTool(
        BetaResponseToolChangeMcpToolReference value
    ) => new(value);

    public static implicit operator BetaResponseToolAdditionBlockTool(
        BetaResponseToolChangeMcpToolsetReference value
    ) => new(value);

    public static implicit operator BetaResponseToolAdditionBlockTool(
        BetaToolChangeToolDefinition value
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
                "Data did not match any variant of BetaResponseToolAdditionBlockTool"
            );
        }
        this.Switch(
            (betaResponseToolChangeToolReference) => betaResponseToolChangeToolReference.Validate(),
            (betaResponseToolChangeMcpToolReference) =>
                betaResponseToolChangeMcpToolReference.Validate(),
            (betaResponseToolChangeMcpToolsetReference) =>
                betaResponseToolChangeMcpToolsetReference.Validate(),
            (betaToolChangeToolDefinition) => betaToolChangeToolDefinition.Validate()
        );
    }

    public virtual bool Equals(BetaResponseToolAdditionBlockTool? other) =>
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
            BetaResponseToolChangeToolReference _ => 0,
            BetaResponseToolChangeMcpToolReference _ => 1,
            BetaResponseToolChangeMcpToolsetReference _ => 2,
            BetaToolChangeToolDefinition _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaResponseToolAdditionBlockToolConverter
    : JsonConverter<BetaResponseToolAdditionBlockTool>
{
    public override BetaResponseToolAdditionBlockTool? Read(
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
            case "tool_reference":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaResponseToolChangeToolReference>(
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
            case "mcp_tool_reference":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaResponseToolChangeMcpToolReference>(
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
            case "mcp_toolset_reference":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaResponseToolChangeMcpToolsetReference>(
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
            case "tool_definition":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaToolChangeToolDefinition>(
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
                return new BetaResponseToolAdditionBlockTool(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaResponseToolAdditionBlockTool value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaResponseToolAdditionBlockToolTypeConverter))]
public enum BetaResponseToolAdditionBlockToolType
{
    ToolReference = 0,
    McpToolReference = 1,
    McpToolsetReference = 2,
    ToolDefinition = 3,
}

sealed class BetaResponseToolAdditionBlockToolTypeConverter
    : JsonConverter<BetaResponseToolAdditionBlockToolType>
{
    public override BetaResponseToolAdditionBlockToolType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "tool_reference" => BetaResponseToolAdditionBlockToolType.ToolReference,
            "mcp_tool_reference" => BetaResponseToolAdditionBlockToolType.McpToolReference,
            "mcp_toolset_reference" => BetaResponseToolAdditionBlockToolType.McpToolsetReference,
            "tool_definition" => BetaResponseToolAdditionBlockToolType.ToolDefinition,
            _ => (BetaResponseToolAdditionBlockToolType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaResponseToolAdditionBlockToolType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaResponseToolAdditionBlockToolType.ToolReference => "tool_reference",
                BetaResponseToolAdditionBlockToolType.McpToolReference => "mcp_tool_reference",
                BetaResponseToolAdditionBlockToolType.McpToolsetReference =>
                    "mcp_toolset_reference",
                BetaResponseToolAdditionBlockToolType.ToolDefinition => "tool_definition",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
