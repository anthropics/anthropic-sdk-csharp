using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions;

/// <summary>
/// Whether the agent can keep working and respond to messages while its tool calls run.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsSessionAsyncToolsParamsConverter))]
public record class BetaManagedAgentsSessionAsyncToolsParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsSessionAsyncToolsParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsSessionAsyncToolsEnabledParams _ =>
                    BetaManagedAgentsSessionAsyncToolsParamsType.Enabled,
                BetaManagedAgentsSessionAsyncToolsDisabledParams _ =>
                    BetaManagedAgentsSessionAsyncToolsParamsType.Disabled,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsSessionAsyncToolsParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsSessionAsyncToolsParams(
        BetaManagedAgentsSessionAsyncToolsEnabledParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSessionAsyncToolsParams(
        BetaManagedAgentsSessionAsyncToolsDisabledParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSessionAsyncToolsParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionAsyncToolsEnabledParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnabled(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionAsyncToolsEnabledParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnabled(
        [NotNullWhen(true)] out BetaManagedAgentsSessionAsyncToolsEnabledParams? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionAsyncToolsEnabledParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionAsyncToolsDisabledParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisabled(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionAsyncToolsDisabledParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisabled(
        [NotNullWhen(true)] out BetaManagedAgentsSessionAsyncToolsDisabledParams? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionAsyncToolsDisabledParams;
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
    ///     (BetaManagedAgentsSessionAsyncToolsEnabledParams value) =&gt; {...},
    ///     (BetaManagedAgentsSessionAsyncToolsDisabledParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsSessionAsyncToolsEnabledParams> enabled,
        Action<BetaManagedAgentsSessionAsyncToolsDisabledParams> disabled
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsSessionAsyncToolsEnabledParams value:
                enabled(value);
                break;
            case BetaManagedAgentsSessionAsyncToolsDisabledParams value:
                disabled(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsSessionAsyncToolsParams"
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
    ///     (BetaManagedAgentsSessionAsyncToolsEnabledParams value) =&gt; {...},
    ///     (BetaManagedAgentsSessionAsyncToolsDisabledParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsSessionAsyncToolsEnabledParams, T> enabled,
        Func<BetaManagedAgentsSessionAsyncToolsDisabledParams, T> disabled
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsSessionAsyncToolsEnabledParams value => enabled(value),
            BetaManagedAgentsSessionAsyncToolsDisabledParams value => disabled(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsSessionAsyncToolsParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsSessionAsyncToolsParams(
        BetaManagedAgentsSessionAsyncToolsEnabledParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsSessionAsyncToolsParams(
        BetaManagedAgentsSessionAsyncToolsDisabledParams value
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
                "Data did not match any variant of BetaManagedAgentsSessionAsyncToolsParams"
            );
        }
        this.Switch((enabled) => enabled.Validate(), (disabled) => disabled.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsSessionAsyncToolsParams? other) =>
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
            BetaManagedAgentsSessionAsyncToolsEnabledParams _ => 0,
            BetaManagedAgentsSessionAsyncToolsDisabledParams _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsSessionAsyncToolsParamsConverter
    : JsonConverter<BetaManagedAgentsSessionAsyncToolsParams>
{
    public override BetaManagedAgentsSessionAsyncToolsParams? Read(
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
            case "enabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionAsyncToolsEnabledParams>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionAsyncToolsDisabledParams>(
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
                return new BetaManagedAgentsSessionAsyncToolsParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSessionAsyncToolsParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsSessionAsyncToolsParamsTypeConverter))]
public enum BetaManagedAgentsSessionAsyncToolsParamsType
{
    Enabled = 924343854,
    Disabled = 2068438255,
}

sealed class BetaManagedAgentsSessionAsyncToolsParamsTypeConverter
    : JsonConverter<BetaManagedAgentsSessionAsyncToolsParamsType>
{
    public override BetaManagedAgentsSessionAsyncToolsParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enabled" => BetaManagedAgentsSessionAsyncToolsParamsType.Enabled,
            "disabled" => BetaManagedAgentsSessionAsyncToolsParamsType.Disabled,
            _ => (BetaManagedAgentsSessionAsyncToolsParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSessionAsyncToolsParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsSessionAsyncToolsParamsType.Enabled => "enabled",
                BetaManagedAgentsSessionAsyncToolsParamsType.Disabled => "disabled",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
