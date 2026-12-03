using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// A resolved multiagent roster entry.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockMultiagentRosterEntryConverter))]
public record class BetaManagedAgentsBedrockMultiagentRosterEntry : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockMultiagentRosterEntryType> Type
    {
        get
        {
            return this.Value switch
            {
                Agents::BetaManagedAgentsAgentReference _ =>
                    BetaManagedAgentsBedrockMultiagentRosterEntryType.Agent,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockMultiagentRosterEntryType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockMultiagentRosterEntry(
        Agents::BetaManagedAgentsAgentReference value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockMultiagentRosterEntry(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsAgentReference"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentReference(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsAgentReference`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentReference(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsAgentReference? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsAgentReference;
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
    ///     (Agents::BetaManagedAgentsAgentReference value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<Agents::BetaManagedAgentsAgentReference> agentReference)
    {
        switch (this.Value)
        {
            case Agents::BetaManagedAgentsAgentReference value:
                agentReference(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockMultiagentRosterEntry"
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
    ///     (Agents::BetaManagedAgentsAgentReference value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<Agents::BetaManagedAgentsAgentReference, T> agentReference)
    {
        return this.Value switch
        {
            Agents::BetaManagedAgentsAgentReference value => agentReference(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockMultiagentRosterEntry"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockMultiagentRosterEntry(
        Agents::BetaManagedAgentsAgentReference value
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
                "Data did not match any variant of BetaManagedAgentsBedrockMultiagentRosterEntry"
            );
        }
        this.Switch((agentReference) => agentReference.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsBedrockMultiagentRosterEntry? other) =>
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
            Agents::BetaManagedAgentsAgentReference _ => 0,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockMultiagentRosterEntryConverter
    : JsonConverter<BetaManagedAgentsBedrockMultiagentRosterEntry>
{
    public override BetaManagedAgentsBedrockMultiagentRosterEntry? Read(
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
            case "agent":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsAgentReference>(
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
                return new BetaManagedAgentsBedrockMultiagentRosterEntry(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockMultiagentRosterEntry value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockMultiagentRosterEntryTypeConverter))]
public enum BetaManagedAgentsBedrockMultiagentRosterEntryType
{
    Agent = 992270882,
}

sealed class BetaManagedAgentsBedrockMultiagentRosterEntryTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockMultiagentRosterEntryType>
{
    public override BetaManagedAgentsBedrockMultiagentRosterEntryType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "agent" => BetaManagedAgentsBedrockMultiagentRosterEntryType.Agent,
            _ => (BetaManagedAgentsBedrockMultiagentRosterEntryType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockMultiagentRosterEntryType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockMultiagentRosterEntryType.Agent => "agent",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
