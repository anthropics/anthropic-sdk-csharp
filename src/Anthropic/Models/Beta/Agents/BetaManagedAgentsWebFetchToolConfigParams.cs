using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Agents;

/// <summary>
/// Configuration override for the web_fetch tool.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsWebFetchToolConfigParams,
        BetaManagedAgentsWebFetchToolConfigParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsWebFetchToolConfigParams : JsonModel
{
    /// <summary>
    /// Must be "web_fetch".
    /// </summary>
    public JsonElement Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// Only fetch URLs whose host is one of these domains or a subdomain of one.
    /// Each entry is a plain hostname like "docs.example.com" (no scheme, port,
    /// or path). At most 64 entries; an empty list is rejected (omit the field instead).
    /// Cannot be combined with blocked_domains.
    /// </summary>
    public IReadOnlyList<string>? AllowedDomains
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("allowed_domains");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("allowed_domains");
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "allowed_domains",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Never fetch URLs whose host is one of these domains or a subdomain of one.
    /// Each entry is a plain hostname like "ads.example.com" (no scheme, port, or
    /// path). At most 64 entries; an empty list is rejected (omit the field instead).
    /// Cannot be combined with allowed_domains.
    /// </summary>
    public IReadOnlyList<string>? BlockedDomains
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("blocked_domains");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("blocked_domains");
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "blocked_domains",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Whether this tool is enabled and available to Claude. Overrides the default_config setting.
    /// </summary>
    public bool? Enabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("enabled");
        }
        init { this._rawData.Set("enabled", value); }
    }

    /// <summary>
    /// Maximum number of tokens of fetched text content to include in context per
    /// call. Does not apply to binary content such as PDFs.
    /// </summary>
    public int? MaxContentTokens
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("max_content_tokens");
        }
        init { this._rawData.Set("max_content_tokens", value); }
    }

    /// <summary>
    /// Permission policy for this tool. Controls whether tool calls are auto-approved
    /// or require confirmation.
    /// </summary>
    public BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy? PermissionPolicy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy>(
                "permission_policy"
            );
        }
        init { this._rawData.Set("permission_policy", value); }
    }

    public ApiEnum<string, BetaManagedAgentsWebFetchToolConfigParamsType>? Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, BetaManagedAgentsWebFetchToolConfigParamsType>
            >("type");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("type");
                return;
            }

            this._rawData.Set("type", value);
        }
    }

    /// <summary>
    /// Which sources contribute URLs the tool may fetch. Omit to allow every source.
    /// </summary>
    public BetaManagedAgentsWebFetchUrlSourcesParams? UrlSources
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsWebFetchUrlSourcesParams>(
                "url_sources"
            );
        }
        init { this._rawData.Set("url_sources", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Name, JsonSerializer.SerializeToElement("web_fetch")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.AllowedDomains;
        _ = this.BlockedDomains;
        _ = this.Enabled;
        _ = this.MaxContentTokens;
        this.PermissionPolicy?.Validate();
        this.Type?.Validate();
        this.UrlSources?.Validate();
    }

    public BetaManagedAgentsWebFetchToolConfigParams()
    {
        this.Name = JsonSerializer.SerializeToElement("web_fetch");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsWebFetchToolConfigParams(
        BetaManagedAgentsWebFetchToolConfigParams betaManagedAgentsWebFetchToolConfigParams
    )
        : base(betaManagedAgentsWebFetchToolConfigParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsWebFetchToolConfigParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Name = JsonSerializer.SerializeToElement("web_fetch");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsWebFetchToolConfigParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsWebFetchToolConfigParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsWebFetchToolConfigParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsWebFetchToolConfigParamsFromRaw
    : IFromRawJson<BetaManagedAgentsWebFetchToolConfigParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsWebFetchToolConfigParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsWebFetchToolConfigParams.FromRawUnchecked(rawData);
}

/// <summary>
/// Permission policy for this tool. Controls whether tool calls are auto-approved
/// or require confirmation.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyConverter))]
public record class BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsAlwaysAllowPolicy _ =>
                    BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType.AlwaysAllow,
                BetaManagedAgentsAlwaysAskPolicy _ =>
                    BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType.AlwaysAsk,
                BetaManagedAgentsAutoPolicy _ =>
                    BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType.Auto,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy(
        BetaManagedAgentsAlwaysAllowPolicy value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy(
        BetaManagedAgentsAlwaysAskPolicy value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy(
        BetaManagedAgentsAutoPolicy value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy(JsonElement element)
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
                    "Data did not match any variant of BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy"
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
                "Data did not match any variant of BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy(
        BetaManagedAgentsAlwaysAllowPolicy value
    ) => new(value);

    public static implicit operator BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy(
        BetaManagedAgentsAlwaysAskPolicy value
    ) => new(value);

    public static implicit operator BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy(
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
                "Data did not match any variant of BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy"
            );
        }
        this.Switch(
            (betaManagedAgentsAlwaysAllow) => betaManagedAgentsAlwaysAllow.Validate(),
            (betaManagedAgentsAlwaysAsk) => betaManagedAgentsAlwaysAsk.Validate(),
            (betaManagedAgentsAuto) => betaManagedAgentsAuto.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy? other) =>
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

sealed class BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyConverter
    : JsonConverter<BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy?>
{
    public override BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy? Read(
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
                return new BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicy? value,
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

[JsonConverter(typeof(BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyTypeConverter))]
public enum BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType
{
    AlwaysAllow = 0,
    AlwaysAsk = 1,
    Auto = 2,
}

sealed class BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyTypeConverter
    : JsonConverter<BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType>
{
    public override BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "always_allow" =>
                BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType.AlwaysAllow,
            "always_ask" => BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType.AlwaysAsk,
            "auto" => BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType.Auto,
            _ => (BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType.AlwaysAllow =>
                    "always_allow",
                BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType.AlwaysAsk =>
                    "always_ask",
                BetaManagedAgentsWebFetchToolConfigParamsPermissionPolicyType.Auto => "auto",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(BetaManagedAgentsWebFetchToolConfigParamsTypeConverter))]
public enum BetaManagedAgentsWebFetchToolConfigParamsType
{
    WebFetch = 0,
}

sealed class BetaManagedAgentsWebFetchToolConfigParamsTypeConverter
    : JsonConverter<BetaManagedAgentsWebFetchToolConfigParamsType>
{
    public override BetaManagedAgentsWebFetchToolConfigParamsType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "web_fetch" => BetaManagedAgentsWebFetchToolConfigParamsType.WebFetch,
            _ => (BetaManagedAgentsWebFetchToolConfigParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsWebFetchToolConfigParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsWebFetchToolConfigParamsType.WebFetch => "web_fetch",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
