using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests;

[JsonConverter(typeof(BetaConnectorRequestResolvedByConverter))]
public record class BetaConnectorRequestResolvedBy : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaConnectorRequestResolvedByType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaConnectorUserActor _ => BetaConnectorRequestResolvedByType.UserActor,
                BetaConnectorApiActor _ => BetaConnectorRequestResolvedByType.ApiActor,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaConnectorRequestResolvedByType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaConnectorRequestResolvedBy(BetaConnectorUserActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaConnectorRequestResolvedBy(BetaConnectorApiActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaConnectorRequestResolvedBy(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserActor(out var value)) {
    ///     // `value` is of type `BetaConnectorUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserActor([NotNullWhen(true)] out BetaConnectorUserActor? value)
    {
        value = this.Value as BetaConnectorUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorApiActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickApiActor(out var value)) {
    ///     // `value` is of type `BetaConnectorApiActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickApiActor([NotNullWhen(true)] out BetaConnectorApiActor? value)
    {
        value = this.Value as BetaConnectorApiActor;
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
    ///     (BetaConnectorUserActor value) =&gt; {...},
    ///     (BetaConnectorApiActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaConnectorUserActor> userActor,
        Action<BetaConnectorApiActor> apiActor
    )
    {
        switch (this.Value)
        {
            case BetaConnectorUserActor value:
                userActor(value);
                break;
            case BetaConnectorApiActor value:
                apiActor(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaConnectorRequestResolvedBy"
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
    ///     (BetaConnectorUserActor value) =&gt; {...},
    ///     (BetaConnectorApiActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaConnectorUserActor, T> userActor,
        Func<BetaConnectorApiActor, T> apiActor
    )
    {
        return this.Value switch
        {
            BetaConnectorUserActor value => userActor(value),
            BetaConnectorApiActor value => apiActor(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaConnectorRequestResolvedBy"
            ),
        };
    }

    public static implicit operator BetaConnectorRequestResolvedBy(BetaConnectorUserActor value) =>
        new(value);

    public static implicit operator BetaConnectorRequestResolvedBy(BetaConnectorApiActor value) =>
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
                "Data did not match any variant of BetaConnectorRequestResolvedBy"
            );
        }
        this.Switch((userActor) => userActor.Validate(), (apiActor) => apiActor.Validate());
    }

    public virtual bool Equals(BetaConnectorRequestResolvedBy? other) =>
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
            BetaConnectorUserActor _ => 0,
            BetaConnectorApiActor _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaConnectorRequestResolvedByConverter : JsonConverter<BetaConnectorRequestResolvedBy>
{
    public override BetaConnectorRequestResolvedBy? Read(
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
                    var deserialized = JsonSerializer.Deserialize<BetaConnectorUserActor>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaConnectorApiActor>(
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
                return new BetaConnectorRequestResolvedBy(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaConnectorRequestResolvedBy value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaConnectorRequestResolvedByTypeConverter))]
public enum BetaConnectorRequestResolvedByType
{
    UserActor = 339255143,
    ApiActor = 42160694,
}

sealed class BetaConnectorRequestResolvedByTypeConverter
    : JsonConverter<BetaConnectorRequestResolvedByType>
{
    public override BetaConnectorRequestResolvedByType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user_actor" => BetaConnectorRequestResolvedByType.UserActor,
            "api_actor" => BetaConnectorRequestResolvedByType.ApiActor,
            _ => (BetaConnectorRequestResolvedByType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaConnectorRequestResolvedByType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaConnectorRequestResolvedByType.UserActor => "user_actor",
                BetaConnectorRequestResolvedByType.ApiActor => "api_actor",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
