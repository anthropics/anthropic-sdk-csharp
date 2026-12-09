using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

[JsonConverter(typeof(BetaIPAllowlistAdminAccessConverter))]
public record class BetaIPAllowlistAdminAccess : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaIPAllowlistAdminAccessType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaIPAllowlistAdminAccessAnyAddress _ => BetaIPAllowlistAdminAccessType.AnyAddress,
                BetaIPAllowlistAdminAccessListedAddressesOnly _ =>
                    BetaIPAllowlistAdminAccessType.ListedAddressesOnly,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaIPAllowlistAdminAccessType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaIPAllowlistAdminAccess(
        BetaIPAllowlistAdminAccessAnyAddress value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaIPAllowlistAdminAccess(
        BetaIPAllowlistAdminAccessListedAddressesOnly value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaIPAllowlistAdminAccess(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistAdminAccessAnyAddress"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAnyAddress(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistAdminAccessAnyAddress`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAnyAddress(
        [NotNullWhen(true)] out BetaIPAllowlistAdminAccessAnyAddress? value
    )
    {
        value = this.Value as BetaIPAllowlistAdminAccessAnyAddress;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistAdminAccessListedAddressesOnly"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickListedAddressesOnly(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistAdminAccessListedAddressesOnly`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickListedAddressesOnly(
        [NotNullWhen(true)] out BetaIPAllowlistAdminAccessListedAddressesOnly? value
    )
    {
        value = this.Value as BetaIPAllowlistAdminAccessListedAddressesOnly;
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
    ///     (BetaIPAllowlistAdminAccessAnyAddress value) =&gt; {...},
    ///     (BetaIPAllowlistAdminAccessListedAddressesOnly value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaIPAllowlistAdminAccessAnyAddress> anyAddress,
        Action<BetaIPAllowlistAdminAccessListedAddressesOnly> listedAddressesOnly
    )
    {
        switch (this.Value)
        {
            case BetaIPAllowlistAdminAccessAnyAddress value:
                anyAddress(value);
                break;
            case BetaIPAllowlistAdminAccessListedAddressesOnly value:
                listedAddressesOnly(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaIPAllowlistAdminAccess"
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
    ///     (BetaIPAllowlistAdminAccessAnyAddress value) =&gt; {...},
    ///     (BetaIPAllowlistAdminAccessListedAddressesOnly value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaIPAllowlistAdminAccessAnyAddress, T> anyAddress,
        Func<BetaIPAllowlistAdminAccessListedAddressesOnly, T> listedAddressesOnly
    )
    {
        return this.Value switch
        {
            BetaIPAllowlistAdminAccessAnyAddress value => anyAddress(value),
            BetaIPAllowlistAdminAccessListedAddressesOnly value => listedAddressesOnly(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaIPAllowlistAdminAccess"
            ),
        };
    }

    public static implicit operator BetaIPAllowlistAdminAccess(
        BetaIPAllowlistAdminAccessAnyAddress value
    ) => new(value);

    public static implicit operator BetaIPAllowlistAdminAccess(
        BetaIPAllowlistAdminAccessListedAddressesOnly value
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
                "Data did not match any variant of BetaIPAllowlistAdminAccess"
            );
        }
        this.Switch(
            (anyAddress) => anyAddress.Validate(),
            (listedAddressesOnly) => listedAddressesOnly.Validate()
        );
    }

    public virtual bool Equals(BetaIPAllowlistAdminAccess? other) =>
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
            BetaIPAllowlistAdminAccessAnyAddress _ => 0,
            BetaIPAllowlistAdminAccessListedAddressesOnly _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaIPAllowlistAdminAccessConverter : JsonConverter<BetaIPAllowlistAdminAccess>
{
    public override BetaIPAllowlistAdminAccess? Read(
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
            case "any_address":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPAllowlistAdminAccessAnyAddress>(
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
            case "listed_addresses_only":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPAllowlistAdminAccessListedAddressesOnly>(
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
                return new BetaIPAllowlistAdminAccess(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaIPAllowlistAdminAccess value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaIPAllowlistAdminAccessTypeConverter))]
public enum BetaIPAllowlistAdminAccessType
{
    AnyAddress = 1887861538,
    ListedAddressesOnly = 1545793281,
}

sealed class BetaIPAllowlistAdminAccessTypeConverter : JsonConverter<BetaIPAllowlistAdminAccessType>
{
    public override BetaIPAllowlistAdminAccessType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "any_address" => BetaIPAllowlistAdminAccessType.AnyAddress,
            "listed_addresses_only" => BetaIPAllowlistAdminAccessType.ListedAddressesOnly,
            _ => (BetaIPAllowlistAdminAccessType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaIPAllowlistAdminAccessType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaIPAllowlistAdminAccessType.AnyAddress => "any_address",
                BetaIPAllowlistAdminAccessType.ListedAddressesOnly => "listed_addresses_only",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
