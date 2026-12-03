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
/// Mid-conversation directive to make a tool available.
///
/// <para>``tool`` is a reference to a tool (or MCP toolset) declared in the request's
/// ``tools``. Under the ``inline-tools-2026-09-15`` beta it may instead be a reference
/// to a tool defined earlier in ``messages``, or a ``tool_definition`` object that
/// carries an inline tool definition in ``definition`` (the same object a ``tools``
/// entry holds). An ``mcp_toolset`` definition also requires the ``mcp-client-2026-09-15``
/// beta. The tool is offered to the model from this point in the conversation onward.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaRequestToolAdditionBlock, BetaRequestToolAdditionBlockFromRaw>)
)]
public sealed record class BetaRequestToolAdditionBlock : JsonModel
{
    public required BetaRequestToolAdditionBlockTool Tool
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaRequestToolAdditionBlockTool>("tool");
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
        this.Tool.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("tool_addition")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        this.CacheControl?.Validate();
    }

    public BetaRequestToolAdditionBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("tool_addition");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaRequestToolAdditionBlock(BetaRequestToolAdditionBlock betaRequestToolAdditionBlock)
        : base(betaRequestToolAdditionBlock) { }
#pragma warning restore CS8618

    public BetaRequestToolAdditionBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("tool_addition");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaRequestToolAdditionBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaRequestToolAdditionBlockFromRaw.FromRawUnchecked"/>
    public static BetaRequestToolAdditionBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaRequestToolAdditionBlock(BetaRequestToolAdditionBlockTool tool)
        : this()
    {
        this.Tool = tool;
    }
}

class BetaRequestToolAdditionBlockFromRaw : IFromRawJson<BetaRequestToolAdditionBlock>
{
    /// <inheritdoc/>
    public BetaRequestToolAdditionBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaRequestToolAdditionBlock.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(BetaRequestToolAdditionBlockToolConverter))]
public record class BetaRequestToolAdditionBlockTool : ModelBase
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
                BetaToolChangeToolReference x => x.Name,
                BetaToolChangeMcpToolReference x => x.Name,
                BetaToolChangeMcpToolsetReference _ => null,
                BetaToolChangeToolDefinitionParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "name"),
            };
        }
    }

    public ApiEnum<string, BetaRequestToolAdditionBlockToolType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaToolChangeToolReference _ => BetaRequestToolAdditionBlockToolType.ToolReference,
                BetaToolChangeMcpToolReference _ =>
                    BetaRequestToolAdditionBlockToolType.McpToolReference,
                BetaToolChangeMcpToolsetReference _ =>
                    BetaRequestToolAdditionBlockToolType.McpToolsetReference,
                BetaToolChangeToolDefinitionParam _ =>
                    BetaRequestToolAdditionBlockToolType.ToolDefinition,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaRequestToolAdditionBlockToolType>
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
                BetaToolChangeToolReference _ => null,
                BetaToolChangeMcpToolReference x => x.ServerName,
                BetaToolChangeMcpToolsetReference x => x.ServerName,
                BetaToolChangeToolDefinitionParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "server_name"
                ),
            };
        }
    }

    public BetaRequestToolAdditionBlockTool(
        BetaToolChangeToolReference value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRequestToolAdditionBlockTool(
        BetaToolChangeMcpToolReference value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRequestToolAdditionBlockTool(
        BetaToolChangeMcpToolsetReference value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRequestToolAdditionBlockTool(
        BetaToolChangeToolDefinitionParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRequestToolAdditionBlockTool(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolChangeToolReference"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolChangeToolReference(out var value)) {
    ///     // `value` is of type `BetaToolChangeToolReference`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolChangeToolReference(
        [NotNullWhen(true)] out BetaToolChangeToolReference? value
    )
    {
        value = this.Value as BetaToolChangeToolReference;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolChangeMcpToolReference"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolChangeMcpToolReference(out var value)) {
    ///     // `value` is of type `BetaToolChangeMcpToolReference`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolChangeMcpToolReference(
        [NotNullWhen(true)] out BetaToolChangeMcpToolReference? value
    )
    {
        value = this.Value as BetaToolChangeMcpToolReference;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolChangeMcpToolsetReference"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolChangeMcpToolsetReference(out var value)) {
    ///     // `value` is of type `BetaToolChangeMcpToolsetReference`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolChangeMcpToolsetReference(
        [NotNullWhen(true)] out BetaToolChangeMcpToolsetReference? value
    )
    {
        value = this.Value as BetaToolChangeMcpToolsetReference;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolChangeToolDefinitionParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaToolChangeToolDefinitionParam(out var value)) {
    ///     // `value` is of type `BetaToolChangeToolDefinitionParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaToolChangeToolDefinitionParam(
        [NotNullWhen(true)] out BetaToolChangeToolDefinitionParam? value
    )
    {
        value = this.Value as BetaToolChangeToolDefinitionParam;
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
    ///     (BetaToolChangeToolReference value) =&gt; {...},
    ///     (BetaToolChangeMcpToolReference value) =&gt; {...},
    ///     (BetaToolChangeMcpToolsetReference value) =&gt; {...},
    ///     (BetaToolChangeToolDefinitionParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaToolChangeToolReference> betaToolChangeToolReference,
        System::Action<BetaToolChangeMcpToolReference> betaToolChangeMcpToolReference,
        System::Action<BetaToolChangeMcpToolsetReference> betaToolChangeMcpToolsetReference,
        System::Action<BetaToolChangeToolDefinitionParam> betaToolChangeToolDefinitionParam
    )
    {
        switch (this.Value)
        {
            case BetaToolChangeToolReference value:
                betaToolChangeToolReference(value);
                break;
            case BetaToolChangeMcpToolReference value:
                betaToolChangeMcpToolReference(value);
                break;
            case BetaToolChangeMcpToolsetReference value:
                betaToolChangeMcpToolsetReference(value);
                break;
            case BetaToolChangeToolDefinitionParam value:
                betaToolChangeToolDefinitionParam(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaRequestToolAdditionBlockTool"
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
    ///     (BetaToolChangeToolReference value) =&gt; {...},
    ///     (BetaToolChangeMcpToolReference value) =&gt; {...},
    ///     (BetaToolChangeMcpToolsetReference value) =&gt; {...},
    ///     (BetaToolChangeToolDefinitionParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaToolChangeToolReference, T> betaToolChangeToolReference,
        System::Func<BetaToolChangeMcpToolReference, T> betaToolChangeMcpToolReference,
        System::Func<BetaToolChangeMcpToolsetReference, T> betaToolChangeMcpToolsetReference,
        System::Func<BetaToolChangeToolDefinitionParam, T> betaToolChangeToolDefinitionParam
    )
    {
        return this.Value switch
        {
            BetaToolChangeToolReference value => betaToolChangeToolReference(value),
            BetaToolChangeMcpToolReference value => betaToolChangeMcpToolReference(value),
            BetaToolChangeMcpToolsetReference value => betaToolChangeMcpToolsetReference(value),
            BetaToolChangeToolDefinitionParam value => betaToolChangeToolDefinitionParam(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaRequestToolAdditionBlockTool"
            ),
        };
    }

    public static implicit operator BetaRequestToolAdditionBlockTool(
        BetaToolChangeToolReference value
    ) => new(value);

    public static implicit operator BetaRequestToolAdditionBlockTool(
        BetaToolChangeMcpToolReference value
    ) => new(value);

    public static implicit operator BetaRequestToolAdditionBlockTool(
        BetaToolChangeMcpToolsetReference value
    ) => new(value);

    public static implicit operator BetaRequestToolAdditionBlockTool(
        BetaToolChangeToolDefinitionParam value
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
                "Data did not match any variant of BetaRequestToolAdditionBlockTool"
            );
        }
        this.Switch(
            (betaToolChangeToolReference) => betaToolChangeToolReference.Validate(),
            (betaToolChangeMcpToolReference) => betaToolChangeMcpToolReference.Validate(),
            (betaToolChangeMcpToolsetReference) => betaToolChangeMcpToolsetReference.Validate(),
            (betaToolChangeToolDefinitionParam) => betaToolChangeToolDefinitionParam.Validate()
        );
    }

    public virtual bool Equals(BetaRequestToolAdditionBlockTool? other) =>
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
            BetaToolChangeToolReference _ => 0,
            BetaToolChangeMcpToolReference _ => 1,
            BetaToolChangeMcpToolsetReference _ => 2,
            BetaToolChangeToolDefinitionParam _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaRequestToolAdditionBlockToolConverter
    : JsonConverter<BetaRequestToolAdditionBlockTool>
{
    public override BetaRequestToolAdditionBlockTool? Read(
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
                    var deserialized = JsonSerializer.Deserialize<BetaToolChangeToolReference>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaToolChangeMcpToolReference>(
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
                        JsonSerializer.Deserialize<BetaToolChangeMcpToolsetReference>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaToolChangeToolDefinitionParam>(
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
                return new BetaRequestToolAdditionBlockTool(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaRequestToolAdditionBlockTool value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaRequestToolAdditionBlockToolTypeConverter))]
public enum BetaRequestToolAdditionBlockToolType
{
    ToolReference = 0,
    McpToolReference = 1,
    McpToolsetReference = 2,
    ToolDefinition = 3,
}

sealed class BetaRequestToolAdditionBlockToolTypeConverter
    : JsonConverter<BetaRequestToolAdditionBlockToolType>
{
    public override BetaRequestToolAdditionBlockToolType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "tool_reference" => BetaRequestToolAdditionBlockToolType.ToolReference,
            "mcp_tool_reference" => BetaRequestToolAdditionBlockToolType.McpToolReference,
            "mcp_toolset_reference" => BetaRequestToolAdditionBlockToolType.McpToolsetReference,
            "tool_definition" => BetaRequestToolAdditionBlockToolType.ToolDefinition,
            _ => (BetaRequestToolAdditionBlockToolType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaRequestToolAdditionBlockToolType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaRequestToolAdditionBlockToolType.ToolReference => "tool_reference",
                BetaRequestToolAdditionBlockToolType.McpToolReference => "mcp_tool_reference",
                BetaRequestToolAdditionBlockToolType.McpToolsetReference => "mcp_toolset_reference",
                BetaRequestToolAdditionBlockToolType.ToolDefinition => "tool_definition",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
