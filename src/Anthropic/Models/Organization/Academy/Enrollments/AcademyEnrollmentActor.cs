using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Academy.Enrollments;

[JsonConverter(typeof(AcademyEnrollmentActorConverter))]
public record class AcademyEnrollmentActor : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, AcademyEnrollmentActorType> Type
    {
        get
        {
            return this.Value switch
            {
                AcademyEnrollmentUserActor _ => AcademyEnrollmentActorType.UserActor,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, AcademyEnrollmentActorType>
                >(this.Json, "type"),
            };
        }
    }

    public AcademyEnrollmentActor(AcademyEnrollmentUserActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public AcademyEnrollmentActor(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AcademyEnrollmentUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUser(out var value)) {
    ///     // `value` is of type `AcademyEnrollmentUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUser([NotNullWhen(true)] out AcademyEnrollmentUserActor? value)
    {
        value = this.Value as AcademyEnrollmentUserActor;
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
    ///     (AcademyEnrollmentUserActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<AcademyEnrollmentUserActor> user)
    {
        switch (this.Value)
        {
            case AcademyEnrollmentUserActor value:
                user(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of AcademyEnrollmentActor"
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
    ///     (AcademyEnrollmentUserActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<AcademyEnrollmentUserActor, T> user)
    {
        return this.Value switch
        {
            AcademyEnrollmentUserActor value => user(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of AcademyEnrollmentActor"
            ),
        };
    }

    public static implicit operator AcademyEnrollmentActor(AcademyEnrollmentUserActor value) =>
        new(value);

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
                "Data did not match any variant of AcademyEnrollmentActor"
            );
        }
        this.Switch((user) => user.Validate());
    }

    public virtual bool Equals(AcademyEnrollmentActor? other) =>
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
            AcademyEnrollmentUserActor _ => 0,
            _ => -1,
        };
    }
}

sealed class AcademyEnrollmentActorConverter : JsonConverter<AcademyEnrollmentActor>
{
    public override AcademyEnrollmentActor? Read(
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
            case "user_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentUserActor>(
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
                return new AcademyEnrollmentActor(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        AcademyEnrollmentActor value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(AcademyEnrollmentActorTypeConverter))]
public enum AcademyEnrollmentActorType
{
    UserActor = 339255143,
}

sealed class AcademyEnrollmentActorTypeConverter : JsonConverter<AcademyEnrollmentActorType>
{
    public override AcademyEnrollmentActorType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user_actor" => AcademyEnrollmentActorType.UserActor,
            _ => (AcademyEnrollmentActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AcademyEnrollmentActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AcademyEnrollmentActorType.UserActor => "user_actor",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
