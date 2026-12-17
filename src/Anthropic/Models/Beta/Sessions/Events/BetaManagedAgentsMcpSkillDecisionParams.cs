using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// Allows or denies the agent's request to read an MCP skill when that request needs confirmation.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsMcpSkillDecisionParamsConverter))]
public record class BetaManagedAgentsMcpSkillDecisionParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsMcpSkillDecisionParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsMcpSkillDecisionAllowParams _ =>
                    BetaManagedAgentsMcpSkillDecisionParamsType.Allow,
                BetaManagedAgentsMcpSkillDecisionDenyParams _ =>
                    BetaManagedAgentsMcpSkillDecisionParamsType.Deny,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsMcpSkillDecisionParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsMcpSkillDecisionParams(
        BetaManagedAgentsMcpSkillDecisionAllowParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMcpSkillDecisionParams(
        BetaManagedAgentsMcpSkillDecisionDenyParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMcpSkillDecisionParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMcpSkillDecisionAllowParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAllow(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMcpSkillDecisionAllowParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAllow(
        [NotNullWhen(true)] out BetaManagedAgentsMcpSkillDecisionAllowParams? value
    )
    {
        value = this.Value as BetaManagedAgentsMcpSkillDecisionAllowParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMcpSkillDecisionDenyParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDeny(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMcpSkillDecisionDenyParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDeny(
        [NotNullWhen(true)] out BetaManagedAgentsMcpSkillDecisionDenyParams? value
    )
    {
        value = this.Value as BetaManagedAgentsMcpSkillDecisionDenyParams;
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
    ///     (BetaManagedAgentsMcpSkillDecisionAllowParams value) =&gt; {...},
    ///     (BetaManagedAgentsMcpSkillDecisionDenyParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsMcpSkillDecisionAllowParams> allow,
        Action<BetaManagedAgentsMcpSkillDecisionDenyParams> deny
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsMcpSkillDecisionAllowParams value:
                allow(value);
                break;
            case BetaManagedAgentsMcpSkillDecisionDenyParams value:
                deny(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsMcpSkillDecisionParams"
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
    ///     (BetaManagedAgentsMcpSkillDecisionAllowParams value) =&gt; {...},
    ///     (BetaManagedAgentsMcpSkillDecisionDenyParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsMcpSkillDecisionAllowParams, T> allow,
        Func<BetaManagedAgentsMcpSkillDecisionDenyParams, T> deny
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsMcpSkillDecisionAllowParams value => allow(value),
            BetaManagedAgentsMcpSkillDecisionDenyParams value => deny(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsMcpSkillDecisionParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsMcpSkillDecisionParams(
        BetaManagedAgentsMcpSkillDecisionAllowParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsMcpSkillDecisionParams(
        BetaManagedAgentsMcpSkillDecisionDenyParams value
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
                "Data did not match any variant of BetaManagedAgentsMcpSkillDecisionParams"
            );
        }
        this.Switch((allow) => allow.Validate(), (deny) => deny.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsMcpSkillDecisionParams? other) =>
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
            BetaManagedAgentsMcpSkillDecisionAllowParams _ => 0,
            BetaManagedAgentsMcpSkillDecisionDenyParams _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsMcpSkillDecisionParamsConverter
    : JsonConverter<BetaManagedAgentsMcpSkillDecisionParams>
{
    public override BetaManagedAgentsMcpSkillDecisionParams? Read(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillDecisionAllowParams>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillDecisionDenyParams>(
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
                return new BetaManagedAgentsMcpSkillDecisionParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMcpSkillDecisionParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsMcpSkillDecisionParamsTypeConverter))]
public enum BetaManagedAgentsMcpSkillDecisionParamsType
{
    Allow = 745158065,
    Deny = 1766852004,
}

sealed class BetaManagedAgentsMcpSkillDecisionParamsTypeConverter
    : JsonConverter<BetaManagedAgentsMcpSkillDecisionParamsType>
{
    public override BetaManagedAgentsMcpSkillDecisionParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "allow" => BetaManagedAgentsMcpSkillDecisionParamsType.Allow,
            "deny" => BetaManagedAgentsMcpSkillDecisionParamsType.Deny,
            _ => (BetaManagedAgentsMcpSkillDecisionParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMcpSkillDecisionParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsMcpSkillDecisionParamsType.Allow => "allow",
                BetaManagedAgentsMcpSkillDecisionParamsType.Deny => "deny",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
