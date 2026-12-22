using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(BetaIncompleteContentBlockConverter))]
public record class BetaIncompleteContentBlock : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaIncompleteContentBlockType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaIncompleteTextBlock _ => BetaIncompleteContentBlockType.IncompleteText,
                BetaIncompleteThinkingBlock _ => BetaIncompleteContentBlockType.IncompleteThinking,
                BetaIncompleteToolUseBlock _ => BetaIncompleteContentBlockType.IncompleteToolUse,
                BetaIncompleteServerToolUseBlock _ =>
                    BetaIncompleteContentBlockType.IncompleteServerToolUse,
                BetaIncompleteMcpToolUseBlock _ =>
                    BetaIncompleteContentBlockType.IncompleteMcpToolUse,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaIncompleteContentBlockType>
                >(this.Json, "type"),
            };
        }
    }

    public string? Name
    {
        get
        {
            return this.Value switch
            {
                BetaIncompleteTextBlock _ => null,
                BetaIncompleteThinkingBlock _ => null,
                BetaIncompleteToolUseBlock x => x.Name,
                BetaIncompleteServerToolUseBlock x => x.Name,
                BetaIncompleteMcpToolUseBlock x => x.Name,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "name"),
            };
        }
    }

    public string? PartialJson
    {
        get
        {
            return this.Value switch
            {
                BetaIncompleteTextBlock _ => null,
                BetaIncompleteThinkingBlock _ => null,
                BetaIncompleteToolUseBlock x => x.PartialJson,
                BetaIncompleteServerToolUseBlock x => x.PartialJson,
                BetaIncompleteMcpToolUseBlock x => x.PartialJson,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "partial_json"
                ),
            };
        }
    }

    public string? ToolUseID
    {
        get
        {
            return this.Value switch
            {
                BetaIncompleteTextBlock _ => null,
                BetaIncompleteThinkingBlock _ => null,
                BetaIncompleteToolUseBlock x => x.ToolUseID,
                BetaIncompleteServerToolUseBlock x => x.ToolUseID,
                BetaIncompleteMcpToolUseBlock x => x.ToolUseID,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "tool_use_id"
                ),
            };
        }
    }

    public BetaToolUseCaller? Caller
    {
        get
        {
            return this.Value switch
            {
                BetaIncompleteTextBlock _ => null,
                BetaIncompleteThinkingBlock _ => null,
                BetaIncompleteToolUseBlock x => x.Caller,
                BetaIncompleteServerToolUseBlock x => x.Caller,
                BetaIncompleteMcpToolUseBlock _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<BetaToolUseCaller>(
                    this.Json,
                    "caller"
                ),
            };
        }
    }

    public BetaIncompleteContentBlock(BetaIncompleteTextBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaIncompleteContentBlock(
        BetaIncompleteThinkingBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaIncompleteContentBlock(BetaIncompleteToolUseBlock value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaIncompleteContentBlock(
        BetaIncompleteServerToolUseBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaIncompleteContentBlock(
        BetaIncompleteMcpToolUseBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaIncompleteContentBlock(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIncompleteTextBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickText(out var value)) {
    ///     // `value` is of type `BetaIncompleteTextBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickText([NotNullWhen(true)] out BetaIncompleteTextBlock? value)
    {
        value = this.Value as BetaIncompleteTextBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIncompleteThinkingBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickThinking(out var value)) {
    ///     // `value` is of type `BetaIncompleteThinkingBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickThinking([NotNullWhen(true)] out BetaIncompleteThinkingBlock? value)
    {
        value = this.Value as BetaIncompleteThinkingBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIncompleteToolUseBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolUse(out var value)) {
    ///     // `value` is of type `BetaIncompleteToolUseBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolUse([NotNullWhen(true)] out BetaIncompleteToolUseBlock? value)
    {
        value = this.Value as BetaIncompleteToolUseBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIncompleteServerToolUseBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickServerToolUse(out var value)) {
    ///     // `value` is of type `BetaIncompleteServerToolUseBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickServerToolUse(
        [NotNullWhen(true)] out BetaIncompleteServerToolUseBlock? value
    )
    {
        value = this.Value as BetaIncompleteServerToolUseBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIncompleteMcpToolUseBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMcpToolUse(out var value)) {
    ///     // `value` is of type `BetaIncompleteMcpToolUseBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMcpToolUse([NotNullWhen(true)] out BetaIncompleteMcpToolUseBlock? value)
    {
        value = this.Value as BetaIncompleteMcpToolUseBlock;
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
    ///     (BetaIncompleteTextBlock value) =&gt; {...},
    ///     (BetaIncompleteThinkingBlock value) =&gt; {...},
    ///     (BetaIncompleteToolUseBlock value) =&gt; {...},
    ///     (BetaIncompleteServerToolUseBlock value) =&gt; {...},
    ///     (BetaIncompleteMcpToolUseBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaIncompleteTextBlock> text,
        System::Action<BetaIncompleteThinkingBlock> thinking,
        System::Action<BetaIncompleteToolUseBlock> toolUse,
        System::Action<BetaIncompleteServerToolUseBlock> serverToolUse,
        System::Action<BetaIncompleteMcpToolUseBlock> mcpToolUse
    )
    {
        switch (this.Value)
        {
            case BetaIncompleteTextBlock value:
                text(value);
                break;
            case BetaIncompleteThinkingBlock value:
                thinking(value);
                break;
            case BetaIncompleteToolUseBlock value:
                toolUse(value);
                break;
            case BetaIncompleteServerToolUseBlock value:
                serverToolUse(value);
                break;
            case BetaIncompleteMcpToolUseBlock value:
                mcpToolUse(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaIncompleteContentBlock"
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
    ///     (BetaIncompleteTextBlock value) =&gt; {...},
    ///     (BetaIncompleteThinkingBlock value) =&gt; {...},
    ///     (BetaIncompleteToolUseBlock value) =&gt; {...},
    ///     (BetaIncompleteServerToolUseBlock value) =&gt; {...},
    ///     (BetaIncompleteMcpToolUseBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaIncompleteTextBlock, T> text,
        System::Func<BetaIncompleteThinkingBlock, T> thinking,
        System::Func<BetaIncompleteToolUseBlock, T> toolUse,
        System::Func<BetaIncompleteServerToolUseBlock, T> serverToolUse,
        System::Func<BetaIncompleteMcpToolUseBlock, T> mcpToolUse
    )
    {
        return this.Value switch
        {
            BetaIncompleteTextBlock value => text(value),
            BetaIncompleteThinkingBlock value => thinking(value),
            BetaIncompleteToolUseBlock value => toolUse(value),
            BetaIncompleteServerToolUseBlock value => serverToolUse(value),
            BetaIncompleteMcpToolUseBlock value => mcpToolUse(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaIncompleteContentBlock"
            ),
        };
    }

    public static implicit operator BetaIncompleteContentBlock(BetaIncompleteTextBlock value) =>
        new(value);

    public static implicit operator BetaIncompleteContentBlock(BetaIncompleteThinkingBlock value) =>
        new(value);

    public static implicit operator BetaIncompleteContentBlock(BetaIncompleteToolUseBlock value) =>
        new(value);

    public static implicit operator BetaIncompleteContentBlock(
        BetaIncompleteServerToolUseBlock value
    ) => new(value);

    public static implicit operator BetaIncompleteContentBlock(
        BetaIncompleteMcpToolUseBlock value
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
                "Data did not match any variant of BetaIncompleteContentBlock"
            );
        }
        this.Switch(
            (text) => text.Validate(),
            (thinking) => thinking.Validate(),
            (toolUse) => toolUse.Validate(),
            (serverToolUse) => serverToolUse.Validate(),
            (mcpToolUse) => mcpToolUse.Validate()
        );
    }

    public virtual bool Equals(BetaIncompleteContentBlock? other) =>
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
            BetaIncompleteTextBlock _ => 0,
            BetaIncompleteThinkingBlock _ => 1,
            BetaIncompleteToolUseBlock _ => 2,
            BetaIncompleteServerToolUseBlock _ => 3,
            BetaIncompleteMcpToolUseBlock _ => 4,
            _ => -1,
        };
    }
}

sealed class BetaIncompleteContentBlockConverter : JsonConverter<BetaIncompleteContentBlock>
{
    public override BetaIncompleteContentBlock? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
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
            case "incomplete_text":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaIncompleteTextBlock>(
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
            case "incomplete_thinking":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaIncompleteThinkingBlock>(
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
            case "incomplete_tool_use":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaIncompleteToolUseBlock>(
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
            case "incomplete_server_tool_use":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaIncompleteServerToolUseBlock>(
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
            case "incomplete_mcp_tool_use":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaIncompleteMcpToolUseBlock>(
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
                return new BetaIncompleteContentBlock(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaIncompleteContentBlock value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaIncompleteContentBlockTypeConverter))]
public enum BetaIncompleteContentBlockType
{
    IncompleteText = 1247530472,
    IncompleteThinking = 1255959632,
    IncompleteToolUse = 1925160938,
    IncompleteServerToolUse = 1907621792,
    IncompleteMcpToolUse = 1268991728,
}

sealed class BetaIncompleteContentBlockTypeConverter : JsonConverter<BetaIncompleteContentBlockType>
{
    public override BetaIncompleteContentBlockType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "incomplete_text" => BetaIncompleteContentBlockType.IncompleteText,
            "incomplete_thinking" => BetaIncompleteContentBlockType.IncompleteThinking,
            "incomplete_tool_use" => BetaIncompleteContentBlockType.IncompleteToolUse,
            "incomplete_server_tool_use" => BetaIncompleteContentBlockType.IncompleteServerToolUse,
            "incomplete_mcp_tool_use" => BetaIncompleteContentBlockType.IncompleteMcpToolUse,
            _ => (BetaIncompleteContentBlockType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaIncompleteContentBlockType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaIncompleteContentBlockType.IncompleteText => "incomplete_text",
                BetaIncompleteContentBlockType.IncompleteThinking => "incomplete_thinking",
                BetaIncompleteContentBlockType.IncompleteToolUse => "incomplete_tool_use",
                BetaIncompleteContentBlockType.IncompleteServerToolUse =>
                    "incomplete_server_tool_use",
                BetaIncompleteContentBlockType.IncompleteMcpToolUse => "incomplete_mcp_tool_use",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
