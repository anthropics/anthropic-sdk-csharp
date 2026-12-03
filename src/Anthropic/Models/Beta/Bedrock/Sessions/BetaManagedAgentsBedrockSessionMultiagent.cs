using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// Resolved multiagent orchestration configuration as returned on a `session` on
/// Amazon Bedrock.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockSessionMultiagentConverter))]
public record class BetaManagedAgentsBedrockSessionMultiagent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockSessionMultiagentType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockSessionMultiagentCoordinator _ =>
                    BetaManagedAgentsBedrockSessionMultiagentType.Coordinator,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockSessionMultiagentType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockSessionMultiagent(
        BetaManagedAgentsBedrockSessionMultiagentCoordinator value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionMultiagent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockSessionMultiagentCoordinator"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCoordinator(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockSessionMultiagentCoordinator`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCoordinator(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockSessionMultiagentCoordinator? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockSessionMultiagentCoordinator;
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
    ///     (BetaManagedAgentsBedrockSessionMultiagentCoordinator value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<BetaManagedAgentsBedrockSessionMultiagentCoordinator> coordinator)
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBedrockSessionMultiagentCoordinator value:
                coordinator(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockSessionMultiagent"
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
    ///     (BetaManagedAgentsBedrockSessionMultiagentCoordinator value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<BetaManagedAgentsBedrockSessionMultiagentCoordinator, T> coordinator)
    {
        return this.Value switch
        {
            BetaManagedAgentsBedrockSessionMultiagentCoordinator value => coordinator(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockSessionMultiagent"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockSessionMultiagent(
        BetaManagedAgentsBedrockSessionMultiagentCoordinator value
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
                "Data did not match any variant of BetaManagedAgentsBedrockSessionMultiagent"
            );
        }
        this.Switch((coordinator) => coordinator.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsBedrockSessionMultiagent? other) =>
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
            BetaManagedAgentsBedrockSessionMultiagentCoordinator _ => 0,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockSessionMultiagentConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionMultiagent>
{
    public override BetaManagedAgentsBedrockSessionMultiagent? Read(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionMultiagentCoordinator>(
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
                return new BetaManagedAgentsBedrockSessionMultiagent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionMultiagent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockSessionMultiagentTypeConverter))]
public enum BetaManagedAgentsBedrockSessionMultiagentType
{
    Coordinator = 1212950186,
}

sealed class BetaManagedAgentsBedrockSessionMultiagentTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionMultiagentType>
{
    public override BetaManagedAgentsBedrockSessionMultiagentType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "coordinator" => BetaManagedAgentsBedrockSessionMultiagentType.Coordinator,
            _ => (BetaManagedAgentsBedrockSessionMultiagentType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionMultiagentType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockSessionMultiagentType.Coordinator => "coordinator",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
