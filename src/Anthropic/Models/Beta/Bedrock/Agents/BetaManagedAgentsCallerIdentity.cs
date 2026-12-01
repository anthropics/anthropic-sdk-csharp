using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// The caller that made a request: a person or an IAM role.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsCallerIdentityConverter))]
public record class BetaManagedAgentsCallerIdentity : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsCallerIdentityType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsPersonActor _ => BetaManagedAgentsCallerIdentityType.PersonActor,
                BetaManagedAgentsRoleActor _ => BetaManagedAgentsCallerIdentityType.RoleActor,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsCallerIdentityType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsCallerIdentity(
        BetaManagedAgentsPersonActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsCallerIdentity(
        BetaManagedAgentsRoleActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsCallerIdentity(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsPersonActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPersonActor(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsPersonActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPersonActor([NotNullWhen(true)] out BetaManagedAgentsPersonActor? value)
    {
        value = this.Value as BetaManagedAgentsPersonActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsRoleActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRoleActor(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsRoleActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRoleActor([NotNullWhen(true)] out BetaManagedAgentsRoleActor? value)
    {
        value = this.Value as BetaManagedAgentsRoleActor;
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
    ///     (BetaManagedAgentsPersonActor value) =&gt; {...},
    ///     (BetaManagedAgentsRoleActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsPersonActor> personActor,
        Action<BetaManagedAgentsRoleActor> roleActor
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsPersonActor value:
                personActor(value);
                break;
            case BetaManagedAgentsRoleActor value:
                roleActor(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsCallerIdentity"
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
    ///     (BetaManagedAgentsPersonActor value) =&gt; {...},
    ///     (BetaManagedAgentsRoleActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsPersonActor, T> personActor,
        Func<BetaManagedAgentsRoleActor, T> roleActor
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsPersonActor value => personActor(value),
            BetaManagedAgentsRoleActor value => roleActor(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsCallerIdentity"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsCallerIdentity(
        BetaManagedAgentsPersonActor value
    ) => new(value);

    public static implicit operator BetaManagedAgentsCallerIdentity(
        BetaManagedAgentsRoleActor value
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
                "Data did not match any variant of BetaManagedAgentsCallerIdentity"
            );
        }
        this.Switch((personActor) => personActor.Validate(), (roleActor) => roleActor.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsCallerIdentity? other) =>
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
            BetaManagedAgentsPersonActor _ => 0,
            BetaManagedAgentsRoleActor _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsCallerIdentityConverter
    : JsonConverter<BetaManagedAgentsCallerIdentity>
{
    public override BetaManagedAgentsCallerIdentity? Read(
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
            case "person_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsPersonActor>(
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
            case "role_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsRoleActor>(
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
                return new BetaManagedAgentsCallerIdentity(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsCallerIdentity value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsCallerIdentityTypeConverter))]
public enum BetaManagedAgentsCallerIdentityType
{
    PersonActor = 854578599,
    RoleActor = 62635179,
}

sealed class BetaManagedAgentsCallerIdentityTypeConverter
    : JsonConverter<BetaManagedAgentsCallerIdentityType>
{
    public override BetaManagedAgentsCallerIdentityType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "person_actor" => BetaManagedAgentsCallerIdentityType.PersonActor,
            "role_actor" => BetaManagedAgentsCallerIdentityType.RoleActor,
            _ => (BetaManagedAgentsCallerIdentityType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsCallerIdentityType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsCallerIdentityType.PersonActor => "person_actor",
                BetaManagedAgentsCallerIdentityType.RoleActor => "role_actor",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
