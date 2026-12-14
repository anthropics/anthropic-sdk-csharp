using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(PluginShareTargetConverter))]
public record class PluginShareTarget : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, PluginShareTargetType> Type
    {
        get
        {
            return this.Value switch
            {
                PluginTargetOrganization _ => PluginShareTargetType.Organization,
                PluginTargetRbacGroup _ => PluginShareTargetType.RbacGroup,
                PluginTargetOrganizationMember _ => PluginShareTargetType.OrganizationMember,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, PluginShareTargetType>
                >(this.Json, "type"),
            };
        }
    }

    public PluginShareTarget(PluginTargetOrganization value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public PluginShareTarget(PluginTargetRbacGroup value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public PluginShareTarget(PluginTargetOrganizationMember value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public PluginShareTarget(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PluginTargetOrganization"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTargetOrganization(out var value)) {
    ///     // `value` is of type `PluginTargetOrganization`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTargetOrganization([NotNullWhen(true)] out PluginTargetOrganization? value)
    {
        value = this.Value as PluginTargetOrganization;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PluginTargetRbacGroup"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTargetRbacGroup(out var value)) {
    ///     // `value` is of type `PluginTargetRbacGroup`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTargetRbacGroup([NotNullWhen(true)] out PluginTargetRbacGroup? value)
    {
        value = this.Value as PluginTargetRbacGroup;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PluginTargetOrganizationMember"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTargetOrganizationMember(out var value)) {
    ///     // `value` is of type `PluginTargetOrganizationMember`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTargetOrganizationMember(
        [NotNullWhen(true)] out PluginTargetOrganizationMember? value
    )
    {
        value = this.Value as PluginTargetOrganizationMember;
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
    ///     (PluginTargetOrganization value) =&gt; {...},
    ///     (PluginTargetRbacGroup value) =&gt; {...},
    ///     (PluginTargetOrganizationMember value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<PluginTargetOrganization> targetOrganization,
        Action<PluginTargetRbacGroup> targetRbacGroup,
        Action<PluginTargetOrganizationMember> targetOrganizationMember
    )
    {
        switch (this.Value)
        {
            case PluginTargetOrganization value:
                targetOrganization(value);
                break;
            case PluginTargetRbacGroup value:
                targetRbacGroup(value);
                break;
            case PluginTargetOrganizationMember value:
                targetOrganizationMember(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of PluginShareTarget"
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
    ///     (PluginTargetOrganization value) =&gt; {...},
    ///     (PluginTargetRbacGroup value) =&gt; {...},
    ///     (PluginTargetOrganizationMember value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<PluginTargetOrganization, T> targetOrganization,
        Func<PluginTargetRbacGroup, T> targetRbacGroup,
        Func<PluginTargetOrganizationMember, T> targetOrganizationMember
    )
    {
        return this.Value switch
        {
            PluginTargetOrganization value => targetOrganization(value),
            PluginTargetRbacGroup value => targetRbacGroup(value),
            PluginTargetOrganizationMember value => targetOrganizationMember(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of PluginShareTarget"
            ),
        };
    }

    public static implicit operator PluginShareTarget(PluginTargetOrganization value) => new(value);

    public static implicit operator PluginShareTarget(PluginTargetRbacGroup value) => new(value);

    public static implicit operator PluginShareTarget(PluginTargetOrganizationMember value) =>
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
                "Data did not match any variant of PluginShareTarget"
            );
        }
        this.Switch(
            (targetOrganization) => targetOrganization.Validate(),
            (targetRbacGroup) => targetRbacGroup.Validate(),
            (targetOrganizationMember) => targetOrganizationMember.Validate()
        );
    }

    public virtual bool Equals(PluginShareTarget? other) =>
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
            PluginTargetOrganization _ => 0,
            PluginTargetRbacGroup _ => 1,
            PluginTargetOrganizationMember _ => 2,
            _ => -1,
        };
    }
}

sealed class PluginShareTargetConverter : JsonConverter<PluginShareTarget>
{
    public override PluginShareTarget? Read(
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
                    var deserialized = JsonSerializer.Deserialize<PluginTargetOrganization>(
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
            case "rbac_group":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PluginTargetRbacGroup>(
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
            case "organization_member":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PluginTargetOrganizationMember>(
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
                return new PluginShareTarget(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginShareTarget value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(PluginShareTargetTypeConverter))]
public enum PluginShareTargetType
{
    Organization = 766532004,
    RbacGroup = 1176732690,
    OrganizationMember = 1211201538,
}

sealed class PluginShareTargetTypeConverter : JsonConverter<PluginShareTargetType>
{
    public override PluginShareTargetType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "organization" => PluginShareTargetType.Organization,
            "rbac_group" => PluginShareTargetType.RbacGroup,
            "organization_member" => PluginShareTargetType.OrganizationMember,
            _ => (PluginShareTargetType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginShareTargetType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginShareTargetType.Organization => "organization",
                PluginShareTargetType.RbacGroup => "rbac_group",
                PluginShareTargetType.OrganizationMember => "organization_member",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
