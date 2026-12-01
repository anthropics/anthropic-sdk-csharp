using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Union type for events that can be sent to a session on Amazon Bedrock, as the
/// server returns them.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockInputEventConverter))]
public record class BetaManagedAgentsBedrockInputEvent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string ID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent x => x.ID,
                BetaManagedAgentsBedrockUserInterruptEvent x => x.ID,
                BetaManagedAgentsBedrockUserToolConfirmationEvent x => x.ID,
                BetaManagedAgentsBedrockUserCustomToolResultEvent x => x.ID,
                BetaManagedAgentsBedrockSystemMessageEvent x => x.ID,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent x => x.ID,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "id"),
            };
        }
    }

    public BetaManagedAgentsCallerIdentity? SentBy
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent x => x.SentBy,
                BetaManagedAgentsBedrockUserInterruptEvent x => x.SentBy,
                BetaManagedAgentsBedrockUserToolConfirmationEvent x => x.SentBy,
                BetaManagedAgentsBedrockUserCustomToolResultEvent x => x.SentBy,
                BetaManagedAgentsBedrockSystemMessageEvent x => x.SentBy,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent x => x.SentBy,
                _ =>
                    WrappedJsonSerializer.GetNullableClassProperty<BetaManagedAgentsCallerIdentity>(
                        this.Json,
                        "sent_by"
                    ),
            };
        }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockInputEventType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ =>
                    BetaManagedAgentsBedrockInputEventType.UserMessage,
                BetaManagedAgentsBedrockUserInterruptEvent _ =>
                    BetaManagedAgentsBedrockInputEventType.UserInterrupt,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ =>
                    BetaManagedAgentsBedrockInputEventType.UserToolConfirmation,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ =>
                    BetaManagedAgentsBedrockInputEventType.UserCustomToolResult,
                BetaManagedAgentsBedrockSystemMessageEvent _ =>
                    BetaManagedAgentsBedrockInputEventType.SystemMessage,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ =>
                    BetaManagedAgentsBedrockInputEventType.UserMcpElicitationResponse,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockInputEventType>
                >(this.Json, "type"),
            };
        }
    }

    public DateTimeOffset? ProcessedAt
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockUserInterruptEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockUserToolConfirmationEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockUserCustomToolResultEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockSystemMessageEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent x => x.ProcessedAt,
                _ => WrappedJsonSerializer.GetNullableStructProperty<DateTimeOffset>(
                    this.Json,
                    "processed_at"
                ),
            };
        }
    }

    public string? SessionThreadID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent x => x.SessionThreadID,
                BetaManagedAgentsBedrockUserToolConfirmationEvent x => x.SessionThreadID,
                BetaManagedAgentsBedrockUserCustomToolResultEvent x => x.SessionThreadID,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent x => x.SessionThreadID,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "session_thread_id"
                ),
            };
        }
    }

    public BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockUserMessageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockUserInterruptEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockUserToolConfirmationEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockUserCustomToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockSystemMessageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockInputEvent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserMessageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserMessage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserMessage(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserMessageEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserMessageEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserInterruptEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserInterrupt(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserInterruptEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserInterrupt(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserInterruptEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserInterruptEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserToolConfirmationEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserToolConfirmation(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserToolConfirmationEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserToolConfirmation(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserToolConfirmationEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserToolConfirmationEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserCustomToolResultEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserCustomToolResult(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserCustomToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserCustomToolResult(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserCustomToolResultEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserCustomToolResultEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockSystemMessageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSystemMessage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockSystemMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSystemMessage(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockSystemMessageEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockSystemMessageEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserMcpElicitationResponseEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserMcpElicitationResponse(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserMcpElicitationResponseEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserMcpElicitationResponse(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserMcpElicitationResponseEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserMcpElicitationResponseEvent;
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
    ///     (BetaManagedAgentsBedrockUserMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserInterruptEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserToolConfirmationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserCustomToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockSystemMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsBedrockUserMessageEvent> userMessage,
        Action<BetaManagedAgentsBedrockUserInterruptEvent> userInterrupt,
        Action<BetaManagedAgentsBedrockUserToolConfirmationEvent> userToolConfirmation,
        Action<BetaManagedAgentsBedrockUserCustomToolResultEvent> userCustomToolResult,
        Action<BetaManagedAgentsBedrockSystemMessageEvent> systemMessage,
        Action<BetaManagedAgentsBedrockUserMcpElicitationResponseEvent> userMcpElicitationResponse
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBedrockUserMessageEvent value:
                userMessage(value);
                break;
            case BetaManagedAgentsBedrockUserInterruptEvent value:
                userInterrupt(value);
                break;
            case BetaManagedAgentsBedrockUserToolConfirmationEvent value:
                userToolConfirmation(value);
                break;
            case BetaManagedAgentsBedrockUserCustomToolResultEvent value:
                userCustomToolResult(value);
                break;
            case BetaManagedAgentsBedrockSystemMessageEvent value:
                systemMessage(value);
                break;
            case BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value:
                userMcpElicitationResponse(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockInputEvent"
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
    ///     (BetaManagedAgentsBedrockUserMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserInterruptEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserToolConfirmationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserCustomToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockSystemMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsBedrockUserMessageEvent, T> userMessage,
        Func<BetaManagedAgentsBedrockUserInterruptEvent, T> userInterrupt,
        Func<BetaManagedAgentsBedrockUserToolConfirmationEvent, T> userToolConfirmation,
        Func<BetaManagedAgentsBedrockUserCustomToolResultEvent, T> userCustomToolResult,
        Func<BetaManagedAgentsBedrockSystemMessageEvent, T> systemMessage,
        Func<BetaManagedAgentsBedrockUserMcpElicitationResponseEvent, T> userMcpElicitationResponse
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsBedrockUserMessageEvent value => userMessage(value),
            BetaManagedAgentsBedrockUserInterruptEvent value => userInterrupt(value),
            BetaManagedAgentsBedrockUserToolConfirmationEvent value => userToolConfirmation(value),
            BetaManagedAgentsBedrockUserCustomToolResultEvent value => userCustomToolResult(value),
            BetaManagedAgentsBedrockSystemMessageEvent value => systemMessage(value),
            BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value =>
                userMcpElicitationResponse(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockInputEvent"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockUserMessageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockUserInterruptEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockUserToolConfirmationEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockUserCustomToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockSystemMessageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockInputEvent(
        BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value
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
                "Data did not match any variant of BetaManagedAgentsBedrockInputEvent"
            );
        }
        this.Switch(
            (userMessage) => userMessage.Validate(),
            (userInterrupt) => userInterrupt.Validate(),
            (userToolConfirmation) => userToolConfirmation.Validate(),
            (userCustomToolResult) => userCustomToolResult.Validate(),
            (systemMessage) => systemMessage.Validate(),
            (userMcpElicitationResponse) => userMcpElicitationResponse.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsBedrockInputEvent? other) =>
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
            BetaManagedAgentsBedrockUserMessageEvent _ => 0,
            BetaManagedAgentsBedrockUserInterruptEvent _ => 1,
            BetaManagedAgentsBedrockUserToolConfirmationEvent _ => 2,
            BetaManagedAgentsBedrockUserCustomToolResultEvent _ => 3,
            BetaManagedAgentsBedrockSystemMessageEvent _ => 4,
            BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => 5,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockInputEventConverter
    : JsonConverter<BetaManagedAgentsBedrockInputEvent>
{
    public override BetaManagedAgentsBedrockInputEvent? Read(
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
            case "user.message":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserMessageEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserInterruptEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserToolConfirmationEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserCustomToolResultEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockSystemMessageEvent>(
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
            case "user.mcp_elicitation_response":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserMcpElicitationResponseEvent>(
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
                return new BetaManagedAgentsBedrockInputEvent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockInputEvent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockInputEventTypeConverter))]
public enum BetaManagedAgentsBedrockInputEventType
{
    UserMessage = 1141805294,
    UserInterrupt = 1549801020,
    UserToolConfirmation = 1860202315,
    UserCustomToolResult = 649671870,
    SystemMessage = 668319283,
    UserMcpElicitationResponse = 1485303173,
}

sealed class BetaManagedAgentsBedrockInputEventTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockInputEventType>
{
    public override BetaManagedAgentsBedrockInputEventType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user.message" => BetaManagedAgentsBedrockInputEventType.UserMessage,
            "user.interrupt" => BetaManagedAgentsBedrockInputEventType.UserInterrupt,
            "user.tool_confirmation" => BetaManagedAgentsBedrockInputEventType.UserToolConfirmation,
            "user.custom_tool_result" =>
                BetaManagedAgentsBedrockInputEventType.UserCustomToolResult,
            "system.message" => BetaManagedAgentsBedrockInputEventType.SystemMessage,
            "user.mcp_elicitation_response" =>
                BetaManagedAgentsBedrockInputEventType.UserMcpElicitationResponse,
            _ => (BetaManagedAgentsBedrockInputEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockInputEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockInputEventType.UserMessage => "user.message",
                BetaManagedAgentsBedrockInputEventType.UserInterrupt => "user.interrupt",
                BetaManagedAgentsBedrockInputEventType.UserToolConfirmation =>
                    "user.tool_confirmation",
                BetaManagedAgentsBedrockInputEventType.UserCustomToolResult =>
                    "user.custom_tool_result",
                BetaManagedAgentsBedrockInputEventType.SystemMessage => "system.message",
                BetaManagedAgentsBedrockInputEventType.UserMcpElicitationResponse =>
                    "user.mcp_elicitation_response",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
