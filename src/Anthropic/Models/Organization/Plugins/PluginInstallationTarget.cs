using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(PluginInstallationTargetConverter))]
public record class PluginInstallationTarget : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, PluginInstallationTargetType> Type
    {
        get
        {
            return this.Value switch
            {
                PluginTargetOrganization _ => PluginInstallationTargetType.Organization,
                PluginTargetRbacGroup _ => PluginInstallationTargetType.RbacGroup,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, PluginInstallationTargetType>
                >(this.Json, "type"),
            };
        }
    }

    public PluginInstallationTarget(PluginTargetOrganization value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public PluginInstallationTarget(PluginTargetRbacGroup value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public PluginInstallationTarget(JsonElement element)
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
    ///     (PluginTargetRbacGroup value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<PluginTargetOrganization> targetOrganization,
        Action<PluginTargetRbacGroup> targetRbacGroup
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
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of PluginInstallationTarget"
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
    ///     (PluginTargetRbacGroup value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<PluginTargetOrganization, T> targetOrganization,
        Func<PluginTargetRbacGroup, T> targetRbacGroup
    )
    {
        return this.Value switch
        {
            PluginTargetOrganization value => targetOrganization(value),
            PluginTargetRbacGroup value => targetRbacGroup(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of PluginInstallationTarget"
            ),
        };
    }

    public static implicit operator PluginInstallationTarget(PluginTargetOrganization value) =>
        new(value);

    public static implicit operator PluginInstallationTarget(PluginTargetRbacGroup value) =>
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
                "Data did not match any variant of PluginInstallationTarget"
            );
        }
        this.Switch(
            (targetOrganization) => targetOrganization.Validate(),
            (targetRbacGroup) => targetRbacGroup.Validate()
        );
    }

    public virtual bool Equals(PluginInstallationTarget? other) =>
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
            _ => -1,
        };
    }
}

sealed class PluginInstallationTargetConverter : JsonConverter<PluginInstallationTarget>
{
    public override PluginInstallationTarget? Read(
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
            default:
            {
                return new PluginInstallationTarget(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginInstallationTarget value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(PluginInstallationTargetTypeConverter))]
public enum PluginInstallationTargetType
{
    Organization = 766532004,
    RbacGroup = 1176732690,
}

sealed class PluginInstallationTargetTypeConverter : JsonConverter<PluginInstallationTargetType>
{
    public override PluginInstallationTargetType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "organization" => PluginInstallationTargetType.Organization,
            "rbac_group" => PluginInstallationTargetType.RbacGroup,
            _ => (PluginInstallationTargetType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginInstallationTargetType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginInstallationTargetType.Organization => "organization",
                PluginInstallationTargetType.RbacGroup => "rbac_group",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
