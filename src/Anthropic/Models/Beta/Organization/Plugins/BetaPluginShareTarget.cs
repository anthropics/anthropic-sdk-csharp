using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Organization.Plugins;

[JsonConverter(typeof(BetaPluginShareTargetConverter))]
public record class BetaPluginShareTarget : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaPluginShareTargetType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaPluginTargetOrganization _ => BetaPluginShareTargetType.Organization,
                BetaPluginTargetRbacGroup _ => BetaPluginShareTargetType.RbacGroup,
                BetaPluginTargetOrganizationMember _ =>
                    BetaPluginShareTargetType.OrganizationMember,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaPluginShareTargetType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaPluginShareTarget(BetaPluginTargetOrganization value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaPluginShareTarget(BetaPluginTargetRbacGroup value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaPluginShareTarget(
        BetaPluginTargetOrganizationMember value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaPluginShareTarget(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaPluginTargetOrganization"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTargetOrganization(out var value)) {
    ///     // `value` is of type `BetaPluginTargetOrganization`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTargetOrganization(
        [NotNullWhen(true)] out BetaPluginTargetOrganization? value
    )
    {
        value = this.Value as BetaPluginTargetOrganization;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaPluginTargetRbacGroup"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTargetRbacGroup(out var value)) {
    ///     // `value` is of type `BetaPluginTargetRbacGroup`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTargetRbacGroup([NotNullWhen(true)] out BetaPluginTargetRbacGroup? value)
    {
        value = this.Value as BetaPluginTargetRbacGroup;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaPluginTargetOrganizationMember"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTargetOrganizationMember(out var value)) {
    ///     // `value` is of type `BetaPluginTargetOrganizationMember`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTargetOrganizationMember(
        [NotNullWhen(true)] out BetaPluginTargetOrganizationMember? value
    )
    {
        value = this.Value as BetaPluginTargetOrganizationMember;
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
    ///     (BetaPluginTargetOrganization value) =&gt; {...},
    ///     (BetaPluginTargetRbacGroup value) =&gt; {...},
    ///     (BetaPluginTargetOrganizationMember value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaPluginTargetOrganization> targetOrganization,
        System::Action<BetaPluginTargetRbacGroup> targetRbacGroup,
        System::Action<BetaPluginTargetOrganizationMember> targetOrganizationMember
    )
    {
        switch (this.Value)
        {
            case BetaPluginTargetOrganization value:
                targetOrganization(value);
                break;
            case BetaPluginTargetRbacGroup value:
                targetRbacGroup(value);
                break;
            case BetaPluginTargetOrganizationMember value:
                targetOrganizationMember(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaPluginShareTarget"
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
    ///     (BetaPluginTargetOrganization value) =&gt; {...},
    ///     (BetaPluginTargetRbacGroup value) =&gt; {...},
    ///     (BetaPluginTargetOrganizationMember value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaPluginTargetOrganization, T> targetOrganization,
        System::Func<BetaPluginTargetRbacGroup, T> targetRbacGroup,
        System::Func<BetaPluginTargetOrganizationMember, T> targetOrganizationMember
    )
    {
        return this.Value switch
        {
            BetaPluginTargetOrganization value => targetOrganization(value),
            BetaPluginTargetRbacGroup value => targetRbacGroup(value),
            BetaPluginTargetOrganizationMember value => targetOrganizationMember(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaPluginShareTarget"
            ),
        };
    }

    public static implicit operator BetaPluginShareTarget(BetaPluginTargetOrganization value) =>
        new(value);

    public static implicit operator BetaPluginShareTarget(BetaPluginTargetRbacGroup value) =>
        new(value);

    public static implicit operator BetaPluginShareTarget(
        BetaPluginTargetOrganizationMember value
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
                "Data did not match any variant of BetaPluginShareTarget"
            );
        }
        this.Switch(
            (targetOrganization) => targetOrganization.Validate(),
            (targetRbacGroup) => targetRbacGroup.Validate(),
            (targetOrganizationMember) => targetOrganizationMember.Validate()
        );
    }

    public virtual bool Equals(BetaPluginShareTarget? other) =>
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
            BetaPluginTargetOrganization _ => 0,
            BetaPluginTargetRbacGroup _ => 1,
            BetaPluginTargetOrganizationMember _ => 2,
            _ => -1,
        };
    }
}

sealed class BetaPluginShareTargetConverter : JsonConverter<BetaPluginShareTarget>
{
    public override BetaPluginShareTarget? Read(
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
                    var deserialized = JsonSerializer.Deserialize<BetaPluginTargetOrganization>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaPluginTargetRbacGroup>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaPluginTargetOrganizationMember>(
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
                return new BetaPluginShareTarget(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginShareTarget value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaPluginShareTargetTypeConverter))]
public enum BetaPluginShareTargetType
{
    Organization = 766532004,
    RbacGroup = 1176732690,
    OrganizationMember = 1211201538,
}

sealed class BetaPluginShareTargetTypeConverter : JsonConverter<BetaPluginShareTargetType>
{
    public override BetaPluginShareTargetType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "organization" => BetaPluginShareTargetType.Organization,
            "rbac_group" => BetaPluginShareTargetType.RbacGroup,
            "organization_member" => BetaPluginShareTargetType.OrganizationMember,
            _ => (BetaPluginShareTargetType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginShareTargetType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaPluginShareTargetType.Organization => "organization",
                BetaPluginShareTargetType.RbacGroup => "rbac_group",
                BetaPluginShareTargetType.OrganizationMember => "organization_member",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
