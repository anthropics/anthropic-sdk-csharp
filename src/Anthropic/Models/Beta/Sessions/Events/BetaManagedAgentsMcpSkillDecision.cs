using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// The client's decision to allow or deny the agent's request to read an MCP skill.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsMcpSkillDecisionConverter))]
public record class BetaManagedAgentsMcpSkillDecision : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsMcpSkillDecisionType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsMcpSkillDecisionAllow _ =>
                    BetaManagedAgentsMcpSkillDecisionType.Allow,
                BetaManagedAgentsMcpSkillDecisionDeny _ =>
                    BetaManagedAgentsMcpSkillDecisionType.Deny,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsMcpSkillDecisionType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsMcpSkillDecision(
        BetaManagedAgentsMcpSkillDecisionAllow value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMcpSkillDecision(
        BetaManagedAgentsMcpSkillDecisionDeny value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMcpSkillDecision(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMcpSkillDecisionAllow"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAllow(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMcpSkillDecisionAllow`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAllow([NotNullWhen(true)] out BetaManagedAgentsMcpSkillDecisionAllow? value)
    {
        value = this.Value as BetaManagedAgentsMcpSkillDecisionAllow;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMcpSkillDecisionDeny"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDeny(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMcpSkillDecisionDeny`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDeny([NotNullWhen(true)] out BetaManagedAgentsMcpSkillDecisionDeny? value)
    {
        value = this.Value as BetaManagedAgentsMcpSkillDecisionDeny;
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
    ///     (BetaManagedAgentsMcpSkillDecisionAllow value) =&gt; {...},
    ///     (BetaManagedAgentsMcpSkillDecisionDeny value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsMcpSkillDecisionAllow> allow,
        Action<BetaManagedAgentsMcpSkillDecisionDeny> deny
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsMcpSkillDecisionAllow value:
                allow(value);
                break;
            case BetaManagedAgentsMcpSkillDecisionDeny value:
                deny(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsMcpSkillDecision"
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
    ///     (BetaManagedAgentsMcpSkillDecisionAllow value) =&gt; {...},
    ///     (BetaManagedAgentsMcpSkillDecisionDeny value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsMcpSkillDecisionAllow, T> allow,
        Func<BetaManagedAgentsMcpSkillDecisionDeny, T> deny
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsMcpSkillDecisionAllow value => allow(value),
            BetaManagedAgentsMcpSkillDecisionDeny value => deny(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsMcpSkillDecision"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsMcpSkillDecision(
        BetaManagedAgentsMcpSkillDecisionAllow value
    ) => new(value);

    public static implicit operator BetaManagedAgentsMcpSkillDecision(
        BetaManagedAgentsMcpSkillDecisionDeny value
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
                "Data did not match any variant of BetaManagedAgentsMcpSkillDecision"
            );
        }
        this.Switch((allow) => allow.Validate(), (deny) => deny.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsMcpSkillDecision? other) =>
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
            BetaManagedAgentsMcpSkillDecisionAllow _ => 0,
            BetaManagedAgentsMcpSkillDecisionDeny _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsMcpSkillDecisionConverter
    : JsonConverter<BetaManagedAgentsMcpSkillDecision>
{
    public override BetaManagedAgentsMcpSkillDecision? Read(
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
            case "allow":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillDecisionAllow>(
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
            case "deny":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillDecisionDeny>(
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
                return new BetaManagedAgentsMcpSkillDecision(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMcpSkillDecision value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsMcpSkillDecisionTypeConverter))]
public enum BetaManagedAgentsMcpSkillDecisionType
{
    Allow = 745158065,
    Deny = 1766852004,
}

sealed class BetaManagedAgentsMcpSkillDecisionTypeConverter
    : JsonConverter<BetaManagedAgentsMcpSkillDecisionType>
{
    public override BetaManagedAgentsMcpSkillDecisionType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "allow" => BetaManagedAgentsMcpSkillDecisionType.Allow,
            "deny" => BetaManagedAgentsMcpSkillDecisionType.Deny,
            _ => (BetaManagedAgentsMcpSkillDecisionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMcpSkillDecisionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsMcpSkillDecisionType.Allow => "allow",
                BetaManagedAgentsMcpSkillDecisionType.Deny => "deny",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
