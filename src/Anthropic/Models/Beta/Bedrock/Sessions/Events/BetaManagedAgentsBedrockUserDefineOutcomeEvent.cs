using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Events = Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// A stored `user.define_outcome` event. It holds the server-generated `outcome_id`
/// that the `span.outcome_evaluation_*` events reference. Amazon Bedrock does not
/// support outcomes: a request that sends this event fails with a 400 error. When
/// the error has details, `error.details.error_code` is `feature_unsupported_on_platform`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockUserDefineOutcomeEvent,
        BetaManagedAgentsBedrockUserDefineOutcomeEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockUserDefineOutcomeEvent : JsonModel
{
    /// <summary>
    /// Unique identifier for this event.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// What the agent should produce. Copied from the input event.
    /// </summary>
    public required string Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// Evaluate-then-revise cycles before giving up. Null when the input event set none.
    /// </summary>
    public required int? MaxIterations
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("max_iterations");
        }
        init { this._rawData.Set("max_iterations", value); }
    }

    /// <summary>
    /// Server-generated `outc_` ID for this outcome. Referenced by `span.outcome_evaluation_*`
    /// events and the session's `outcome_evaluations` list.
    /// </summary>
    public required string OutcomeID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("outcome_id");
        }
        init { this._rawData.Set("outcome_id", value); }
    }

    /// <summary>
    /// The arrival time while the outcome waits, then the time the server processed
    /// the event.
    /// </summary>
    public required DateTimeOffset ProcessedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("processed_at");
        }
        init { this._rawData.Set("processed_at", value); }
    }

    /// <summary>
    /// How to grade the outcome.
    /// </summary>
    public required Rubric Rubric
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Rubric>("rubric");
        }
        init { this._rawData.Set("rubric", value); }
    }

    /// <summary>
    /// The caller that sent this event. Null when no sender was recorded.
    /// </summary>
    public required BetaManagedAgentsCallerIdentity? SentBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsCallerIdentity>("sent_by");
        }
        init { this._rawData.Set("sent_by", value); }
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
        _ = this.ID;
        _ = this.Description;
        _ = this.MaxIterations;
        _ = this.OutcomeID;
        _ = this.ProcessedAt;
        this.Rubric.Validate();
        this.SentBy?.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("user.define_outcome")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockUserDefineOutcomeEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("user.define_outcome");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockUserDefineOutcomeEvent(
        BetaManagedAgentsBedrockUserDefineOutcomeEvent betaManagedAgentsBedrockUserDefineOutcomeEvent
    )
        : base(betaManagedAgentsBedrockUserDefineOutcomeEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockUserDefineOutcomeEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user.define_outcome");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockUserDefineOutcomeEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockUserDefineOutcomeEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockUserDefineOutcomeEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockUserDefineOutcomeEventFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockUserDefineOutcomeEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockUserDefineOutcomeEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockUserDefineOutcomeEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// How to grade the outcome.
/// </summary>
[JsonConverter(typeof(RubricConverter))]
public record class Rubric : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, RubricType> Type
    {
        get
        {
            return this.Value switch
            {
                Events::BetaManagedAgentsFileRubric _ => RubricType.File,
                Events::BetaManagedAgentsTextRubric _ => RubricType.Text,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, RubricType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public Rubric(Events::BetaManagedAgentsFileRubric value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Rubric(Events::BetaManagedAgentsTextRubric value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Rubric(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Events::BetaManagedAgentsFileRubric"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsFile(out var value)) {
    ///     // `value` is of type `Events::BetaManagedAgentsFileRubric`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsFile(
        [NotNullWhen(true)] out Events::BetaManagedAgentsFileRubric? value
    )
    {
        value = this.Value as Events::BetaManagedAgentsFileRubric;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Events::BetaManagedAgentsTextRubric"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsText(out var value)) {
    ///     // `value` is of type `Events::BetaManagedAgentsTextRubric`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsText(
        [NotNullWhen(true)] out Events::BetaManagedAgentsTextRubric? value
    )
    {
        value = this.Value as Events::BetaManagedAgentsTextRubric;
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
    ///     (Events::BetaManagedAgentsFileRubric value) =&gt; {...},
    ///     (Events::BetaManagedAgentsTextRubric value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<Events::BetaManagedAgentsFileRubric> betaManagedAgentsFile,
        Action<Events::BetaManagedAgentsTextRubric> betaManagedAgentsText
    )
    {
        switch (this.Value)
        {
            case Events::BetaManagedAgentsFileRubric value:
                betaManagedAgentsFile(value);
                break;
            case Events::BetaManagedAgentsTextRubric value:
                betaManagedAgentsText(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Rubric");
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
    ///     (Events::BetaManagedAgentsFileRubric value) =&gt; {...},
    ///     (Events::BetaManagedAgentsTextRubric value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<Events::BetaManagedAgentsFileRubric, T> betaManagedAgentsFile,
        Func<Events::BetaManagedAgentsTextRubric, T> betaManagedAgentsText
    )
    {
        return this.Value switch
        {
            Events::BetaManagedAgentsFileRubric value => betaManagedAgentsFile(value),
            Events::BetaManagedAgentsTextRubric value => betaManagedAgentsText(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of Rubric"
            ),
        };
    }

    public static implicit operator Rubric(Events::BetaManagedAgentsFileRubric value) => new(value);

    public static implicit operator Rubric(Events::BetaManagedAgentsTextRubric value) => new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of Rubric");
        }
        this.Switch(
            (betaManagedAgentsFile) => betaManagedAgentsFile.Validate(),
            (betaManagedAgentsText) => betaManagedAgentsText.Validate()
        );
    }

    public virtual bool Equals(Rubric? other) =>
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
            Events::BetaManagedAgentsFileRubric _ => 0,
            Events::BetaManagedAgentsTextRubric _ => 1,
            _ => -1,
        };
    }
}

sealed class RubricConverter : JsonConverter<Rubric>
{
    public override Rubric? Read(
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
            case "file":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Events::BetaManagedAgentsFileRubric>(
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
            case "text":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Events::BetaManagedAgentsTextRubric>(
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
                return new Rubric(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Rubric value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(RubricTypeConverter))]
public enum RubricType
{
    File = 1609495418,
    Text = 252610450,
}

sealed class RubricTypeConverter : JsonConverter<RubricType>
{
    public override RubricType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "file" => RubricType.File,
            "text" => RubricType.Text,
            _ => (RubricType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        RubricType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                RubricType.File => "file",
                RubricType.Text => "text",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
