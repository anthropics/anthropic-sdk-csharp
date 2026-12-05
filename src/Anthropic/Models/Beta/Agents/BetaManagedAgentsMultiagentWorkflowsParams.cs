using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Agents;

/// <summary>
/// Whether the agent can start workflow runs.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsMultiagentWorkflowsParamsConverter))]
public record class BetaManagedAgentsMultiagentWorkflowsParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsMultiagentWorkflowsParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsMultiagentWorkflowsEnabledParams _ =>
                    BetaManagedAgentsMultiagentWorkflowsParamsType.Enabled,
                BetaManagedAgentsMultiagentWorkflowsDisabledParams _ =>
                    BetaManagedAgentsMultiagentWorkflowsParamsType.Disabled,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsMultiagentWorkflowsParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsMultiagentWorkflowsParams(
        BetaManagedAgentsMultiagentWorkflowsEnabledParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMultiagentWorkflowsParams(
        BetaManagedAgentsMultiagentWorkflowsDisabledParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMultiagentWorkflowsParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMultiagentWorkflowsEnabledParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnabled(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMultiagentWorkflowsEnabledParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnabled(
        [NotNullWhen(true)] out BetaManagedAgentsMultiagentWorkflowsEnabledParams? value
    )
    {
        value = this.Value as BetaManagedAgentsMultiagentWorkflowsEnabledParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMultiagentWorkflowsDisabledParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisabled(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMultiagentWorkflowsDisabledParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisabled(
        [NotNullWhen(true)] out BetaManagedAgentsMultiagentWorkflowsDisabledParams? value
    )
    {
        value = this.Value as BetaManagedAgentsMultiagentWorkflowsDisabledParams;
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
    ///     (BetaManagedAgentsMultiagentWorkflowsEnabledParams value) =&gt; {...},
    ///     (BetaManagedAgentsMultiagentWorkflowsDisabledParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaManagedAgentsMultiagentWorkflowsEnabledParams> enabled,
        System::Action<BetaManagedAgentsMultiagentWorkflowsDisabledParams> disabled
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsMultiagentWorkflowsEnabledParams value:
                enabled(value);
                break;
            case BetaManagedAgentsMultiagentWorkflowsDisabledParams value:
                disabled(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsMultiagentWorkflowsParams"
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
    ///     (BetaManagedAgentsMultiagentWorkflowsEnabledParams value) =&gt; {...},
    ///     (BetaManagedAgentsMultiagentWorkflowsDisabledParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaManagedAgentsMultiagentWorkflowsEnabledParams, T> enabled,
        System::Func<BetaManagedAgentsMultiagentWorkflowsDisabledParams, T> disabled
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsMultiagentWorkflowsEnabledParams value => enabled(value),
            BetaManagedAgentsMultiagentWorkflowsDisabledParams value => disabled(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsMultiagentWorkflowsParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsMultiagentWorkflowsParams(
        BetaManagedAgentsMultiagentWorkflowsEnabledParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsMultiagentWorkflowsParams(
        BetaManagedAgentsMultiagentWorkflowsDisabledParams value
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
                "Data did not match any variant of BetaManagedAgentsMultiagentWorkflowsParams"
            );
        }
        this.Switch((enabled) => enabled.Validate(), (disabled) => disabled.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsMultiagentWorkflowsParams? other) =>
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
            BetaManagedAgentsMultiagentWorkflowsEnabledParams _ => 0,
            BetaManagedAgentsMultiagentWorkflowsDisabledParams _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsMultiagentWorkflowsParamsConverter
    : JsonConverter<BetaManagedAgentsMultiagentWorkflowsParams>
{
    public override BetaManagedAgentsMultiagentWorkflowsParams? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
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
            case "enabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMultiagentWorkflowsEnabledParams>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsMultiagentWorkflowsDisabledParams>(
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
                return new BetaManagedAgentsMultiagentWorkflowsParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMultiagentWorkflowsParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsMultiagentWorkflowsParamsTypeConverter))]
public enum BetaManagedAgentsMultiagentWorkflowsParamsType
{
    Enabled = 0,
    Disabled = 1,
}

sealed class BetaManagedAgentsMultiagentWorkflowsParamsTypeConverter
    : JsonConverter<BetaManagedAgentsMultiagentWorkflowsParamsType>
{
    public override BetaManagedAgentsMultiagentWorkflowsParamsType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enabled" => BetaManagedAgentsMultiagentWorkflowsParamsType.Enabled,
            "disabled" => BetaManagedAgentsMultiagentWorkflowsParamsType.Disabled,
            _ => (BetaManagedAgentsMultiagentWorkflowsParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMultiagentWorkflowsParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsMultiagentWorkflowsParamsType.Enabled => "enabled",
                BetaManagedAgentsMultiagentWorkflowsParamsType.Disabled => "disabled",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
