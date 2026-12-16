using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

/// <summary>
/// Who wrote a memory version. A write through a memory tool is a `session_actor`.
/// A write through the API is the caller, with the fields `created_by` has on a memory
/// store. Treat a `type` you don't know as an unknown writer.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockMemoryActorConverter))]
public record class BetaManagedAgentsBedrockMemoryActor : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockMemoryActorType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockSessionActor _ =>
                    BetaManagedAgentsBedrockMemoryActorType.SessionActor,
                BetaManagedAgentsPersonActor _ =>
                    BetaManagedAgentsBedrockMemoryActorType.PersonActor,
                BetaManagedAgentsRoleActor _ => BetaManagedAgentsBedrockMemoryActorType.RoleActor,
                BetaManagedAgentsIamUserActor _ =>
                    BetaManagedAgentsBedrockMemoryActorType.IamUserActor,
                BetaManagedAgentsRootUserActor _ =>
                    BetaManagedAgentsBedrockMemoryActorType.RootUserActor,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockMemoryActorType>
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
                BetaManagedAgentsBedrockSessionActor _ => null,
                BetaManagedAgentsPersonActor _ => null,
                BetaManagedAgentsRoleActor x => x.Arn,
                BetaManagedAgentsIamUserActor x => x.Arn,
                BetaManagedAgentsRootUserActor x => x.Arn,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "arn"),
            };
        }
    }

    public BetaManagedAgentsBedrockMemoryActor(
        BetaManagedAgentsBedrockSessionActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockMemoryActor(
        BetaManagedAgentsPersonActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockMemoryActor(
        BetaManagedAgentsRoleActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockMemoryActor(
        BetaManagedAgentsIamUserActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockMemoryActor(
        BetaManagedAgentsRootUserActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockMemoryActor(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockSessionActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSession(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockSessionActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSession([NotNullWhen(true)] out BetaManagedAgentsBedrockSessionActor? value)
    {
        value = this.Value as BetaManagedAgentsBedrockSessionActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsPersonActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPerson(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsPersonActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPerson([NotNullWhen(true)] out BetaManagedAgentsPersonActor? value)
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
    /// if (instance.TryPickRole(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsRoleActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRole([NotNullWhen(true)] out BetaManagedAgentsRoleActor? value)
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
    /// if (instance.TryPickIamUser(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsIamUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickIamUser([NotNullWhen(true)] out BetaManagedAgentsIamUserActor? value)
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
    /// if (instance.TryPickRootUser(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsRootUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRootUser([NotNullWhen(true)] out BetaManagedAgentsRootUserActor? value)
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
    ///     (BetaManagedAgentsBedrockSessionActor value) =&gt; {...},
    ///     (BetaManagedAgentsPersonActor value) =&gt; {...},
    ///     (BetaManagedAgentsRoleActor value) =&gt; {...},
    ///     (BetaManagedAgentsIamUserActor value) =&gt; {...},
    ///     (BetaManagedAgentsRootUserActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsBedrockSessionActor> session,
        Action<BetaManagedAgentsPersonActor> person,
        Action<BetaManagedAgentsRoleActor> role,
        Action<BetaManagedAgentsIamUserActor> iamUser,
        Action<BetaManagedAgentsRootUserActor> rootUser
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBedrockSessionActor value:
                session(value);
                break;
            case BetaManagedAgentsPersonActor value:
                person(value);
                break;
            case BetaManagedAgentsRoleActor value:
                role(value);
                break;
            case BetaManagedAgentsIamUserActor value:
                iamUser(value);
                break;
            case BetaManagedAgentsRootUserActor value:
                rootUser(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockMemoryActor"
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
    ///     (BetaManagedAgentsBedrockSessionActor value) =&gt; {...},
    ///     (BetaManagedAgentsPersonActor value) =&gt; {...},
    ///     (BetaManagedAgentsRoleActor value) =&gt; {...},
    ///     (BetaManagedAgentsIamUserActor value) =&gt; {...},
    ///     (BetaManagedAgentsRootUserActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsBedrockSessionActor, T> session,
        Func<BetaManagedAgentsPersonActor, T> person,
        Func<BetaManagedAgentsRoleActor, T> role,
        Func<BetaManagedAgentsIamUserActor, T> iamUser,
        Func<BetaManagedAgentsRootUserActor, T> rootUser
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsBedrockSessionActor value => session(value),
            BetaManagedAgentsPersonActor value => person(value),
            BetaManagedAgentsRoleActor value => role(value),
            BetaManagedAgentsIamUserActor value => iamUser(value),
            BetaManagedAgentsRootUserActor value => rootUser(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockMemoryActor"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockMemoryActor(
        BetaManagedAgentsBedrockSessionActor value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockMemoryActor(
        BetaManagedAgentsPersonActor value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockMemoryActor(
        BetaManagedAgentsRoleActor value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockMemoryActor(
        BetaManagedAgentsIamUserActor value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockMemoryActor(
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
                "Data did not match any variant of BetaManagedAgentsBedrockMemoryActor"
            );
        }
        this.Switch(
            (session) => session.Validate(),
            (person) => person.Validate(),
            (role) => role.Validate(),
            (iamUser) => iamUser.Validate(),
            (rootUser) => rootUser.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsBedrockMemoryActor? other) =>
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
            BetaManagedAgentsBedrockSessionActor _ => 0,
            BetaManagedAgentsPersonActor _ => 1,
            BetaManagedAgentsRoleActor _ => 2,
            BetaManagedAgentsIamUserActor _ => 3,
            BetaManagedAgentsRootUserActor _ => 4,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockMemoryActorConverter
    : JsonConverter<BetaManagedAgentsBedrockMemoryActor>
{
    public override BetaManagedAgentsBedrockMemoryActor? Read(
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
            case "session_actor":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionActor>(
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
                return new BetaManagedAgentsBedrockMemoryActor(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockMemoryActor value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockMemoryActorTypeConverter))]
public enum BetaManagedAgentsBedrockMemoryActorType
{
    SessionActor = 1769323798,
    PersonActor = 854578599,
    RoleActor = 62635179,
    IamUserActor = 1486377292,
    RootUserActor = 2124639097,
}

sealed class BetaManagedAgentsBedrockMemoryActorTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockMemoryActorType>
{
    public override BetaManagedAgentsBedrockMemoryActorType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "session_actor" => BetaManagedAgentsBedrockMemoryActorType.SessionActor,
            "person_actor" => BetaManagedAgentsBedrockMemoryActorType.PersonActor,
            "role_actor" => BetaManagedAgentsBedrockMemoryActorType.RoleActor,
            "iam_user_actor" => BetaManagedAgentsBedrockMemoryActorType.IamUserActor,
            "root_user_actor" => BetaManagedAgentsBedrockMemoryActorType.RootUserActor,
            _ => (BetaManagedAgentsBedrockMemoryActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockMemoryActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockMemoryActorType.SessionActor => "session_actor",
                BetaManagedAgentsBedrockMemoryActorType.PersonActor => "person_actor",
                BetaManagedAgentsBedrockMemoryActorType.RoleActor => "role_actor",
                BetaManagedAgentsBedrockMemoryActorType.IamUserActor => "iam_user_actor",
                BetaManagedAgentsBedrockMemoryActorType.RootUserActor => "root_user_actor",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
