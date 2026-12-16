using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// Which of the organization's workspaces a telemetry destination covers, as a create
/// or update request sets it.
/// </summary>
[JsonConverter(typeof(TelemetryDestinationWorkspacesParamsConverter))]
public record class TelemetryDestinationWorkspacesParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, TelemetryDestinationWorkspacesParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                TelemetryDestinationWorkspacesAllParams _ =>
                    TelemetryDestinationWorkspacesParamsType.All,
                TelemetryDestinationWorkspacesIncludeParams _ =>
                    TelemetryDestinationWorkspacesParamsType.Include,
                TelemetryDestinationWorkspacesExcludeParams _ =>
                    TelemetryDestinationWorkspacesParamsType.Exclude,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, TelemetryDestinationWorkspacesParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public IReadOnlyList<string>? WorkspaceIds
    {
        get
        {
            return this.Value switch
            {
                TelemetryDestinationWorkspacesAllParams _ => null,
                TelemetryDestinationWorkspacesIncludeParams x => x.WorkspaceIds,
                TelemetryDestinationWorkspacesExcludeParams x => x.WorkspaceIds,
                _ => WrappedJsonSerializer.GetNullableClassProperty<IReadOnlyList<string>>(
                    this.Json,
                    "workspace_ids"
                ),
            };
        }
    }

    public TelemetryDestinationWorkspacesParams(
        TelemetryDestinationWorkspacesAllParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationWorkspacesParams(
        TelemetryDestinationWorkspacesIncludeParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationWorkspacesParams(
        TelemetryDestinationWorkspacesExcludeParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TelemetryDestinationWorkspacesParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationWorkspacesAllParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAll(out var value)) {
    ///     // `value` is of type `TelemetryDestinationWorkspacesAllParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAll([NotNullWhen(true)] out TelemetryDestinationWorkspacesAllParams? value)
    {
        value = this.Value as TelemetryDestinationWorkspacesAllParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationWorkspacesIncludeParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInclude(out var value)) {
    ///     // `value` is of type `TelemetryDestinationWorkspacesIncludeParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInclude(
        [NotNullWhen(true)] out TelemetryDestinationWorkspacesIncludeParams? value
    )
    {
        value = this.Value as TelemetryDestinationWorkspacesIncludeParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TelemetryDestinationWorkspacesExcludeParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickExclude(out var value)) {
    ///     // `value` is of type `TelemetryDestinationWorkspacesExcludeParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickExclude(
        [NotNullWhen(true)] out TelemetryDestinationWorkspacesExcludeParams? value
    )
    {
        value = this.Value as TelemetryDestinationWorkspacesExcludeParams;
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
    ///     (TelemetryDestinationWorkspacesAllParams value) =&gt; {...},
    ///     (TelemetryDestinationWorkspacesIncludeParams value) =&gt; {...},
    ///     (TelemetryDestinationWorkspacesExcludeParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<TelemetryDestinationWorkspacesAllParams> all,
        Action<TelemetryDestinationWorkspacesIncludeParams> include,
        Action<TelemetryDestinationWorkspacesExcludeParams> exclude
    )
    {
        switch (this.Value)
        {
            case TelemetryDestinationWorkspacesAllParams value:
                all(value);
                break;
            case TelemetryDestinationWorkspacesIncludeParams value:
                include(value);
                break;
            case TelemetryDestinationWorkspacesExcludeParams value:
                exclude(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of TelemetryDestinationWorkspacesParams"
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
    ///     (TelemetryDestinationWorkspacesAllParams value) =&gt; {...},
    ///     (TelemetryDestinationWorkspacesIncludeParams value) =&gt; {...},
    ///     (TelemetryDestinationWorkspacesExcludeParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<TelemetryDestinationWorkspacesAllParams, T> all,
        Func<TelemetryDestinationWorkspacesIncludeParams, T> include,
        Func<TelemetryDestinationWorkspacesExcludeParams, T> exclude
    )
    {
        return this.Value switch
        {
            TelemetryDestinationWorkspacesAllParams value => all(value),
            TelemetryDestinationWorkspacesIncludeParams value => include(value),
            TelemetryDestinationWorkspacesExcludeParams value => exclude(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of TelemetryDestinationWorkspacesParams"
            ),
        };
    }

    public static implicit operator TelemetryDestinationWorkspacesParams(
        TelemetryDestinationWorkspacesAllParams value
    ) => new(value);

    public static implicit operator TelemetryDestinationWorkspacesParams(
        TelemetryDestinationWorkspacesIncludeParams value
    ) => new(value);

    public static implicit operator TelemetryDestinationWorkspacesParams(
        TelemetryDestinationWorkspacesExcludeParams value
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
                "Data did not match any variant of TelemetryDestinationWorkspacesParams"
            );
        }
        this.Switch(
            (all) => all.Validate(),
            (include) => include.Validate(),
            (exclude) => exclude.Validate()
        );
    }

    public virtual bool Equals(TelemetryDestinationWorkspacesParams? other) =>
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
            TelemetryDestinationWorkspacesAllParams _ => 0,
            TelemetryDestinationWorkspacesIncludeParams _ => 1,
            TelemetryDestinationWorkspacesExcludeParams _ => 2,
            _ => -1,
        };
    }
}

sealed class TelemetryDestinationWorkspacesParamsConverter
    : JsonConverter<TelemetryDestinationWorkspacesParams>
{
    public override TelemetryDestinationWorkspacesParams? Read(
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
                        JsonSerializer.Deserialize<TelemetryDestinationWorkspacesAllParams>(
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
                        JsonSerializer.Deserialize<TelemetryDestinationWorkspacesIncludeParams>(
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
                        JsonSerializer.Deserialize<TelemetryDestinationWorkspacesExcludeParams>(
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
                return new TelemetryDestinationWorkspacesParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        TelemetryDestinationWorkspacesParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(TelemetryDestinationWorkspacesParamsTypeConverter))]
public enum TelemetryDestinationWorkspacesParamsType
{
    All = 779855910,
    Include = 366304452,
    Exclude = 482698297,
}

sealed class TelemetryDestinationWorkspacesParamsTypeConverter
    : JsonConverter<TelemetryDestinationWorkspacesParamsType>
{
    public override TelemetryDestinationWorkspacesParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "all" => TelemetryDestinationWorkspacesParamsType.All,
            "include" => TelemetryDestinationWorkspacesParamsType.Include,
            "exclude" => TelemetryDestinationWorkspacesParamsType.Exclude,
            _ => (TelemetryDestinationWorkspacesParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TelemetryDestinationWorkspacesParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TelemetryDestinationWorkspacesParamsType.All => "all",
                TelemetryDestinationWorkspacesParamsType.Include => "include",
                TelemetryDestinationWorkspacesParamsType.Exclude => "exclude",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
