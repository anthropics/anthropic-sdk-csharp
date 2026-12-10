using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.SpendLimits.IncreaseRequests;

/// <summary>
/// How the request was resolved: `auto_approval` when it was approved automatically
/// under the organization's auto-approval setting, and `decision` for every other
/// resolution (an approve or deny call to this API, an admin's action in claude.ai,
/// or an action by Anthropic).
/// </summary>
[JsonConverter(typeof(BetaSpendLimitIncreaseRequestResolutionConverter))]
public record class BetaSpendLimitIncreaseRequestResolution : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaSpendLimitIncreaseRequestResolutionType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaSpendLimitIncreaseRequestDecisionResolution _ =>
                    BetaSpendLimitIncreaseRequestResolutionType.Decision,
                BetaSpendLimitIncreaseRequestAutoApprovalResolution _ =>
                    BetaSpendLimitIncreaseRequestResolutionType.AutoApproval,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaSpendLimitIncreaseRequestResolutionType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaSpendLimitIncreaseRequestResolution(
        BetaSpendLimitIncreaseRequestDecisionResolution value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaSpendLimitIncreaseRequestResolution(
        BetaSpendLimitIncreaseRequestAutoApprovalResolution value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaSpendLimitIncreaseRequestResolution(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaSpendLimitIncreaseRequestDecisionResolution"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDecision(out var value)) {
    ///     // `value` is of type `BetaSpendLimitIncreaseRequestDecisionResolution`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDecision(
        [NotNullWhen(true)] out BetaSpendLimitIncreaseRequestDecisionResolution? value
    )
    {
        value = this.Value as BetaSpendLimitIncreaseRequestDecisionResolution;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaSpendLimitIncreaseRequestAutoApprovalResolution"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAutoApproval(out var value)) {
    ///     // `value` is of type `BetaSpendLimitIncreaseRequestAutoApprovalResolution`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAutoApproval(
        [NotNullWhen(true)] out BetaSpendLimitIncreaseRequestAutoApprovalResolution? value
    )
    {
        value = this.Value as BetaSpendLimitIncreaseRequestAutoApprovalResolution;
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
    ///     (BetaSpendLimitIncreaseRequestDecisionResolution value) =&gt; {...},
    ///     (BetaSpendLimitIncreaseRequestAutoApprovalResolution value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaSpendLimitIncreaseRequestDecisionResolution> decision,
        Action<BetaSpendLimitIncreaseRequestAutoApprovalResolution> autoApproval
    )
    {
        switch (this.Value)
        {
            case BetaSpendLimitIncreaseRequestDecisionResolution value:
                decision(value);
                break;
            case BetaSpendLimitIncreaseRequestAutoApprovalResolution value:
                autoApproval(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaSpendLimitIncreaseRequestResolution"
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
    ///     (BetaSpendLimitIncreaseRequestDecisionResolution value) =&gt; {...},
    ///     (BetaSpendLimitIncreaseRequestAutoApprovalResolution value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaSpendLimitIncreaseRequestDecisionResolution, T> decision,
        Func<BetaSpendLimitIncreaseRequestAutoApprovalResolution, T> autoApproval
    )
    {
        return this.Value switch
        {
            BetaSpendLimitIncreaseRequestDecisionResolution value => decision(value),
            BetaSpendLimitIncreaseRequestAutoApprovalResolution value => autoApproval(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaSpendLimitIncreaseRequestResolution"
            ),
        };
    }

    public static implicit operator BetaSpendLimitIncreaseRequestResolution(
        BetaSpendLimitIncreaseRequestDecisionResolution value
    ) => new(value);

    public static implicit operator BetaSpendLimitIncreaseRequestResolution(
        BetaSpendLimitIncreaseRequestAutoApprovalResolution value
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
                "Data did not match any variant of BetaSpendLimitIncreaseRequestResolution"
            );
        }
        this.Switch((decision) => decision.Validate(), (autoApproval) => autoApproval.Validate());
    }

    public virtual bool Equals(BetaSpendLimitIncreaseRequestResolution? other) =>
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
            BetaSpendLimitIncreaseRequestDecisionResolution _ => 0,
            BetaSpendLimitIncreaseRequestAutoApprovalResolution _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaSpendLimitIncreaseRequestResolutionConverter
    : JsonConverter<BetaSpendLimitIncreaseRequestResolution>
{
    public override BetaSpendLimitIncreaseRequestResolution? Read(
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
            case "decision":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaSpendLimitIncreaseRequestDecisionResolution>(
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
            case "auto_approval":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaSpendLimitIncreaseRequestAutoApprovalResolution>(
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
                return new BetaSpendLimitIncreaseRequestResolution(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaSpendLimitIncreaseRequestResolution value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaSpendLimitIncreaseRequestResolutionTypeConverter))]
public enum BetaSpendLimitIncreaseRequestResolutionType
{
    Decision = 67364674,
    AutoApproval = 320668513,
}

sealed class BetaSpendLimitIncreaseRequestResolutionTypeConverter
    : JsonConverter<BetaSpendLimitIncreaseRequestResolutionType>
{
    public override BetaSpendLimitIncreaseRequestResolutionType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "decision" => BetaSpendLimitIncreaseRequestResolutionType.Decision,
            "auto_approval" => BetaSpendLimitIncreaseRequestResolutionType.AutoApproval,
            _ => (BetaSpendLimitIncreaseRequestResolutionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaSpendLimitIncreaseRequestResolutionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaSpendLimitIncreaseRequestResolutionType.Decision => "decision",
                BetaSpendLimitIncreaseRequestResolutionType.AutoApproval => "auto_approval",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
