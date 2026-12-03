using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.ComplianceSettings;

[JsonConverter(typeof(ComplianceSettingsStateConverter))]
public record class ComplianceSettingsState : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, ComplianceSettingsStateType> Type
    {
        get
        {
            return this.Value switch
            {
                ComplianceSettingsStateEnabled _ => ComplianceSettingsStateType.Enabled,
                ComplianceSettingsStateDisabled _ => ComplianceSettingsStateType.Disabled,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, ComplianceSettingsStateType>
                >(this.Json, "type"),
            };
        }
    }

    public ComplianceSettingsState(
        ComplianceSettingsStateEnabled value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ComplianceSettingsState(
        ComplianceSettingsStateDisabled value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ComplianceSettingsState(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ComplianceSettingsStateEnabled"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnabled(out var value)) {
    ///     // `value` is of type `ComplianceSettingsStateEnabled`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnabled([NotNullWhen(true)] out ComplianceSettingsStateEnabled? value)
    {
        value = this.Value as ComplianceSettingsStateEnabled;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ComplianceSettingsStateDisabled"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisabled(out var value)) {
    ///     // `value` is of type `ComplianceSettingsStateDisabled`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisabled([NotNullWhen(true)] out ComplianceSettingsStateDisabled? value)
    {
        value = this.Value as ComplianceSettingsStateDisabled;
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
    ///     (ComplianceSettingsStateEnabled value) =&gt; {...},
    ///     (ComplianceSettingsStateDisabled value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<ComplianceSettingsStateEnabled> enabled,
        Action<ComplianceSettingsStateDisabled> disabled
    )
    {
        switch (this.Value)
        {
            case ComplianceSettingsStateEnabled value:
                enabled(value);
                break;
            case ComplianceSettingsStateDisabled value:
                disabled(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of ComplianceSettingsState"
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
    ///     (ComplianceSettingsStateEnabled value) =&gt; {...},
    ///     (ComplianceSettingsStateDisabled value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<ComplianceSettingsStateEnabled, T> enabled,
        Func<ComplianceSettingsStateDisabled, T> disabled
    )
    {
        return this.Value switch
        {
            ComplianceSettingsStateEnabled value => enabled(value),
            ComplianceSettingsStateDisabled value => disabled(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of ComplianceSettingsState"
            ),
        };
    }

    public static implicit operator ComplianceSettingsState(ComplianceSettingsStateEnabled value) =>
        new(value);

    public static implicit operator ComplianceSettingsState(
        ComplianceSettingsStateDisabled value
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
                "Data did not match any variant of ComplianceSettingsState"
            );
        }
        this.Switch((enabled) => enabled.Validate(), (disabled) => disabled.Validate());
    }

    public virtual bool Equals(ComplianceSettingsState? other) =>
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
            ComplianceSettingsStateEnabled _ => 0,
            ComplianceSettingsStateDisabled _ => 1,
            _ => -1,
        };
    }
}

sealed class ComplianceSettingsStateConverter : JsonConverter<ComplianceSettingsState>
{
    public override ComplianceSettingsState? Read(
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
            case "enabled":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ComplianceSettingsStateEnabled>(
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
            case "disabled":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ComplianceSettingsStateDisabled>(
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
                return new ComplianceSettingsState(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        ComplianceSettingsState value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(ComplianceSettingsStateTypeConverter))]
public enum ComplianceSettingsStateType
{
    Enabled = 0,
    Disabled = 1,
}

sealed class ComplianceSettingsStateTypeConverter : JsonConverter<ComplianceSettingsStateType>
{
    public override ComplianceSettingsStateType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enabled" => ComplianceSettingsStateType.Enabled,
            "disabled" => ComplianceSettingsStateType.Disabled,
            _ => (ComplianceSettingsStateType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ComplianceSettingsStateType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ComplianceSettingsStateType.Enabled => "enabled",
                ComplianceSettingsStateType.Disabled => "disabled",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
