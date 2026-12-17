using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Agents;

/// <summary>
/// Whether the agent can read an MCP server's skills.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsMcpSkillsParamsConverter))]
public record class BetaManagedAgentsMcpSkillsParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsMcpSkillsParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsMcpSkillsEnabledParams _ =>
                    BetaManagedAgentsMcpSkillsParamsType.Enabled,
                BetaManagedAgentsMcpSkillsDisabledParams _ =>
                    BetaManagedAgentsMcpSkillsParamsType.Disabled,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsMcpSkillsParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsMcpSkillsParams(
        BetaManagedAgentsMcpSkillsEnabledParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMcpSkillsParams(
        BetaManagedAgentsMcpSkillsDisabledParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMcpSkillsParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMcpSkillsEnabledParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnabled(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMcpSkillsEnabledParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnabled(
        [NotNullWhen(true)] out BetaManagedAgentsMcpSkillsEnabledParams? value
    )
    {
        value = this.Value as BetaManagedAgentsMcpSkillsEnabledParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMcpSkillsDisabledParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisabled(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMcpSkillsDisabledParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisabled(
        [NotNullWhen(true)] out BetaManagedAgentsMcpSkillsDisabledParams? value
    )
    {
        value = this.Value as BetaManagedAgentsMcpSkillsDisabledParams;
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
    ///     (BetaManagedAgentsMcpSkillsEnabledParams value) =&gt; {...},
    ///     (BetaManagedAgentsMcpSkillsDisabledParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaManagedAgentsMcpSkillsEnabledParams> enabled,
        System::Action<BetaManagedAgentsMcpSkillsDisabledParams> disabled
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsMcpSkillsEnabledParams value:
                enabled(value);
                break;
            case BetaManagedAgentsMcpSkillsDisabledParams value:
                disabled(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsMcpSkillsParams"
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
    ///     (BetaManagedAgentsMcpSkillsEnabledParams value) =&gt; {...},
    ///     (BetaManagedAgentsMcpSkillsDisabledParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaManagedAgentsMcpSkillsEnabledParams, T> enabled,
        System::Func<BetaManagedAgentsMcpSkillsDisabledParams, T> disabled
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsMcpSkillsEnabledParams value => enabled(value),
            BetaManagedAgentsMcpSkillsDisabledParams value => disabled(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsMcpSkillsParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsMcpSkillsParams(
        BetaManagedAgentsMcpSkillsEnabledParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsMcpSkillsParams(
        BetaManagedAgentsMcpSkillsDisabledParams value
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
                "Data did not match any variant of BetaManagedAgentsMcpSkillsParams"
            );
        }
        this.Switch((enabled) => enabled.Validate(), (disabled) => disabled.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsMcpSkillsParams? other) =>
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
            BetaManagedAgentsMcpSkillsEnabledParams _ => 0,
            BetaManagedAgentsMcpSkillsDisabledParams _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsMcpSkillsParamsConverter
    : JsonConverter<BetaManagedAgentsMcpSkillsParams>
{
    public override BetaManagedAgentsMcpSkillsParams? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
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
            case "enabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillsEnabledParams>(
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
            case "disabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillsDisabledParams>(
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
                return new BetaManagedAgentsMcpSkillsParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMcpSkillsParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsMcpSkillsParamsTypeConverter))]
public enum BetaManagedAgentsMcpSkillsParamsType
{
    Enabled = 924343854,
    Disabled = 2068438255,
}

sealed class BetaManagedAgentsMcpSkillsParamsTypeConverter
    : JsonConverter<BetaManagedAgentsMcpSkillsParamsType>
{
    public override BetaManagedAgentsMcpSkillsParamsType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enabled" => BetaManagedAgentsMcpSkillsParamsType.Enabled,
            "disabled" => BetaManagedAgentsMcpSkillsParamsType.Disabled,
            _ => (BetaManagedAgentsMcpSkillsParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMcpSkillsParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsMcpSkillsParamsType.Enabled => "enabled",
                BetaManagedAgentsMcpSkillsParamsType.Disabled => "disabled",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
