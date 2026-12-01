using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.MemoryStores.MemoryVersions;

/// <summary>
/// Identifies who performed an operation. Recorded when the operation happens and
/// not updated afterwards, so the ID may refer to a user, service account, API key,
/// or session that has since been deleted.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsActorConverter))]
public record class BetaManagedAgentsActor : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsActorType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsSessionActor _ => BetaManagedAgentsActorType.SessionActor,
                BetaManagedAgentsApiActor _ => BetaManagedAgentsActorType.ApiActor,
                BetaManagedAgentsUserActor _ => BetaManagedAgentsActorType.UserActor,
                BetaManagedAgentsServiceAccountActor _ =>
                    BetaManagedAgentsActorType.ServiceAccountActor,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsActorType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsActor(BetaManagedAgentsSessionActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsActor(BetaManagedAgentsApiActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsActor(BetaManagedAgentsUserActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsActor(
        BetaManagedAgentsServiceAccountActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsActor(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSession(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSession([NotNullWhen(true)] out BetaManagedAgentsSessionActor? value)
    {
        value = this.Value as BetaManagedAgentsSessionActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsApiActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickApi(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsApiActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickApi([NotNullWhen(true)] out BetaManagedAgentsApiActor? value)
    {
        value = this.Value as BetaManagedAgentsApiActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUser(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUser([NotNullWhen(true)] out BetaManagedAgentsUserActor? value)
    {
        value = this.Value as BetaManagedAgentsUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsServiceAccountActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickServiceAccount(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsServiceAccountActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickServiceAccount(
        [NotNullWhen(true)] out BetaManagedAgentsServiceAccountActor? value
    )
    {
        value = this.Value as BetaManagedAgentsServiceAccountActor;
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
    ///     (BetaManagedAgentsSessionActor value) =&gt; {...},
    ///     (BetaManagedAgentsApiActor value) =&gt; {...},
    ///     (BetaManagedAgentsUserActor value) =&gt; {...},
    ///     (BetaManagedAgentsServiceAccountActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsSessionActor> session,
        Action<BetaManagedAgentsApiActor> api,
        Action<BetaManagedAgentsUserActor> user,
        Action<BetaManagedAgentsServiceAccountActor> serviceAccount
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsSessionActor value:
                session(value);
                break;
            case BetaManagedAgentsApiActor value:
                api(value);
                break;
            case BetaManagedAgentsUserActor value:
                user(value);
                break;
            case BetaManagedAgentsServiceAccountActor value:
                serviceAccount(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsActor"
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
    ///     (BetaManagedAgentsSessionActor value) =&gt; {...},
    ///     (BetaManagedAgentsApiActor value) =&gt; {...},
    ///     (BetaManagedAgentsUserActor value) =&gt; {...},
    ///     (BetaManagedAgentsServiceAccountActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsSessionActor, T> session,
        Func<BetaManagedAgentsApiActor, T> api,
        Func<BetaManagedAgentsUserActor, T> user,
        Func<BetaManagedAgentsServiceAccountActor, T> serviceAccount
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsSessionActor value => session(value),
            BetaManagedAgentsApiActor value => api(value),
            BetaManagedAgentsUserActor value => user(value),
            BetaManagedAgentsServiceAccountActor value => serviceAccount(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsActor"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsActor(BetaManagedAgentsSessionActor value) =>
        new(value);

    public static implicit operator BetaManagedAgentsActor(BetaManagedAgentsApiActor value) =>
        new(value);

    public static implicit operator BetaManagedAgentsActor(BetaManagedAgentsUserActor value) =>
        new(value);

    public static implicit operator BetaManagedAgentsActor(
        BetaManagedAgentsServiceAccountActor value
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
                "Data did not match any variant of BetaManagedAgentsActor"
            );
        }
        this.Switch(
            (session) => session.Validate(),
            (api) => api.Validate(),
            (user) => user.Validate(),
            (serviceAccount) => serviceAccount.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsActor? other) =>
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
            BetaManagedAgentsSessionActor _ => 0,
            BetaManagedAgentsApiActor _ => 1,
            BetaManagedAgentsUserActor _ => 2,
            BetaManagedAgentsServiceAccountActor _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsActorConverter : JsonConverter<BetaManagedAgentsActor>
{
    public override BetaManagedAgentsActor? Read(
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
            case "session_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSessionActor>(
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
            case "api_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsApiActor>(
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
            case "user_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsUserActor>(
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
            case "service_account_actor":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsServiceAccountActor>(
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
                return new BetaManagedAgentsActor(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsActor value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsActorTypeConverter))]
public enum BetaManagedAgentsActorType
{
    SessionActor = 0,
    ApiActor = 1,
    UserActor = 2,
    ServiceAccountActor = 3,
}

sealed class BetaManagedAgentsActorTypeConverter : JsonConverter<BetaManagedAgentsActorType>
{
    public override BetaManagedAgentsActorType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "session_actor" => BetaManagedAgentsActorType.SessionActor,
            "api_actor" => BetaManagedAgentsActorType.ApiActor,
            "user_actor" => BetaManagedAgentsActorType.UserActor,
            "service_account_actor" => BetaManagedAgentsActorType.ServiceAccountActor,
            _ => (BetaManagedAgentsActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsActorType.SessionActor => "session_actor",
                BetaManagedAgentsActorType.ApiActor => "api_actor",
                BetaManagedAgentsActorType.UserActor => "user_actor",
                BetaManagedAgentsActorType.ServiceAccountActor => "service_account_actor",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
