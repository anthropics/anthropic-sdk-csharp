using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// The caller that made a request: a person, an IAM role, an IAM user or an AWS account's
/// root user. Treat a `type` you don't know as an unknown caller.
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
                BetaManagedAgentsIamUserActor _ => BetaManagedAgentsCallerIdentityType.IamUserActor,
                BetaManagedAgentsRootUserActor _ =>
                    BetaManagedAgentsCallerIdentityType.RootUserActor,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsCallerIdentityType>
                >(this.Json, "type"),
            };
        }
    }

    public string? Arn
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsPersonActor _ => null,
                BetaManagedAgentsRoleActor x => x.Arn,
                BetaManagedAgentsIamUserActor x => x.Arn,
                BetaManagedAgentsRootUserActor x => x.Arn,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "arn"),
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

    public BetaManagedAgentsCallerIdentity(
        BetaManagedAgentsIamUserActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsCallerIdentity(
        BetaManagedAgentsRootUserActor value,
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
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsIamUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickIamUserActor(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsIamUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickIamUserActor([NotNullWhen(true)] out BetaManagedAgentsIamUserActor? value)
    {
        value = this.Value as BetaManagedAgentsIamUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsRootUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRootUserActor(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsRootUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRootUserActor([NotNullWhen(true)] out BetaManagedAgentsRootUserActor? value)
    {
        value = this.Value as BetaManagedAgentsRootUserActor;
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
    ///     (BetaManagedAgentsRoleActor value) =&gt; {...},
    ///     (BetaManagedAgentsIamUserActor value) =&gt; {...},
    ///     (BetaManagedAgentsRootUserActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsPersonActor> personActor,
        Action<BetaManagedAgentsRoleActor> roleActor,
        Action<BetaManagedAgentsIamUserActor> iamUserActor,
        Action<BetaManagedAgentsRootUserActor> rootUserActor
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
            case BetaManagedAgentsIamUserActor value:
                iamUserActor(value);
                break;
            case BetaManagedAgentsRootUserActor value:
                rootUserActor(value);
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
    ///     (BetaManagedAgentsRoleActor value) =&gt; {...},
    ///     (BetaManagedAgentsIamUserActor value) =&gt; {...},
    ///     (BetaManagedAgentsRootUserActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsPersonActor, T> personActor,
        Func<BetaManagedAgentsRoleActor, T> roleActor,
        Func<BetaManagedAgentsIamUserActor, T> iamUserActor,
        Func<BetaManagedAgentsRootUserActor, T> rootUserActor
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsPersonActor value => personActor(value),
            BetaManagedAgentsRoleActor value => roleActor(value),
            BetaManagedAgentsIamUserActor value => iamUserActor(value),
            BetaManagedAgentsRootUserActor value => rootUserActor(value),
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

    public static implicit operator BetaManagedAgentsCallerIdentity(
        BetaManagedAgentsIamUserActor value
    ) => new(value);

    public static implicit operator BetaManagedAgentsCallerIdentity(
        BetaManagedAgentsRootUserActor value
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
        this.Switch(
            (personActor) => personActor.Validate(),
            (roleActor) => roleActor.Validate(),
            (iamUserActor) => iamUserActor.Validate(),
            (rootUserActor) => rootUserActor.Validate()
        );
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
            BetaManagedAgentsIamUserActor _ => 2,
            BetaManagedAgentsRootUserActor _ => 3,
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
            case "iam_user_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsIamUserActor>(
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
            case "root_user_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsRootUserActor>(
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
    IamUserActor = 1486377292,
    RootUserActor = 2124639097,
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
            "iam_user_actor" => BetaManagedAgentsCallerIdentityType.IamUserActor,
            "root_user_actor" => BetaManagedAgentsCallerIdentityType.RootUserActor,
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
                BetaManagedAgentsCallerIdentityType.IamUserActor => "iam_user_actor",
                BetaManagedAgentsCallerIdentityType.RootUserActor => "root_user_actor",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
