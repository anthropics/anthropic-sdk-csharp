using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Organization.Plugins;

[JsonConverter(typeof(BetaPluginOwnerConverter))]
public record class BetaPluginOwner : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaPluginOwnerTypeValue> Type
    {
        get
        {
            return this.Value switch
            {
                BetaPluginOwnerOrganization _ => BetaPluginOwnerTypeValue.Organization,
                BetaPluginOwnerUser _ => BetaPluginOwnerTypeValue.User,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaPluginOwnerTypeValue>
                >(this.Json, "type"),
            };
        }
    }

    public BetaPluginOwner(BetaPluginOwnerOrganization value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaPluginOwner(BetaPluginOwnerUser value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaPluginOwner(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaPluginOwnerOrganization"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOrganization(out var value)) {
    ///     // `value` is of type `BetaPluginOwnerOrganization`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOrganization([NotNullWhen(true)] out BetaPluginOwnerOrganization? value)
    {
        value = this.Value as BetaPluginOwnerOrganization;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaPluginOwnerUser"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUser(out var value)) {
    ///     // `value` is of type `BetaPluginOwnerUser`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUser([NotNullWhen(true)] out BetaPluginOwnerUser? value)
    {
        value = this.Value as BetaPluginOwnerUser;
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
    ///     (BetaPluginOwnerOrganization value) =&gt; {...},
    ///     (BetaPluginOwnerUser value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaPluginOwnerOrganization> organization,
        System::Action<BetaPluginOwnerUser> user
    )
    {
        switch (this.Value)
        {
            case BetaPluginOwnerOrganization value:
                organization(value);
                break;
            case BetaPluginOwnerUser value:
                user(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaPluginOwner"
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
    ///     (BetaPluginOwnerOrganization value) =&gt; {...},
    ///     (BetaPluginOwnerUser value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaPluginOwnerOrganization, T> organization,
        System::Func<BetaPluginOwnerUser, T> user
    )
    {
        return this.Value switch
        {
            BetaPluginOwnerOrganization value => organization(value),
            BetaPluginOwnerUser value => user(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaPluginOwner"
            ),
        };
    }

    public static implicit operator BetaPluginOwner(BetaPluginOwnerOrganization value) =>
        new(value);

    public static implicit operator BetaPluginOwner(BetaPluginOwnerUser value) => new(value);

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
                "Data did not match any variant of BetaPluginOwner"
            );
        }
        this.Switch((organization) => organization.Validate(), (user) => user.Validate());
    }

    public virtual bool Equals(BetaPluginOwner? other) =>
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
            BetaPluginOwnerOrganization _ => 0,
            BetaPluginOwnerUser _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaPluginOwnerConverter : JsonConverter<BetaPluginOwner>
{
    public override BetaPluginOwner? Read(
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
            case "organization":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaPluginOwnerOrganization>(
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
            case "user":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaPluginOwnerUser>(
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
                return new BetaPluginOwner(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginOwner value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaPluginOwnerTypeValueConverter))]
public enum BetaPluginOwnerTypeValue
{
    Organization = 766532004,
    User = 415787312,
}

sealed class BetaPluginOwnerTypeValueConverter : JsonConverter<BetaPluginOwnerTypeValue>
{
    public override BetaPluginOwnerTypeValue Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "organization" => BetaPluginOwnerTypeValue.Organization,
            "user" => BetaPluginOwnerTypeValue.User,
            _ => (BetaPluginOwnerTypeValue)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginOwnerTypeValue value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaPluginOwnerTypeValue.Organization => "organization",
                BetaPluginOwnerTypeValue.User => "user",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
