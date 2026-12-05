using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Union type for event parameters that can be sent to a session on Amazon Bedrock.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockEventParamsConverter))]
public record class BetaManagedAgentsBedrockEventParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockEventParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEventParams _ =>
                    BetaManagedAgentsBedrockEventParamsType.UserMessage,
                BetaManagedAgentsUserInterruptEventParams _ =>
                    BetaManagedAgentsBedrockEventParamsType.UserInterrupt,
                BetaManagedAgentsUserToolConfirmationEventParams _ =>
                    BetaManagedAgentsBedrockEventParamsType.UserToolConfirmation,
                BetaManagedAgentsUserCustomToolResultEventParams _ =>
                    BetaManagedAgentsBedrockEventParamsType.UserCustomToolResult,
                BetaManagedAgentsSystemMessageEventParams _ =>
                    BetaManagedAgentsBedrockEventParamsType.SystemMessage,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams _ =>
                    BetaManagedAgentsBedrockEventParamsType.UserMcpElicitationResponse,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockEventParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsBedrockUserMessageEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsUserInterruptEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsUserToolConfirmationEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsUserCustomToolResultEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsSystemMessageEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockEventParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserMessageEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserMessage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserMessageEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserMessage(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserMessageEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserMessageEventParams;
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
    /// type <see cref="BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserMcpElicitationResponse(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserMcpElicitationResponse(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams;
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
    ///     (BetaManagedAgentsBedrockUserMessageEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserInterruptEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolConfirmationEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserCustomToolResultEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsSystemMessageEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsBedrockUserMessageEventParams> userMessage,
        Action<BetaManagedAgentsUserInterruptEventParams> userInterrupt,
        Action<BetaManagedAgentsUserToolConfirmationEventParams> userToolConfirmation,
        Action<BetaManagedAgentsUserCustomToolResultEventParams> userCustomToolResult,
        Action<BetaManagedAgentsSystemMessageEventParams> systemMessage,
        Action<BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams> userMcpElicitationResponse
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBedrockUserMessageEventParams value:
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
            case BetaManagedAgentsSystemMessageEventParams value:
                systemMessage(value);
                break;
            case BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams value:
                userMcpElicitationResponse(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockEventParams"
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
    ///     (BetaManagedAgentsBedrockUserMessageEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserInterruptEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolConfirmationEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserCustomToolResultEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsSystemMessageEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsBedrockUserMessageEventParams, T> userMessage,
        Func<BetaManagedAgentsUserInterruptEventParams, T> userInterrupt,
        Func<BetaManagedAgentsUserToolConfirmationEventParams, T> userToolConfirmation,
        Func<BetaManagedAgentsUserCustomToolResultEventParams, T> userCustomToolResult,
        Func<BetaManagedAgentsSystemMessageEventParams, T> systemMessage,
        Func<
            BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams,
            T
        > userMcpElicitationResponse
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsBedrockUserMessageEventParams value => userMessage(value),
            BetaManagedAgentsUserInterruptEventParams value => userInterrupt(value),
            BetaManagedAgentsUserToolConfirmationEventParams value => userToolConfirmation(value),
            BetaManagedAgentsUserCustomToolResultEventParams value => userCustomToolResult(value),
            BetaManagedAgentsSystemMessageEventParams value => systemMessage(value),
            BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams value =>
                userMcpElicitationResponse(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockEventParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsBedrockUserMessageEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsUserInterruptEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsUserToolConfirmationEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsUserCustomToolResultEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsSystemMessageEventParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockEventParams(
        BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams value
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
                "Data did not match any variant of BetaManagedAgentsBedrockEventParams"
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

    public virtual bool Equals(BetaManagedAgentsBedrockEventParams? other) =>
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
            BetaManagedAgentsBedrockUserMessageEventParams _ => 0,
            BetaManagedAgentsUserInterruptEventParams _ => 1,
            BetaManagedAgentsUserToolConfirmationEventParams _ => 2,
            BetaManagedAgentsUserCustomToolResultEventParams _ => 3,
            BetaManagedAgentsSystemMessageEventParams _ => 4,
            BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams _ => 5,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockEventParamsConverter
    : JsonConverter<BetaManagedAgentsBedrockEventParams>
{
    public override BetaManagedAgentsBedrockEventParams? Read(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserMessageEventParams>(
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
            case "user.mcp_elicitation_response":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams>(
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
                return new BetaManagedAgentsBedrockEventParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockEventParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockEventParamsTypeConverter))]
public enum BetaManagedAgentsBedrockEventParamsType
{
    UserMessage = 1141805294,
    UserInterrupt = 1549801020,
    UserToolConfirmation = 1860202315,
    UserCustomToolResult = 649671870,
    SystemMessage = 668319283,
    UserMcpElicitationResponse = 1485303173,
}

sealed class BetaManagedAgentsBedrockEventParamsTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockEventParamsType>
{
    public override BetaManagedAgentsBedrockEventParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user.message" => BetaManagedAgentsBedrockEventParamsType.UserMessage,
            "user.interrupt" => BetaManagedAgentsBedrockEventParamsType.UserInterrupt,
            "user.tool_confirmation" =>
                BetaManagedAgentsBedrockEventParamsType.UserToolConfirmation,
            "user.custom_tool_result" =>
                BetaManagedAgentsBedrockEventParamsType.UserCustomToolResult,
            "system.message" => BetaManagedAgentsBedrockEventParamsType.SystemMessage,
            "user.mcp_elicitation_response" =>
                BetaManagedAgentsBedrockEventParamsType.UserMcpElicitationResponse,
            _ => (BetaManagedAgentsBedrockEventParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockEventParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockEventParamsType.UserMessage => "user.message",
                BetaManagedAgentsBedrockEventParamsType.UserInterrupt => "user.interrupt",
                BetaManagedAgentsBedrockEventParamsType.UserToolConfirmation =>
                    "user.tool_confirmation",
                BetaManagedAgentsBedrockEventParamsType.UserCustomToolResult =>
                    "user.custom_tool_result",
                BetaManagedAgentsBedrockEventParamsType.SystemMessage => "system.message",
                BetaManagedAgentsBedrockEventParamsType.UserMcpElicitationResponse =>
                    "user.mcp_elicitation_response",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
