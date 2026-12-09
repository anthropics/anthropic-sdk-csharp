using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Agents;

/// <summary>
/// A custom tool that the API client runs rather than the agent. Calls reach the
/// client as `agent.custom_tool_use` events, and each event says what the client
/// does next. The tool's `permission_policy` sets how the server decides each call:
/// it allows the call (`always_allow`), asks for a `user.tool_confirmation` first
/// (`always_ask`), or judges each call and can allow it, ask or refuse it (`auto`).
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsCustomToolParams,
        BetaManagedAgentsCustomToolParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsCustomToolParams : JsonModel
{
    /// <summary>
    /// Description of what the tool does, shown to the agent to help it decide when
    /// to use the tool.
    /// </summary>
    public required string Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// JSON Schema defining the expected input parameters for the tool.
    /// </summary>
    public required BetaManagedAgentsCustomToolInputSchema InputSchema
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsCustomToolInputSchema>(
                "input_schema"
            );
        }
        init { this._rawData.Set("input_schema", value); }
    }

    /// <summary>
    /// Unique name for the tool. 1-128 characters; letters, digits, underscores,
    /// and hyphens.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Permission policy for this tool, evaluated by the server for each call. The
    /// decision is in `evaluated_permission` on the call's `agent.custom_tool_use`
    /// event. On allow the client runs the tool and sends `user.custom_tool_result`.
    /// On ask the client first answers with `user.tool_confirmation` naming the
    /// event id and, if it allowed the call, runs the tool and sends `user.custom_tool_result`
    /// for the same id. On deny the client does not run the tool: the server closes
    /// the call with an error result itself, any result the client sends for that
    /// id has no effect, and the agent continues. Defaults to always_allow.
    /// </summary>
    public BetaManagedAgentsCustomToolParamsPermissionPolicy? PermissionPolicy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsCustomToolParamsPermissionPolicy>(
                "permission_policy"
            );
        }
        init { this._rawData.Set("permission_policy", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Description;
        this.InputSchema.Validate();
        _ = this.Name;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("custom")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        this.PermissionPolicy?.Validate();
    }

    public BetaManagedAgentsCustomToolParams()
    {
        this.Type = JsonSerializer.SerializeToElement("custom");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsCustomToolParams(
        BetaManagedAgentsCustomToolParams betaManagedAgentsCustomToolParams
    )
        : base(betaManagedAgentsCustomToolParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsCustomToolParams(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("custom");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsCustomToolParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsCustomToolParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsCustomToolParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsCustomToolParamsFromRaw : IFromRawJson<BetaManagedAgentsCustomToolParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsCustomToolParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsCustomToolParams.FromRawUnchecked(rawData);
}

/// <summary>
/// Permission policy for this tool, evaluated by the server for each call. The decision
/// is in `evaluated_permission` on the call's `agent.custom_tool_use` event. On allow
/// the client runs the tool and sends `user.custom_tool_result`. On ask the client
/// first answers with `user.tool_confirmation` naming the event id and, if it allowed
/// the call, runs the tool and sends `user.custom_tool_result` for the same id.
/// On deny the client does not run the tool: the server closes the call with an
/// error result itself, any result the client sends for that id has no effect, and
/// the agent continues. Defaults to always_allow.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsCustomToolParamsPermissionPolicyConverter))]
public record class BetaManagedAgentsCustomToolParamsPermissionPolicy : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsCustomToolParamsPermissionPolicyType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsAlwaysAllowPolicy _ =>
                    BetaManagedAgentsCustomToolParamsPermissionPolicyType.AlwaysAllow,
                BetaManagedAgentsAlwaysAskPolicy _ =>
                    BetaManagedAgentsCustomToolParamsPermissionPolicyType.AlwaysAsk,
                BetaManagedAgentsAutoPolicy _ =>
                    BetaManagedAgentsCustomToolParamsPermissionPolicyType.Auto,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsCustomToolParamsPermissionPolicyType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsCustomToolParamsPermissionPolicy(
        BetaManagedAgentsAlwaysAllowPolicy value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsCustomToolParamsPermissionPolicy(
        BetaManagedAgentsAlwaysAskPolicy value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsCustomToolParamsPermissionPolicy(
        BetaManagedAgentsAutoPolicy value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsCustomToolParamsPermissionPolicy(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAlwaysAllowPolicy"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsAlwaysAllow(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAlwaysAllowPolicy`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsAlwaysAllow(
        [NotNullWhen(true)] out BetaManagedAgentsAlwaysAllowPolicy? value
    )
    {
        value = this.Value as BetaManagedAgentsAlwaysAllowPolicy;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAlwaysAskPolicy"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsAlwaysAsk(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAlwaysAskPolicy`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsAlwaysAsk(
        [NotNullWhen(true)] out BetaManagedAgentsAlwaysAskPolicy? value
    )
    {
        value = this.Value as BetaManagedAgentsAlwaysAskPolicy;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAutoPolicy"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsAuto(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAutoPolicy`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsAuto(
        [NotNullWhen(true)] out BetaManagedAgentsAutoPolicy? value
    )
    {
        value = this.Value as BetaManagedAgentsAutoPolicy;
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
    ///     (BetaManagedAgentsAlwaysAllowPolicy value) =&gt; {...},
    ///     (BetaManagedAgentsAlwaysAskPolicy value) =&gt; {...},
    ///     (BetaManagedAgentsAutoPolicy value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaManagedAgentsAlwaysAllowPolicy> betaManagedAgentsAlwaysAllow,
        System::Action<BetaManagedAgentsAlwaysAskPolicy> betaManagedAgentsAlwaysAsk,
        System::Action<BetaManagedAgentsAutoPolicy> betaManagedAgentsAuto
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsAlwaysAllowPolicy value:
                betaManagedAgentsAlwaysAllow(value);
                break;
            case BetaManagedAgentsAlwaysAskPolicy value:
                betaManagedAgentsAlwaysAsk(value);
                break;
            case BetaManagedAgentsAutoPolicy value:
                betaManagedAgentsAuto(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsCustomToolParamsPermissionPolicy"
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
    ///     (BetaManagedAgentsAlwaysAllowPolicy value) =&gt; {...},
    ///     (BetaManagedAgentsAlwaysAskPolicy value) =&gt; {...},
    ///     (BetaManagedAgentsAutoPolicy value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaManagedAgentsAlwaysAllowPolicy, T> betaManagedAgentsAlwaysAllow,
        System::Func<BetaManagedAgentsAlwaysAskPolicy, T> betaManagedAgentsAlwaysAsk,
        System::Func<BetaManagedAgentsAutoPolicy, T> betaManagedAgentsAuto
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsAlwaysAllowPolicy value => betaManagedAgentsAlwaysAllow(value),
            BetaManagedAgentsAlwaysAskPolicy value => betaManagedAgentsAlwaysAsk(value),
            BetaManagedAgentsAutoPolicy value => betaManagedAgentsAuto(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsCustomToolParamsPermissionPolicy"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsCustomToolParamsPermissionPolicy(
        BetaManagedAgentsAlwaysAllowPolicy value
    ) => new(value);

    public static implicit operator BetaManagedAgentsCustomToolParamsPermissionPolicy(
        BetaManagedAgentsAlwaysAskPolicy value
    ) => new(value);

    public static implicit operator BetaManagedAgentsCustomToolParamsPermissionPolicy(
        BetaManagedAgentsAutoPolicy value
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
                "Data did not match any variant of BetaManagedAgentsCustomToolParamsPermissionPolicy"
            );
        }
        this.Switch(
            (betaManagedAgentsAlwaysAllow) => betaManagedAgentsAlwaysAllow.Validate(),
            (betaManagedAgentsAlwaysAsk) => betaManagedAgentsAlwaysAsk.Validate(),
            (betaManagedAgentsAuto) => betaManagedAgentsAuto.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsCustomToolParamsPermissionPolicy? other) =>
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
            BetaManagedAgentsAlwaysAllowPolicy _ => 0,
            BetaManagedAgentsAlwaysAskPolicy _ => 1,
            BetaManagedAgentsAutoPolicy _ => 2,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsCustomToolParamsPermissionPolicyConverter
    : JsonConverter<BetaManagedAgentsCustomToolParamsPermissionPolicy?>
{
    public override BetaManagedAgentsCustomToolParamsPermissionPolicy? Read(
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
            case "always_allow":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAlwaysAllowPolicy>(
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
            case "always_ask":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsAlwaysAskPolicy>(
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
            case "auto":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsAutoPolicy>(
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
                return new BetaManagedAgentsCustomToolParamsPermissionPolicy(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsCustomToolParamsPermissionPolicy? value,
        JsonSerializerOptions options
    )
    {
        if (value == null)
        {
            writer.WriteNullValue();
            return;
        }

        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsCustomToolParamsPermissionPolicyTypeConverter))]
public enum BetaManagedAgentsCustomToolParamsPermissionPolicyType
{
    AlwaysAllow = 1259002642,
    AlwaysAsk = 1970130969,
    Auto = 832772817,
}

sealed class BetaManagedAgentsCustomToolParamsPermissionPolicyTypeConverter
    : JsonConverter<BetaManagedAgentsCustomToolParamsPermissionPolicyType>
{
    public override BetaManagedAgentsCustomToolParamsPermissionPolicyType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "always_allow" => BetaManagedAgentsCustomToolParamsPermissionPolicyType.AlwaysAllow,
            "always_ask" => BetaManagedAgentsCustomToolParamsPermissionPolicyType.AlwaysAsk,
            "auto" => BetaManagedAgentsCustomToolParamsPermissionPolicyType.Auto,
            _ => (BetaManagedAgentsCustomToolParamsPermissionPolicyType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsCustomToolParamsPermissionPolicyType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsCustomToolParamsPermissionPolicyType.AlwaysAllow => "always_allow",
                BetaManagedAgentsCustomToolParamsPermissionPolicyType.AlwaysAsk => "always_ask",
                BetaManagedAgentsCustomToolParamsPermissionPolicyType.Auto => "auto",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
