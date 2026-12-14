using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Organization.Plugins;

[JsonConverter(typeof(BetaPluginInstallationTargetConverter))]
public record class BetaPluginInstallationTarget : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaPluginInstallationTargetType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaPluginTargetOrganization _ => BetaPluginInstallationTargetType.Organization,
                BetaPluginTargetRbacGroup _ => BetaPluginInstallationTargetType.RbacGroup,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaPluginInstallationTargetType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaPluginInstallationTarget(
        BetaPluginTargetOrganization value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaPluginInstallationTarget(
        BetaPluginTargetRbacGroup value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaPluginInstallationTarget(JsonElement element)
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
    ///     (BetaPluginTargetRbacGroup value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaPluginTargetOrganization> targetOrganization,
        System::Action<BetaPluginTargetRbacGroup> targetRbacGroup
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
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaPluginInstallationTarget"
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
    ///     (BetaPluginTargetRbacGroup value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaPluginTargetOrganization, T> targetOrganization,
        System::Func<BetaPluginTargetRbacGroup, T> targetRbacGroup
    )
    {
        return this.Value switch
        {
            BetaPluginTargetOrganization value => targetOrganization(value),
            BetaPluginTargetRbacGroup value => targetRbacGroup(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaPluginInstallationTarget"
            ),
        };
    }

    public static implicit operator BetaPluginInstallationTarget(
        BetaPluginTargetOrganization value
    ) => new(value);

    public static implicit operator BetaPluginInstallationTarget(BetaPluginTargetRbacGroup value) =>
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
                "Data did not match any variant of BetaPluginInstallationTarget"
            );
        }
        this.Switch(
            (targetOrganization) => targetOrganization.Validate(),
            (targetRbacGroup) => targetRbacGroup.Validate()
        );
    }

    public virtual bool Equals(BetaPluginInstallationTarget? other) =>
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
            _ => -1,
        };
    }
}

sealed class BetaPluginInstallationTargetConverter : JsonConverter<BetaPluginInstallationTarget>
{
    public override BetaPluginInstallationTarget? Read(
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
            default:
            {
                return new BetaPluginInstallationTarget(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginInstallationTarget value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaPluginInstallationTargetTypeConverter))]
public enum BetaPluginInstallationTargetType
{
    Organization = 766532004,
    RbacGroup = 1176732690,
}

sealed class BetaPluginInstallationTargetTypeConverter
    : JsonConverter<BetaPluginInstallationTargetType>
{
    public override BetaPluginInstallationTargetType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "organization" => BetaPluginInstallationTargetType.Organization,
            "rbac_group" => BetaPluginInstallationTargetType.RbacGroup,
            _ => (BetaPluginInstallationTargetType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginInstallationTargetType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaPluginInstallationTargetType.Organization => "organization",
                BetaPluginInstallationTargetType.RbacGroup => "rbac_group",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
