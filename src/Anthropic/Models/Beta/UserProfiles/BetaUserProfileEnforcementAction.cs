using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// A limit Anthropic has placed on the entity this profile represents and not yet
/// resolved, discriminated by `type`: `restriction` or `ban`. More types may be added;
/// read a `type` you do not recognize as `restriction`.
/// </summary>
[JsonConverter(typeof(BetaUserProfileEnforcementActionConverter))]
public record class BetaUserProfileEnforcementAction : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string ID
    {
        get
        {
            return this.Value switch
            {
                BetaUserProfileEnforcementActionRestriction x => x.ID,
                BetaUserProfileEnforcementActionBan x => x.ID,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "id"),
            };
        }
    }

    public ApiEnum<string, BetaUserProfileEnforcementActionNextStep>? Action
    {
        get
        {
            return this.Value switch
            {
                BetaUserProfileEnforcementActionRestriction x => x.Action,
                BetaUserProfileEnforcementActionBan x => x.Action,
                _ => WrappedJsonSerializer.GetNullableClassProperty<
                    ApiEnum<string, BetaUserProfileEnforcementActionNextStep>
                >(this.Json, "action"),
            };
        }
    }

    public DateTimeOffset? ExpiresAt
    {
        get
        {
            return this.Value switch
            {
                BetaUserProfileEnforcementActionRestriction x => x.ExpiresAt,
                BetaUserProfileEnforcementActionBan x => x.ExpiresAt,
                _ => WrappedJsonSerializer.GetNullableStructProperty<DateTimeOffset>(
                    this.Json,
                    "expires_at"
                ),
            };
        }
    }

    public DateTimeOffset OpenedAt
    {
        get
        {
            return this.Value switch
            {
                BetaUserProfileEnforcementActionRestriction x => x.OpenedAt,
                BetaUserProfileEnforcementActionBan x => x.OpenedAt,
                _ => WrappedJsonSerializer.GetNotNullStructProperty<DateTimeOffset>(
                    this.Json,
                    "opened_at"
                ),
            };
        }
    }

    public ApiEnum<string, BetaUserProfileEnforcementActionReason> Reason
    {
        get
        {
            return this.Value switch
            {
                BetaUserProfileEnforcementActionRestriction x => x.Reason,
                BetaUserProfileEnforcementActionBan x => x.Reason,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaUserProfileEnforcementActionReason>
                >(this.Json, "reason"),
            };
        }
    }

    public ApiEnum<string, BetaUserProfileEnforcementActionType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaUserProfileEnforcementActionRestriction _ =>
                    BetaUserProfileEnforcementActionType.Restriction,
                BetaUserProfileEnforcementActionBan _ => BetaUserProfileEnforcementActionType.Ban,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaUserProfileEnforcementActionType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaUserProfileEnforcementAction(
        BetaUserProfileEnforcementActionRestriction value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaUserProfileEnforcementAction(
        BetaUserProfileEnforcementActionBan value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaUserProfileEnforcementAction(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaUserProfileEnforcementActionRestriction"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRestriction(out var value)) {
    ///     // `value` is of type `BetaUserProfileEnforcementActionRestriction`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRestriction(
        [NotNullWhen(true)] out BetaUserProfileEnforcementActionRestriction? value
    )
    {
        value = this.Value as BetaUserProfileEnforcementActionRestriction;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaUserProfileEnforcementActionBan"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBan(out var value)) {
    ///     // `value` is of type `BetaUserProfileEnforcementActionBan`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBan([NotNullWhen(true)] out BetaUserProfileEnforcementActionBan? value)
    {
        value = this.Value as BetaUserProfileEnforcementActionBan;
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
    ///     (BetaUserProfileEnforcementActionRestriction value) =&gt; {...},
    ///     (BetaUserProfileEnforcementActionBan value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaUserProfileEnforcementActionRestriction> restriction,
        Action<BetaUserProfileEnforcementActionBan> ban
    )
    {
        switch (this.Value)
        {
            case BetaUserProfileEnforcementActionRestriction value:
                restriction(value);
                break;
            case BetaUserProfileEnforcementActionBan value:
                ban(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaUserProfileEnforcementAction"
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
    ///     (BetaUserProfileEnforcementActionRestriction value) =&gt; {...},
    ///     (BetaUserProfileEnforcementActionBan value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaUserProfileEnforcementActionRestriction, T> restriction,
        Func<BetaUserProfileEnforcementActionBan, T> ban
    )
    {
        return this.Value switch
        {
            BetaUserProfileEnforcementActionRestriction value => restriction(value),
            BetaUserProfileEnforcementActionBan value => ban(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaUserProfileEnforcementAction"
            ),
        };
    }

    public static implicit operator BetaUserProfileEnforcementAction(
        BetaUserProfileEnforcementActionRestriction value
    ) => new(value);

    public static implicit operator BetaUserProfileEnforcementAction(
        BetaUserProfileEnforcementActionBan value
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
                "Data did not match any variant of BetaUserProfileEnforcementAction"
            );
        }
        this.Switch((restriction) => restriction.Validate(), (ban) => ban.Validate());
    }

    public virtual bool Equals(BetaUserProfileEnforcementAction? other) =>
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
            BetaUserProfileEnforcementActionRestriction _ => 0,
            BetaUserProfileEnforcementActionBan _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaUserProfileEnforcementActionConverter
    : JsonConverter<BetaUserProfileEnforcementAction>
{
    public override BetaUserProfileEnforcementAction? Read(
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
            case "restriction":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaUserProfileEnforcementActionRestriction>(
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
            case "ban":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaUserProfileEnforcementActionBan>(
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
                return new BetaUserProfileEnforcementAction(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaUserProfileEnforcementAction value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaUserProfileEnforcementActionTypeConverter))]
public enum BetaUserProfileEnforcementActionType
{
    Restriction = 2080594601,
    Ban = 146851812,
}

sealed class BetaUserProfileEnforcementActionTypeConverter
    : JsonConverter<BetaUserProfileEnforcementActionType>
{
    public override BetaUserProfileEnforcementActionType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "restriction" => BetaUserProfileEnforcementActionType.Restriction,
            "ban" => BetaUserProfileEnforcementActionType.Ban,
            _ => (BetaUserProfileEnforcementActionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaUserProfileEnforcementActionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaUserProfileEnforcementActionType.Restriction => "restriction",
                BetaUserProfileEnforcementActionType.Ban => "ban",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
