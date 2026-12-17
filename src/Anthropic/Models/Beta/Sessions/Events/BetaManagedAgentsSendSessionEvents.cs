using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// Events that were successfully sent to the session.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsSendSessionEvents,
        BetaManagedAgentsSendSessionEventsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSendSessionEvents : JsonModel
{
    /// <summary>
    /// Sent events
    /// </summary>
    public IReadOnlyList<Data>? Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Data>>("data");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("data");
                return;
            }

            this._rawData.Set<ImmutableArray<Data>?>(
                "data",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Data ?? [])
        {
            item.Validate();
        }
    }

    public BetaManagedAgentsSendSessionEvents() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSendSessionEvents(
        BetaManagedAgentsSendSessionEvents betaManagedAgentsSendSessionEvents
    )
        : base(betaManagedAgentsSendSessionEvents) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSendSessionEvents(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSendSessionEvents(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSendSessionEventsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSendSessionEvents FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsSendSessionEventsFromRaw : IFromRawJson<BetaManagedAgentsSendSessionEvents>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSendSessionEvents FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSendSessionEvents.FromRawUnchecked(rawData);
}

/// <summary>
/// Union type for events that can be sent to a session.
/// </summary>
[JsonConverter(typeof(DataConverter))]
public record class Data : ModelBase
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
                BetaManagedAgentsUserMessageEvent x => x.ID,
                BetaManagedAgentsUserInterruptEvent x => x.ID,
                BetaManagedAgentsUserToolConfirmationEvent x => x.ID,
                BetaManagedAgentsUserCustomToolResultEvent x => x.ID,
                BetaManagedAgentsUserDefineOutcomeEvent x => x.ID,
                BetaManagedAgentsUserToolResultEvent x => x.ID,
                BetaManagedAgentsSystemMessageEvent x => x.ID,
                BetaManagedAgentsUserMcpSkillConfirmationEvent x => x.ID,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "id"),
            };
        }
    }

    public ApiEnum<string, DataType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEvent _ => DataType.UserMessage,
                BetaManagedAgentsUserInterruptEvent _ => DataType.UserInterrupt,
                BetaManagedAgentsUserToolConfirmationEvent _ => DataType.UserToolConfirmation,
                BetaManagedAgentsUserCustomToolResultEvent _ => DataType.UserCustomToolResult,
                BetaManagedAgentsUserDefineOutcomeEvent _ => DataType.UserDefineOutcome,
                BetaManagedAgentsUserToolResultEvent _ => DataType.UserToolResult,
                BetaManagedAgentsSystemMessageEvent _ => DataType.SystemMessage,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ =>
                    DataType.UserMcpSkillConfirmation,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, DataType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public DateTimeOffset? ProcessedAt
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEvent x => x.ProcessedAt,
                BetaManagedAgentsUserInterruptEvent x => x.ProcessedAt,
                BetaManagedAgentsUserToolConfirmationEvent x => x.ProcessedAt,
                BetaManagedAgentsUserCustomToolResultEvent x => x.ProcessedAt,
                BetaManagedAgentsUserDefineOutcomeEvent x => x.ProcessedAt,
                BetaManagedAgentsUserToolResultEvent x => x.ProcessedAt,
                BetaManagedAgentsSystemMessageEvent x => x.ProcessedAt,
                BetaManagedAgentsUserMcpSkillConfirmationEvent x => x.ProcessedAt,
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
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent x => x.SessionThreadID,
                BetaManagedAgentsUserToolConfirmationEvent x => x.SessionThreadID,
                BetaManagedAgentsUserCustomToolResultEvent x => x.SessionThreadID,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent x => x.SessionThreadID,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent x => x.SessionThreadID,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "session_thread_id"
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
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent x => x.ToolUseID,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent x => x.ToolUseID,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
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
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent x => x.IsError,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent x => x.IsError,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(this.Json, "is_error"),
            };
        }
    }

    public Data(BetaManagedAgentsUserMessageEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(BetaManagedAgentsUserInterruptEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(BetaManagedAgentsUserToolConfirmationEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(BetaManagedAgentsUserCustomToolResultEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(BetaManagedAgentsUserDefineOutcomeEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(BetaManagedAgentsUserToolResultEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(BetaManagedAgentsSystemMessageEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(BetaManagedAgentsUserMcpSkillConfirmationEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserMessageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsUserMessageEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsUserMessageEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserMessageEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserMessageEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserInterruptEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsUserInterruptEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserInterruptEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsUserInterruptEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserInterruptEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserInterruptEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserToolConfirmationEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsUserToolConfirmationEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserToolConfirmationEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsUserToolConfirmationEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserToolConfirmationEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserToolConfirmationEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserCustomToolResultEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsUserCustomToolResultEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserCustomToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsUserCustomToolResultEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserCustomToolResultEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserCustomToolResultEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserDefineOutcomeEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsUserDefineOutcomeEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserDefineOutcomeEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsUserDefineOutcomeEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserDefineOutcomeEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserDefineOutcomeEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserToolResultEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsUserToolResultEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsUserToolResultEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserToolResultEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserToolResultEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSystemMessageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsSystemMessageEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSystemMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsSystemMessageEvent(
        [NotNullWhen(true)] out BetaManagedAgentsSystemMessageEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSystemMessageEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserMcpSkillConfirmationEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsUserMcpSkillConfirmationEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserMcpSkillConfirmationEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsUserMcpSkillConfirmationEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserMcpSkillConfirmationEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserMcpSkillConfirmationEvent;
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
    ///     (BetaManagedAgentsUserMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserInterruptEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolConfirmationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserCustomToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserDefineOutcomeEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSystemMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserMcpSkillConfirmationEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsUserMessageEvent> betaManagedAgentsUserMessageEvent,
        Action<BetaManagedAgentsUserInterruptEvent> betaManagedAgentsUserInterruptEvent,
        Action<BetaManagedAgentsUserToolConfirmationEvent> betaManagedAgentsUserToolConfirmationEvent,
        Action<BetaManagedAgentsUserCustomToolResultEvent> betaManagedAgentsUserCustomToolResultEvent,
        Action<BetaManagedAgentsUserDefineOutcomeEvent> betaManagedAgentsUserDefineOutcomeEvent,
        Action<BetaManagedAgentsUserToolResultEvent> betaManagedAgentsUserToolResultEvent,
        Action<BetaManagedAgentsSystemMessageEvent> betaManagedAgentsSystemMessageEvent,
        Action<BetaManagedAgentsUserMcpSkillConfirmationEvent> betaManagedAgentsUserMcpSkillConfirmationEvent
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsUserMessageEvent value:
                betaManagedAgentsUserMessageEvent(value);
                break;
            case BetaManagedAgentsUserInterruptEvent value:
                betaManagedAgentsUserInterruptEvent(value);
                break;
            case BetaManagedAgentsUserToolConfirmationEvent value:
                betaManagedAgentsUserToolConfirmationEvent(value);
                break;
            case BetaManagedAgentsUserCustomToolResultEvent value:
                betaManagedAgentsUserCustomToolResultEvent(value);
                break;
            case BetaManagedAgentsUserDefineOutcomeEvent value:
                betaManagedAgentsUserDefineOutcomeEvent(value);
                break;
            case BetaManagedAgentsUserToolResultEvent value:
                betaManagedAgentsUserToolResultEvent(value);
                break;
            case BetaManagedAgentsSystemMessageEvent value:
                betaManagedAgentsSystemMessageEvent(value);
                break;
            case BetaManagedAgentsUserMcpSkillConfirmationEvent value:
                betaManagedAgentsUserMcpSkillConfirmationEvent(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Data");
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
    ///     (BetaManagedAgentsUserMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserInterruptEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolConfirmationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserCustomToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserDefineOutcomeEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSystemMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserMcpSkillConfirmationEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsUserMessageEvent, T> betaManagedAgentsUserMessageEvent,
        Func<BetaManagedAgentsUserInterruptEvent, T> betaManagedAgentsUserInterruptEvent,
        Func<
            BetaManagedAgentsUserToolConfirmationEvent,
            T
        > betaManagedAgentsUserToolConfirmationEvent,
        Func<
            BetaManagedAgentsUserCustomToolResultEvent,
            T
        > betaManagedAgentsUserCustomToolResultEvent,
        Func<BetaManagedAgentsUserDefineOutcomeEvent, T> betaManagedAgentsUserDefineOutcomeEvent,
        Func<BetaManagedAgentsUserToolResultEvent, T> betaManagedAgentsUserToolResultEvent,
        Func<BetaManagedAgentsSystemMessageEvent, T> betaManagedAgentsSystemMessageEvent,
        Func<
            BetaManagedAgentsUserMcpSkillConfirmationEvent,
            T
        > betaManagedAgentsUserMcpSkillConfirmationEvent
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsUserMessageEvent value => betaManagedAgentsUserMessageEvent(value),
            BetaManagedAgentsUserInterruptEvent value => betaManagedAgentsUserInterruptEvent(value),
            BetaManagedAgentsUserToolConfirmationEvent value =>
                betaManagedAgentsUserToolConfirmationEvent(value),
            BetaManagedAgentsUserCustomToolResultEvent value =>
                betaManagedAgentsUserCustomToolResultEvent(value),
            BetaManagedAgentsUserDefineOutcomeEvent value =>
                betaManagedAgentsUserDefineOutcomeEvent(value),
            BetaManagedAgentsUserToolResultEvent value => betaManagedAgentsUserToolResultEvent(
                value
            ),
            BetaManagedAgentsSystemMessageEvent value => betaManagedAgentsSystemMessageEvent(value),
            BetaManagedAgentsUserMcpSkillConfirmationEvent value =>
                betaManagedAgentsUserMcpSkillConfirmationEvent(value),
            _ => throw new AnthropicInvalidDataException("Data did not match any variant of Data"),
        };
    }

    public static implicit operator Data(BetaManagedAgentsUserMessageEvent value) => new(value);

    public static implicit operator Data(BetaManagedAgentsUserInterruptEvent value) => new(value);

    public static implicit operator Data(BetaManagedAgentsUserToolConfirmationEvent value) =>
        new(value);

    public static implicit operator Data(BetaManagedAgentsUserCustomToolResultEvent value) =>
        new(value);

    public static implicit operator Data(BetaManagedAgentsUserDefineOutcomeEvent value) =>
        new(value);

    public static implicit operator Data(BetaManagedAgentsUserToolResultEvent value) => new(value);

    public static implicit operator Data(BetaManagedAgentsSystemMessageEvent value) => new(value);

    public static implicit operator Data(BetaManagedAgentsUserMcpSkillConfirmationEvent value) =>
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
            throw new AnthropicInvalidDataException("Data did not match any variant of Data");
        }
        this.Switch(
            (betaManagedAgentsUserMessageEvent) => betaManagedAgentsUserMessageEvent.Validate(),
            (betaManagedAgentsUserInterruptEvent) => betaManagedAgentsUserInterruptEvent.Validate(),
            (betaManagedAgentsUserToolConfirmationEvent) =>
                betaManagedAgentsUserToolConfirmationEvent.Validate(),
            (betaManagedAgentsUserCustomToolResultEvent) =>
                betaManagedAgentsUserCustomToolResultEvent.Validate(),
            (betaManagedAgentsUserDefineOutcomeEvent) =>
                betaManagedAgentsUserDefineOutcomeEvent.Validate(),
            (betaManagedAgentsUserToolResultEvent) =>
                betaManagedAgentsUserToolResultEvent.Validate(),
            (betaManagedAgentsSystemMessageEvent) => betaManagedAgentsSystemMessageEvent.Validate(),
            (betaManagedAgentsUserMcpSkillConfirmationEvent) =>
                betaManagedAgentsUserMcpSkillConfirmationEvent.Validate()
        );
    }

    public virtual bool Equals(Data? other) =>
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
            BetaManagedAgentsUserMessageEvent _ => 0,
            BetaManagedAgentsUserInterruptEvent _ => 1,
            BetaManagedAgentsUserToolConfirmationEvent _ => 2,
            BetaManagedAgentsUserCustomToolResultEvent _ => 3,
            BetaManagedAgentsUserDefineOutcomeEvent _ => 4,
            BetaManagedAgentsUserToolResultEvent _ => 5,
            BetaManagedAgentsSystemMessageEvent _ => 6,
            BetaManagedAgentsUserMcpSkillConfirmationEvent _ => 7,
            _ => -1,
        };
    }
}

sealed class DataConverter : JsonConverter<Data>
{
    public override Data? Read(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsUserMessageEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsUserInterruptEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsUserToolConfirmationEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsUserCustomToolResultEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsUserDefineOutcomeEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsUserToolResultEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsSystemMessageEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsUserMcpSkillConfirmationEvent>(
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
                return new Data(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Data value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(DataTypeConverter))]
public enum DataType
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

sealed class DataTypeConverter : JsonConverter<DataType>
{
    public override DataType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user.message" => DataType.UserMessage,
            "user.interrupt" => DataType.UserInterrupt,
            "user.tool_confirmation" => DataType.UserToolConfirmation,
            "user.custom_tool_result" => DataType.UserCustomToolResult,
            "user.define_outcome" => DataType.UserDefineOutcome,
            "user.tool_result" => DataType.UserToolResult,
            "system.message" => DataType.SystemMessage,
            "user.mcp_skill_confirmation" => DataType.UserMcpSkillConfirmation,
            _ => (DataType)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, DataType value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                DataType.UserMessage => "user.message",
                DataType.UserInterrupt => "user.interrupt",
                DataType.UserToolConfirmation => "user.tool_confirmation",
                DataType.UserCustomToolResult => "user.custom_tool_result",
                DataType.UserDefineOutcome => "user.define_outcome",
                DataType.UserToolResult => "user.tool_result",
                DataType.SystemMessage => "system.message",
                DataType.UserMcpSkillConfirmation => "user.mcp_skill_confirmation",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
