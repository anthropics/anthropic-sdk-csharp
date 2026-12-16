using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// Which of the organization's workspaces a telemetry destination covers.
///
/// <para>Several destinations can cover the same workspace. Each of them receives
/// the workspace's spans while it is enabled.</para>
///
/// <para>The workspace list of an `include` or `exclude` destination isn't part of
/// the destination object. List the destination's workspaces to read it. Add or
/// remove one workspace at a time, or replace the whole list with an update. A list
/// holds at most 1,000 workspaces.</para>
/// </summary>
[JsonConverter(typeof(TelemetryDestinationWorkspacesConverter))]
public record class TelemetryDestinationWorkspaces : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, TelemetryDestinationWorkspacesType> Type
    {
        get
        {
            return this.Value switch
            {
                TelemetryDestinationWorkspacesAll _ => TelemetryDestinationWorkspacesType.All,
                TelemetryDestinationWorkspacesInclude _ =>
                    TelemetryDestinationWorkspacesType.Include,
                TelemetryDestinationWorkspacesExclude _ =>
                    TelemetryDestinationWorkspacesType.Exclude,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, TelemetryDestinationWorkspacesType>
                >(this.Json, "type"),
            };
        }
    }

    public TelemetryDestinationWorkspaces(
        TelemetryDestinationWorkspacesAll value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationWorkspaces(
        TelemetryDestinationWorkspacesInclude value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationWorkspaces(
        TelemetryDestinationWorkspacesExclude value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationWorkspaces(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationWorkspacesAll"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAll(out var value)) {
    ///     // `value` is of type `TelemetryDestinationWorkspacesAll`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAll([NotNullWhen(true)] out TelemetryDestinationWorkspacesAll? value)
    {
        value = this.Value as TelemetryDestinationWorkspacesAll;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationWorkspacesInclude"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInclude(out var value)) {
    ///     // `value` is of type `TelemetryDestinationWorkspacesInclude`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInclude([NotNullWhen(true)] out TelemetryDestinationWorkspacesInclude? value)
    {
        value = this.Value as TelemetryDestinationWorkspacesInclude;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationWorkspacesExclude"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickExclude(out var value)) {
    ///     // `value` is of type `TelemetryDestinationWorkspacesExclude`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickExclude([NotNullWhen(true)] out TelemetryDestinationWorkspacesExclude? value)
    {
        value = this.Value as TelemetryDestinationWorkspacesExclude;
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
    ///     (TelemetryDestinationWorkspacesAll value) =&gt; {...},
    ///     (TelemetryDestinationWorkspacesInclude value) =&gt; {...},
    ///     (TelemetryDestinationWorkspacesExclude value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<TelemetryDestinationWorkspacesAll> all,
        Action<TelemetryDestinationWorkspacesInclude> include,
        Action<TelemetryDestinationWorkspacesExclude> exclude
    )
    {
        switch (this.Value)
        {
            case TelemetryDestinationWorkspacesAll value:
                all(value);
                break;
            case TelemetryDestinationWorkspacesInclude value:
                include(value);
                break;
            case TelemetryDestinationWorkspacesExclude value:
                exclude(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of TelemetryDestinationWorkspaces"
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
    ///     (TelemetryDestinationWorkspacesAll value) =&gt; {...},
    ///     (TelemetryDestinationWorkspacesInclude value) =&gt; {...},
    ///     (TelemetryDestinationWorkspacesExclude value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<TelemetryDestinationWorkspacesAll, T> all,
        Func<TelemetryDestinationWorkspacesInclude, T> include,
        Func<TelemetryDestinationWorkspacesExclude, T> exclude
    )
    {
        return this.Value switch
        {
            TelemetryDestinationWorkspacesAll value => all(value),
            TelemetryDestinationWorkspacesInclude value => include(value),
            TelemetryDestinationWorkspacesExclude value => exclude(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of TelemetryDestinationWorkspaces"
            ),
        };
    }

    public static implicit operator TelemetryDestinationWorkspaces(
        TelemetryDestinationWorkspacesAll value
    ) => new(value);

    public static implicit operator TelemetryDestinationWorkspaces(
        TelemetryDestinationWorkspacesInclude value
    ) => new(value);

    public static implicit operator TelemetryDestinationWorkspaces(
        TelemetryDestinationWorkspacesExclude value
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
                "Data did not match any variant of TelemetryDestinationWorkspaces"
            );
        }
        this.Switch(
            (all) => all.Validate(),
            (include) => include.Validate(),
            (exclude) => exclude.Validate()
        );
    }

    public virtual bool Equals(TelemetryDestinationWorkspaces? other) =>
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
            TelemetryDestinationWorkspacesAll _ => 0,
            TelemetryDestinationWorkspacesInclude _ => 1,
            TelemetryDestinationWorkspacesExclude _ => 2,
            _ => -1,
        };
    }
}

sealed class TelemetryDestinationWorkspacesConverter : JsonConverter<TelemetryDestinationWorkspaces>
{
    public override TelemetryDestinationWorkspaces? Read(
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
            case "all":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<TelemetryDestinationWorkspacesAll>(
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
            case "include":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<TelemetryDestinationWorkspacesInclude>(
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
            case "exclude":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<TelemetryDestinationWorkspacesExclude>(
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
                return new TelemetryDestinationWorkspaces(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        TelemetryDestinationWorkspaces value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(TelemetryDestinationWorkspacesTypeConverter))]
public enum TelemetryDestinationWorkspacesType
{
    All = 779855910,
    Include = 366304452,
    Exclude = 482698297,
}

sealed class TelemetryDestinationWorkspacesTypeConverter
    : JsonConverter<TelemetryDestinationWorkspacesType>
{
    public override TelemetryDestinationWorkspacesType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "all" => TelemetryDestinationWorkspacesType.All,
            "include" => TelemetryDestinationWorkspacesType.Include,
            "exclude" => TelemetryDestinationWorkspacesType.Exclude,
            _ => (TelemetryDestinationWorkspacesType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TelemetryDestinationWorkspacesType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TelemetryDestinationWorkspacesType.All => "all",
                TelemetryDestinationWorkspacesType.Include => "include",
                TelemetryDestinationWorkspacesType.Exclude => "exclude",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
