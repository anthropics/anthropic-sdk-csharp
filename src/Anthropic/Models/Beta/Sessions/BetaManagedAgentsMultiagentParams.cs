using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Sessions;

/// <summary>
/// Multiagent orchestration configuration.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsMultiagentParamsConverter))]
public record class BetaManagedAgentsMultiagentParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsMultiagentParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                Agents::BetaManagedAgentsMultiagentCoordinatorParams _ =>
                    BetaManagedAgentsMultiagentParamsType.Coordinator,
                Agents::BetaManagedAgentsMultiagent20261001Params _ =>
                    BetaManagedAgentsMultiagentParamsType.Multiagent20261001,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsMultiagentParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsMultiagentParams(
        Agents::BetaManagedAgentsMultiagentCoordinatorParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMultiagentParams(
        Agents::BetaManagedAgentsMultiagent20261001Params value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMultiagentParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsMultiagentCoordinatorParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCoordinator(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsMultiagentCoordinatorParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCoordinator(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsMultiagentCoordinatorParams? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsMultiagentCoordinatorParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsMultiagent20261001Params"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMultiagent20261001(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsMultiagent20261001Params`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMultiagent20261001(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsMultiagent20261001Params? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsMultiagent20261001Params;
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
    ///     (Agents::BetaManagedAgentsMultiagentCoordinatorParams value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsMultiagent20261001Params value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<Agents::BetaManagedAgentsMultiagentCoordinatorParams> coordinator,
        Action<Agents::BetaManagedAgentsMultiagent20261001Params> multiagent20261001
    )
    {
        switch (this.Value)
        {
            case Agents::BetaManagedAgentsMultiagentCoordinatorParams value:
                coordinator(value);
                break;
            case Agents::BetaManagedAgentsMultiagent20261001Params value:
                multiagent20261001(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsMultiagentParams"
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
    ///     (Agents::BetaManagedAgentsMultiagentCoordinatorParams value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsMultiagent20261001Params value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<Agents::BetaManagedAgentsMultiagentCoordinatorParams, T> coordinator,
        Func<Agents::BetaManagedAgentsMultiagent20261001Params, T> multiagent20261001
    )
    {
        return this.Value switch
        {
            Agents::BetaManagedAgentsMultiagentCoordinatorParams value => coordinator(value),
            Agents::BetaManagedAgentsMultiagent20261001Params value => multiagent20261001(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsMultiagentParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsMultiagentParams(
        Agents::BetaManagedAgentsMultiagentCoordinatorParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsMultiagentParams(
        Agents::BetaManagedAgentsMultiagent20261001Params value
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
                "Data did not match any variant of BetaManagedAgentsMultiagentParams"
            );
        }
        this.Switch(
            (coordinator) => coordinator.Validate(),
            (multiagent20261001) => multiagent20261001.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsMultiagentParams? other) =>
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
            Agents::BetaManagedAgentsMultiagentCoordinatorParams _ => 0,
            Agents::BetaManagedAgentsMultiagent20261001Params _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsMultiagentParamsConverter
    : JsonConverter<BetaManagedAgentsMultiagentParams>
{
    public override BetaManagedAgentsMultiagentParams? Read(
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
            case "coordinator":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsMultiagentCoordinatorParams>(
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
            case "multiagent_20261001":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsMultiagent20261001Params>(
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
                return new BetaManagedAgentsMultiagentParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMultiagentParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsMultiagentParamsTypeConverter))]
public enum BetaManagedAgentsMultiagentParamsType
{
    Coordinator = 0,
    Multiagent20261001 = 1,
}

sealed class BetaManagedAgentsMultiagentParamsTypeConverter
    : JsonConverter<BetaManagedAgentsMultiagentParamsType>
{
    public override BetaManagedAgentsMultiagentParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "coordinator" => BetaManagedAgentsMultiagentParamsType.Coordinator,
            "multiagent_20261001" => BetaManagedAgentsMultiagentParamsType.Multiagent20261001,
            _ => (BetaManagedAgentsMultiagentParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMultiagentParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsMultiagentParamsType.Coordinator => "coordinator",
                BetaManagedAgentsMultiagentParamsType.Multiagent20261001 => "multiagent_20261001",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
