using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(PluginOwnerConverter))]
public record class PluginOwner : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, PluginOwnerTypeValue> Type
    {
        get
        {
            return this.Value switch
            {
                PluginOwnerOrganization _ => PluginOwnerTypeValue.Organization,
                PluginOwnerUser _ => PluginOwnerTypeValue.User,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, PluginOwnerTypeValue>
                >(this.Json, "type"),
            };
        }
    }

    public PluginOwner(PluginOwnerOrganization value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public PluginOwner(PluginOwnerUser value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public PluginOwner(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PluginOwnerOrganization"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOrganization(out var value)) {
    ///     // `value` is of type `PluginOwnerOrganization`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOrganization([NotNullWhen(true)] out PluginOwnerOrganization? value)
    {
        value = this.Value as PluginOwnerOrganization;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PluginOwnerUser"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUser(out var value)) {
    ///     // `value` is of type `PluginOwnerUser`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUser([NotNullWhen(true)] out PluginOwnerUser? value)
    {
        value = this.Value as PluginOwnerUser;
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
    ///     (PluginOwnerOrganization value) =&gt; {...},
    ///     (PluginOwnerUser value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<PluginOwnerOrganization> organization, Action<PluginOwnerUser> user)
    {
        switch (this.Value)
        {
            case PluginOwnerOrganization value:
                organization(value);
                break;
            case PluginOwnerUser value:
                user(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of PluginOwner"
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
    ///     (PluginOwnerOrganization value) =&gt; {...},
    ///     (PluginOwnerUser value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<PluginOwnerOrganization, T> organization, Func<PluginOwnerUser, T> user)
    {
        return this.Value switch
        {
            PluginOwnerOrganization value => organization(value),
            PluginOwnerUser value => user(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of PluginOwner"
            ),
        };
    }

    public static implicit operator PluginOwner(PluginOwnerOrganization value) => new(value);

    public static implicit operator PluginOwner(PluginOwnerUser value) => new(value);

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
                "Data did not match any variant of PluginOwner"
            );
        }
        this.Switch((organization) => organization.Validate(), (user) => user.Validate());
    }

    public virtual bool Equals(PluginOwner? other) =>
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
            PluginOwnerOrganization _ => 0,
            PluginOwnerUser _ => 1,
            _ => -1,
        };
    }
}

sealed class PluginOwnerConverter : JsonConverter<PluginOwner>
{
    public override PluginOwner? Read(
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
            case "organization":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PluginOwnerOrganization>(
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
                    var deserialized = JsonSerializer.Deserialize<PluginOwnerUser>(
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
                return new PluginOwner(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginOwner value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(PluginOwnerTypeValueConverter))]
public enum PluginOwnerTypeValue
{
    Organization = 766532004,
    User = 415787312,
}

sealed class PluginOwnerTypeValueConverter : JsonConverter<PluginOwnerTypeValue>
{
    public override PluginOwnerTypeValue Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "organization" => PluginOwnerTypeValue.Organization,
            "user" => PluginOwnerTypeValue.User,
            _ => (PluginOwnerTypeValue)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginOwnerTypeValue value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginOwnerTypeValue.Organization => "organization",
                PluginOwnerTypeValue.User => "user",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
