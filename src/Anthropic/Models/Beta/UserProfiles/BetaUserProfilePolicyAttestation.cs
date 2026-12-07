using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// A recorded policy attestation and how the platform established it, discriminated
/// by `type`: `list`, `policy` or `unspecified`. Treat a `type` you do not recognize
/// as `unspecified`; more may be added.
/// </summary>
[JsonConverter(typeof(BetaUserProfilePolicyAttestationConverter))]
public record class BetaUserProfilePolicyAttestation : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaUserProfilePolicyAttestationType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaUserProfilePolicyAttestationListMatch _ =>
                    BetaUserProfilePolicyAttestationType.List,
                BetaUserProfilePolicyAttestationDefinition _ =>
                    BetaUserProfilePolicyAttestationType.Policy,
                BetaUserProfilePolicyAttestationUnspecified _ =>
                    BetaUserProfilePolicyAttestationType.Unspecified,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaUserProfilePolicyAttestationType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaUserProfilePolicyAttestation(
        BetaUserProfilePolicyAttestationListMatch value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaUserProfilePolicyAttestation(
        BetaUserProfilePolicyAttestationDefinition value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaUserProfilePolicyAttestation(
        BetaUserProfilePolicyAttestationUnspecified value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaUserProfilePolicyAttestation(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaUserProfilePolicyAttestationListMatch"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickListMatch(out var value)) {
    ///     // `value` is of type `BetaUserProfilePolicyAttestationListMatch`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickListMatch(
        [NotNullWhen(true)] out BetaUserProfilePolicyAttestationListMatch? value
    )
    {
        value = this.Value as BetaUserProfilePolicyAttestationListMatch;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaUserProfilePolicyAttestationDefinition"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDefinition(out var value)) {
    ///     // `value` is of type `BetaUserProfilePolicyAttestationDefinition`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDefinition(
        [NotNullWhen(true)] out BetaUserProfilePolicyAttestationDefinition? value
    )
    {
        value = this.Value as BetaUserProfilePolicyAttestationDefinition;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaUserProfilePolicyAttestationUnspecified"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUnspecified(out var value)) {
    ///     // `value` is of type `BetaUserProfilePolicyAttestationUnspecified`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUnspecified(
        [NotNullWhen(true)] out BetaUserProfilePolicyAttestationUnspecified? value
    )
    {
        value = this.Value as BetaUserProfilePolicyAttestationUnspecified;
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
    ///     (BetaUserProfilePolicyAttestationListMatch value) =&gt; {...},
    ///     (BetaUserProfilePolicyAttestationDefinition value) =&gt; {...},
    ///     (BetaUserProfilePolicyAttestationUnspecified value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaUserProfilePolicyAttestationListMatch> listMatch,
        Action<BetaUserProfilePolicyAttestationDefinition> definition,
        Action<BetaUserProfilePolicyAttestationUnspecified> unspecified
    )
    {
        switch (this.Value)
        {
            case BetaUserProfilePolicyAttestationListMatch value:
                listMatch(value);
                break;
            case BetaUserProfilePolicyAttestationDefinition value:
                definition(value);
                break;
            case BetaUserProfilePolicyAttestationUnspecified value:
                unspecified(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaUserProfilePolicyAttestation"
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
    ///     (BetaUserProfilePolicyAttestationListMatch value) =&gt; {...},
    ///     (BetaUserProfilePolicyAttestationDefinition value) =&gt; {...},
    ///     (BetaUserProfilePolicyAttestationUnspecified value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaUserProfilePolicyAttestationListMatch, T> listMatch,
        Func<BetaUserProfilePolicyAttestationDefinition, T> definition,
        Func<BetaUserProfilePolicyAttestationUnspecified, T> unspecified
    )
    {
        return this.Value switch
        {
            BetaUserProfilePolicyAttestationListMatch value => listMatch(value),
            BetaUserProfilePolicyAttestationDefinition value => definition(value),
            BetaUserProfilePolicyAttestationUnspecified value => unspecified(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaUserProfilePolicyAttestation"
            ),
        };
    }

    public static implicit operator BetaUserProfilePolicyAttestation(
        BetaUserProfilePolicyAttestationListMatch value
    ) => new(value);

    public static implicit operator BetaUserProfilePolicyAttestation(
        BetaUserProfilePolicyAttestationDefinition value
    ) => new(value);

    public static implicit operator BetaUserProfilePolicyAttestation(
        BetaUserProfilePolicyAttestationUnspecified value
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
                "Data did not match any variant of BetaUserProfilePolicyAttestation"
            );
        }
        this.Switch(
            (listMatch) => listMatch.Validate(),
            (definition) => definition.Validate(),
            (unspecified) => unspecified.Validate()
        );
    }

    public virtual bool Equals(BetaUserProfilePolicyAttestation? other) =>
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
            BetaUserProfilePolicyAttestationListMatch _ => 0,
            BetaUserProfilePolicyAttestationDefinition _ => 1,
            BetaUserProfilePolicyAttestationUnspecified _ => 2,
            _ => -1,
        };
    }
}

sealed class BetaUserProfilePolicyAttestationConverter
    : JsonConverter<BetaUserProfilePolicyAttestation>
{
    public override BetaUserProfilePolicyAttestation? Read(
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
            case "list":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaUserProfilePolicyAttestationListMatch>(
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
            case "policy":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaUserProfilePolicyAttestationDefinition>(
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
            case "unspecified":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaUserProfilePolicyAttestationUnspecified>(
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
                return new BetaUserProfilePolicyAttestation(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaUserProfilePolicyAttestation value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaUserProfilePolicyAttestationTypeConverter))]
public enum BetaUserProfilePolicyAttestationType
{
    List = 1851402580,
    Policy = 198625651,
    Unspecified = 12629444,
}

sealed class BetaUserProfilePolicyAttestationTypeConverter
    : JsonConverter<BetaUserProfilePolicyAttestationType>
{
    public override BetaUserProfilePolicyAttestationType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "list" => BetaUserProfilePolicyAttestationType.List,
            "policy" => BetaUserProfilePolicyAttestationType.Policy,
            "unspecified" => BetaUserProfilePolicyAttestationType.Unspecified,
            _ => (BetaUserProfilePolicyAttestationType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaUserProfilePolicyAttestationType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaUserProfilePolicyAttestationType.List => "list",
                BetaUserProfilePolicyAttestationType.Policy => "policy",
                BetaUserProfilePolicyAttestationType.Unspecified => "unspecified",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
