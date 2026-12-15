using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Organization.Plugins;

[JsonConverter(typeof(BetaPluginActorConverter))]
public record class BetaPluginActor : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaPluginActorType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaPluginUserActor _ => BetaPluginActorType.UserActor,
                BetaPluginApiActor _ => BetaPluginActorType.ApiActor,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaPluginActorType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaPluginActor(BetaPluginUserActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaPluginActor(BetaPluginApiActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaPluginActor(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaPluginUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUser(out var value)) {
    ///     // `value` is of type `BetaPluginUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUser([NotNullWhen(true)] out BetaPluginUserActor? value)
    {
        value = this.Value as BetaPluginUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaPluginApiActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickApi(out var value)) {
    ///     // `value` is of type `BetaPluginApiActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickApi([NotNullWhen(true)] out BetaPluginApiActor? value)
    {
        value = this.Value as BetaPluginApiActor;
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
    ///     (BetaPluginUserActor value) =&gt; {...},
    ///     (BetaPluginApiActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaPluginUserActor> user,
        System::Action<BetaPluginApiActor> api
    )
    {
        switch (this.Value)
        {
            case BetaPluginUserActor value:
                user(value);
                break;
            case BetaPluginApiActor value:
                api(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaPluginActor"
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
    ///     (BetaPluginUserActor value) =&gt; {...},
    ///     (BetaPluginApiActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaPluginUserActor, T> user,
        System::Func<BetaPluginApiActor, T> api
    )
    {
        return this.Value switch
        {
            BetaPluginUserActor value => user(value),
            BetaPluginApiActor value => api(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaPluginActor"
            ),
        };
    }

    public static implicit operator BetaPluginActor(BetaPluginUserActor value) => new(value);

    public static implicit operator BetaPluginActor(BetaPluginApiActor value) => new(value);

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
                "Data did not match any variant of BetaPluginActor"
            );
        }
        this.Switch((user) => user.Validate(), (api) => api.Validate());
    }

    public virtual bool Equals(BetaPluginActor? other) =>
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
            BetaPluginUserActor _ => 0,
            BetaPluginApiActor _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaPluginActorConverter : JsonConverter<BetaPluginActor>
{
    public override BetaPluginActor? Read(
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
            case "user_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaPluginUserActor>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaPluginApiActor>(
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
                return new BetaPluginActor(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginActor value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaPluginActorTypeConverter))]
public enum BetaPluginActorType
{
    UserActor = 339255143,
    ApiActor = 42160694,
}

sealed class BetaPluginActorTypeConverter : JsonConverter<BetaPluginActorType>
{
    public override BetaPluginActorType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user_actor" => BetaPluginActorType.UserActor,
            "api_actor" => BetaPluginActorType.ApiActor,
            _ => (BetaPluginActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaPluginActorType.UserActor => "user_actor",
                BetaPluginActorType.ApiActor => "api_actor",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
