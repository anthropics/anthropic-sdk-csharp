using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// Union type for event parameters that can be sent to a session.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsEventParamsConverter))]
public record class BetaManagedAgentsEventParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsEventParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEventParams _ =>
                    BetaManagedAgentsEventParamsType.UserMessage,
                BetaManagedAgentsUserInterruptEventParams _ =>
                    BetaManagedAgentsEventParamsType.UserInterrupt,
                BetaManagedAgentsUserToolConfirmationEventParams _ =>
                    BetaManagedAgentsEventParamsType.UserToolConfirmation,
                BetaManagedAgentsUserCustomToolResultEventParams _ =>
                    BetaManagedAgentsEventParamsType.UserCustomToolResult,
                BetaManagedAgentsUserDefineOutcomeEventParams _ =>
                    BetaManagedAgentsEventParamsType.UserDefineOutcome,
                BetaManagedAgentsUserToolResultEventParams _ =>
                    BetaManagedAgentsEventParamsType.UserToolResult,
                BetaManagedAgentsSystemMessageEventParams _ =>
                    BetaManagedAgentsEventParamsType.SystemMessage,
                BetaManagedAgentsUserMcpSkillConfirmationEventParams _ =>
                    BetaManagedAgentsEventParamsType.UserMcpSkillConfirmation,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsEventParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public string? ToolUseID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEventParams _ => null,
                BetaManagedAgentsUserInterruptEventParams _ => null,
                BetaManagedAgentsUserToolConfirmationEventParams x => x.ToolUseID,
                BetaManagedAgentsUserCustomToolResultEventParams _ => null,
                BetaManagedAgentsUserDefineOutcomeEventParams _ => null,
                BetaManagedAgentsUserToolResultEventParams x => x.ToolUseID,
                BetaManagedAgentsSystemMessageEventParams _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEventParams _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "tool_use_id"
                ),
            };
        }
    }

    public bool? IsError
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEventParams _ => null,
                BetaManagedAgentsUserInterruptEventParams _ => null,
                BetaManagedAgentsUserToolConfirmationEventParams _ => null,
                BetaManagedAgentsUserCustomToolResultEventParams x => x.IsError,
                BetaManagedAgentsUserDefineOutcomeEventParams _ => null,
                BetaManagedAgentsUserToolResultEventParams x => x.IsError,
                BetaManagedAgentsSystemMessageEventParams _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEventParams _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(this.Json, "is_error"),
            };
        }
    }

    public BetaManagedAgentsEventParams(
        BetaManagedAgentsUserMessageEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsEventParams(
        BetaManagedAgentsUserInterruptEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsEventParams(
        BetaManagedAgentsUserToolConfirmationEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsEventParams(
        BetaManagedAgentsUserCustomToolResultEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsEventParams(
        BetaManagedAgentsUserDefineOutcomeEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsEventParams(
        BetaManagedAgentsUserToolResultEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsEventParams(
        BetaManagedAgentsSystemMessageEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsEventParams(
        BetaManagedAgentsUserMcpSkillConfirmationEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsEventParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserMessageEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserMessage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserMessageEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserMessage(
        [NotNullWhen(true)] out BetaManagedAgentsUserMessageEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsUserMessageEventParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserInterruptEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserInterrupt(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserInterruptEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserInterrupt(
        [NotNullWhen(true)] out BetaManagedAgentsUserInterruptEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsUserInterruptEventParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserToolConfirmationEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserToolConfirmation(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserToolConfirmationEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserToolConfirmation(
        [NotNullWhen(true)] out BetaManagedAgentsUserToolConfirmationEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsUserToolConfirmationEventParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserCustomToolResultEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserCustomToolResult(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserCustomToolResultEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserCustomToolResult(
        [NotNullWhen(true)] out BetaManagedAgentsUserCustomToolResultEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsUserCustomToolResultEventParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserDefineOutcomeEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserDefineOutcome(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserDefineOutcomeEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserDefineOutcome(
        [NotNullWhen(true)] out BetaManagedAgentsUserDefineOutcomeEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsUserDefineOutcomeEventParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserToolResultEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserToolResult(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserToolResultEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserToolResult(
        [NotNullWhen(true)] out BetaManagedAgentsUserToolResultEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsUserToolResultEventParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSystemMessageEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSystemMessage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSystemMessageEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSystemMessage(
        [NotNullWhen(true)] out BetaManagedAgentsSystemMessageEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsSystemMessageEventParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserMcpSkillConfirmationEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserMcpSkillConfirmation(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserMcpSkillConfirmationEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserMcpSkillConfirmation(
        [NotNullWhen(true)] out BetaManagedAgentsUserMcpSkillConfirmationEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsUserMcpSkillConfirmationEventParams;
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
    ///     (BetaManagedAgentsUserMessageEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserInterruptEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolConfirmationEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserCustomToolResultEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserDefineOutcomeEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolResultEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsSystemMessageEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserMcpSkillConfirmationEventParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsUserMessageEventParams> userMessage,
        Action<BetaManagedAgentsUserInterruptEventParams> userInterrupt,
        Action<BetaManagedAgentsUserToolConfirmationEventParams> userToolConfirmation,
        Action<BetaManagedAgentsUserCustomToolResultEventParams> userCustomToolResult,
        Action<BetaManagedAgentsUserDefineOutcomeEventParams> userDefineOutcome,
        Action<BetaManagedAgentsUserToolResultEventParams> userToolResult,
        Action<BetaManagedAgentsSystemMessageEventParams> systemMessage,
        Action<BetaManagedAgentsUserMcpSkillConfirmationEventParams> userMcpSkillConfirmation
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsUserMessageEventParams value:
                userMessage(value);
                break;
            case BetaManagedAgentsUserInterruptEventParams value:
                userInterrupt(value);
                break;
            case BetaManagedAgentsUserToolConfirmationEventParams value:
                userToolConfirmation(value);
                break;
            case BetaManagedAgentsUserCustomToolResultEventParams value:
                userCustomToolResult(value);
                break;
            case BetaManagedAgentsUserDefineOutcomeEventParams value:
                userDefineOutcome(value);
                break;
            case BetaManagedAgentsUserToolResultEventParams value:
                userToolResult(value);
                break;
            case BetaManagedAgentsSystemMessageEventParams value:
                systemMessage(value);
                break;
            case BetaManagedAgentsUserMcpSkillConfirmationEventParams value:
                userMcpSkillConfirmation(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsEventParams"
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
    ///     (BetaManagedAgentsUserMessageEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserInterruptEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolConfirmationEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserCustomToolResultEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserDefineOutcomeEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolResultEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsSystemMessageEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserMcpSkillConfirmationEventParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsUserMessageEventParams, T> userMessage,
        Func<BetaManagedAgentsUserInterruptEventParams, T> userInterrupt,
        Func<BetaManagedAgentsUserToolConfirmationEventParams, T> userToolConfirmation,
        Func<BetaManagedAgentsUserCustomToolResultEventParams, T> userCustomToolResult,
        Func<BetaManagedAgentsUserDefineOutcomeEventParams, T> userDefineOutcome,
        Func<BetaManagedAgentsUserToolResultEventParams, T> userToolResult,
        Func<BetaManagedAgentsSystemMessageEventParams, T> systemMessage,
        Func<BetaManagedAgentsUserMcpSkillConfirmationEventParams, T> userMcpSkillConfirmation
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsUserMessageEventParams value => userMessage(value),
            BetaManagedAgentsUserInterruptEventParams value => userInterrupt(value),
            BetaManagedAgentsUserToolConfirmationEventParams value => userToolConfirmation(value),
            BetaManagedAgentsUserCustomToolResultEventParams value => userCustomToolResult(value),
            BetaManagedAgentsUserDefineOutcomeEventParams value => userDefineOutcome(value),
            BetaManagedAgentsUserToolResultEventParams value => userToolResult(value),
            BetaManagedAgentsSystemMessageEventParams value => systemMessage(value),
            BetaManagedAgentsUserMcpSkillConfirmationEventParams value => userMcpSkillConfirmation(
                value
            ),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsEventParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsEventParams(
        BetaManagedAgentsUserMessageEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsEventParams(
        BetaManagedAgentsUserInterruptEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsEventParams(
        BetaManagedAgentsUserToolConfirmationEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsEventParams(
        BetaManagedAgentsUserCustomToolResultEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsEventParams(
        BetaManagedAgentsUserDefineOutcomeEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsEventParams(
        BetaManagedAgentsUserToolResultEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsEventParams(
        BetaManagedAgentsSystemMessageEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsEventParams(
        BetaManagedAgentsUserMcpSkillConfirmationEventParams value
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
                "Data did not match any variant of BetaManagedAgentsEventParams"
            );
        }
        this.Switch(
            (userMessage) => userMessage.Validate(),
            (userInterrupt) => userInterrupt.Validate(),
            (userToolConfirmation) => userToolConfirmation.Validate(),
            (userCustomToolResult) => userCustomToolResult.Validate(),
            (userDefineOutcome) => userDefineOutcome.Validate(),
            (userToolResult) => userToolResult.Validate(),
            (systemMessage) => systemMessage.Validate(),
            (userMcpSkillConfirmation) => userMcpSkillConfirmation.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsEventParams? other) =>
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
            BetaManagedAgentsUserMessageEventParams _ => 0,
            BetaManagedAgentsUserInterruptEventParams _ => 1,
            BetaManagedAgentsUserToolConfirmationEventParams _ => 2,
            BetaManagedAgentsUserCustomToolResultEventParams _ => 3,
            BetaManagedAgentsUserDefineOutcomeEventParams _ => 4,
            BetaManagedAgentsUserToolResultEventParams _ => 5,
            BetaManagedAgentsSystemMessageEventParams _ => 6,
            BetaManagedAgentsUserMcpSkillConfirmationEventParams _ => 7,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsEventParamsConverter : JsonConverter<BetaManagedAgentsEventParams>
{
    public override BetaManagedAgentsEventParams? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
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
            case "user.message":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserMessageEventParams>(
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
            case "user.interrupt":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserInterruptEventParams>(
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
            case "user.tool_confirmation":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserToolConfirmationEventParams>(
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
            case "user.custom_tool_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserCustomToolResultEventParams>(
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
            case "user.define_outcome":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserDefineOutcomeEventParams>(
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
            case "user.tool_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserToolResultEventParams>(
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
            case "system.message":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSystemMessageEventParams>(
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
            case "user.mcp_skill_confirmation":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserMcpSkillConfirmationEventParams>(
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
                return new BetaManagedAgentsEventParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsEventParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsEventParamsTypeConverter))]
public enum BetaManagedAgentsEventParamsType
{
    UserMessage = 0,
    UserInterrupt = 1,
    UserToolConfirmation = 2,
    UserCustomToolResult = 3,
    UserDefineOutcome = 4,
    UserToolResult = 5,
    SystemMessage = 6,
    UserMcpSkillConfirmation = 1217274032,
}

sealed class BetaManagedAgentsEventParamsTypeConverter
    : JsonConverter<BetaManagedAgentsEventParamsType>
{
    public override BetaManagedAgentsEventParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user.message" => BetaManagedAgentsEventParamsType.UserMessage,
            "user.interrupt" => BetaManagedAgentsEventParamsType.UserInterrupt,
            "user.tool_confirmation" => BetaManagedAgentsEventParamsType.UserToolConfirmation,
            "user.custom_tool_result" => BetaManagedAgentsEventParamsType.UserCustomToolResult,
            "user.define_outcome" => BetaManagedAgentsEventParamsType.UserDefineOutcome,
            "user.tool_result" => BetaManagedAgentsEventParamsType.UserToolResult,
            "system.message" => BetaManagedAgentsEventParamsType.SystemMessage,
            "user.mcp_skill_confirmation" =>
                BetaManagedAgentsEventParamsType.UserMcpSkillConfirmation,
            _ => (BetaManagedAgentsEventParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsEventParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsEventParamsType.UserMessage => "user.message",
                BetaManagedAgentsEventParamsType.UserInterrupt => "user.interrupt",
                BetaManagedAgentsEventParamsType.UserToolConfirmation => "user.tool_confirmation",
                BetaManagedAgentsEventParamsType.UserCustomToolResult => "user.custom_tool_result",
                BetaManagedAgentsEventParamsType.UserDefineOutcome => "user.define_outcome",
                BetaManagedAgentsEventParamsType.UserToolResult => "user.tool_result",
                BetaManagedAgentsEventParamsType.SystemMessage => "system.message",
                BetaManagedAgentsEventParamsType.UserMcpSkillConfirmation =>
                    "user.mcp_skill_confirmation",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
