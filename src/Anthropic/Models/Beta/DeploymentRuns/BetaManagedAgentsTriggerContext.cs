using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.DeploymentRuns;

/// <summary>
/// Describes what triggered a deployment run, with trigger-specific metadata.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsTriggerContextConverter))]
public record class BetaManagedAgentsTriggerContext : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsTriggerContextType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsScheduleTriggerContext _ =>
                    BetaManagedAgentsTriggerContextType.Schedule,
                BetaManagedAgentsManualTriggerContext _ =>
                    BetaManagedAgentsTriggerContextType.Manual,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsTriggerContextType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsTriggerContext(
        BetaManagedAgentsScheduleTriggerContext value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsTriggerContext(
        BetaManagedAgentsManualTriggerContext value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsTriggerContext(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsScheduleTriggerContext"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSchedule(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsScheduleTriggerContext`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSchedule(
        [NotNullWhen(true)] out BetaManagedAgentsScheduleTriggerContext? value
    )
    {
        value = this.Value as BetaManagedAgentsScheduleTriggerContext;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsManualTriggerContext"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickManual(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsManualTriggerContext`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickManual([NotNullWhen(true)] out BetaManagedAgentsManualTriggerContext? value)
    {
        value = this.Value as BetaManagedAgentsManualTriggerContext;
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
    ///     (BetaManagedAgentsScheduleTriggerContext value) =&gt; {...},
    ///     (BetaManagedAgentsManualTriggerContext value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsScheduleTriggerContext> schedule,
        Action<BetaManagedAgentsManualTriggerContext> manual
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsScheduleTriggerContext value:
                schedule(value);
                break;
            case BetaManagedAgentsManualTriggerContext value:
                manual(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsTriggerContext"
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
    ///     (BetaManagedAgentsScheduleTriggerContext value) =&gt; {...},
    ///     (BetaManagedAgentsManualTriggerContext value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsScheduleTriggerContext, T> schedule,
        Func<BetaManagedAgentsManualTriggerContext, T> manual
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsScheduleTriggerContext value => schedule(value),
            BetaManagedAgentsManualTriggerContext value => manual(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsTriggerContext"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsTriggerContext(
        BetaManagedAgentsScheduleTriggerContext value
    ) => new(value);

    public static implicit operator BetaManagedAgentsTriggerContext(
        BetaManagedAgentsManualTriggerContext value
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
                "Data did not match any variant of BetaManagedAgentsTriggerContext"
            );
        }
        this.Switch((schedule) => schedule.Validate(), (manual) => manual.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsTriggerContext? other) =>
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
            BetaManagedAgentsScheduleTriggerContext _ => 0,
            BetaManagedAgentsManualTriggerContext _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsTriggerContextConverter
    : JsonConverter<BetaManagedAgentsTriggerContext>
{
    public override BetaManagedAgentsTriggerContext? Read(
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
            case "schedule":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsScheduleTriggerContext>(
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
            case "manual":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsManualTriggerContext>(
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
                return new BetaManagedAgentsTriggerContext(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsTriggerContext value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsTriggerContextTypeConverter))]
public enum BetaManagedAgentsTriggerContextType
{
    Schedule = 0,
    Manual = 1,
}

sealed class BetaManagedAgentsTriggerContextTypeConverter
    : JsonConverter<BetaManagedAgentsTriggerContextType>
{
    public override BetaManagedAgentsTriggerContextType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "schedule" => BetaManagedAgentsTriggerContextType.Schedule,
            "manual" => BetaManagedAgentsTriggerContextType.Manual,
            _ => (BetaManagedAgentsTriggerContextType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsTriggerContextType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsTriggerContextType.Schedule => "schedule",
                BetaManagedAgentsTriggerContextType.Manual => "manual",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
