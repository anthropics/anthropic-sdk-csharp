using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Workspaces.RateLimits;

[JsonConverter(typeof(JsonModelConverter<WorkspaceRateLimitValue, WorkspaceRateLimitValueFromRaw>))]
public sealed record class WorkspaceRateLimitValue : JsonModel
{
    /// <summary>
    /// The organization-level value for the same limiter type, for reference. `null`
    /// when the organization has no limit configured for this limiter type.
    /// </summary>
    public required long? OrgLimit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("org_limit");
        }
        init { this._rawData.Set("org_limit", value); }
    }

    /// <summary>
    /// Where `value` comes from. `organization` values are listed only when `include_inherited`
    /// is `true`, and then `value` equals `org_limit`.
    /// </summary>
    public required Source Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Source>("source");
        }
        init { this._rawData.Set("source", value); }
    }

    /// <summary>
    /// The limiter type (for example, `requests_per_minute` or `input_tokens_per_minute_cache_aware`).
    /// </summary>
    public required string Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The workspace's value for this limiter type: the workspace-level override
    /// when `source.type` is `workspace`, otherwise the organization's value.
    /// </summary>
    public required long Value
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("value");
        }
        init { this._rawData.Set("value", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.OrgLimit;
        this.Source.Validate();
        _ = this.Type;
        _ = this.Value;
    }

    public WorkspaceRateLimitValue() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WorkspaceRateLimitValue(WorkspaceRateLimitValue workspaceRateLimitValue)
        : base(workspaceRateLimitValue) { }
#pragma warning restore CS8618

    public WorkspaceRateLimitValue(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    WorkspaceRateLimitValue(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="WorkspaceRateLimitValueFromRaw.FromRawUnchecked"/>
    public static WorkspaceRateLimitValue FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class WorkspaceRateLimitValueFromRaw : IFromRawJson<WorkspaceRateLimitValue>
{
    /// <inheritdoc/>
    public WorkspaceRateLimitValue FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => WorkspaceRateLimitValue.FromRawUnchecked(rawData);
}

/// <summary>
/// Where `value` comes from. `organization` values are listed only when `include_inherited`
/// is `true`, and then `value` equals `org_limit`.
/// </summary>
[JsonConverter(typeof(SourceConverter))]
public record class Source : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, SourceType> Type
    {
        get
        {
            return this.Value switch
            {
                WorkspaceRateLimitWorkspaceSource _ => SourceType.Workspace,
                WorkspaceRateLimitOrganizationSource _ => SourceType.Organization,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, SourceType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public Source(WorkspaceRateLimitWorkspaceSource value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Source(WorkspaceRateLimitOrganizationSource value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Source(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WorkspaceRateLimitWorkspaceSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkspaceRateLimitWorkspace(out var value)) {
    ///     // `value` is of type `WorkspaceRateLimitWorkspaceSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkspaceRateLimitWorkspace(
        [NotNullWhen(true)] out WorkspaceRateLimitWorkspaceSource? value
    )
    {
        value = this.Value as WorkspaceRateLimitWorkspaceSource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WorkspaceRateLimitOrganizationSource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkspaceRateLimitOrganization(out var value)) {
    ///     // `value` is of type `WorkspaceRateLimitOrganizationSource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkspaceRateLimitOrganization(
        [NotNullWhen(true)] out WorkspaceRateLimitOrganizationSource? value
    )
    {
        value = this.Value as WorkspaceRateLimitOrganizationSource;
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
    ///     (WorkspaceRateLimitWorkspaceSource value) =&gt; {...},
    ///     (WorkspaceRateLimitOrganizationSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<WorkspaceRateLimitWorkspaceSource> workspaceRateLimitWorkspace,
        Action<WorkspaceRateLimitOrganizationSource> workspaceRateLimitOrganization
    )
    {
        switch (this.Value)
        {
            case WorkspaceRateLimitWorkspaceSource value:
                workspaceRateLimitWorkspace(value);
                break;
            case WorkspaceRateLimitOrganizationSource value:
                workspaceRateLimitOrganization(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Source");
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
    ///     (WorkspaceRateLimitWorkspaceSource value) =&gt; {...},
    ///     (WorkspaceRateLimitOrganizationSource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<WorkspaceRateLimitWorkspaceSource, T> workspaceRateLimitWorkspace,
        Func<WorkspaceRateLimitOrganizationSource, T> workspaceRateLimitOrganization
    )
    {
        return this.Value switch
        {
            WorkspaceRateLimitWorkspaceSource value => workspaceRateLimitWorkspace(value),
            WorkspaceRateLimitOrganizationSource value => workspaceRateLimitOrganization(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of Source"
            ),
        };
    }

    public static implicit operator Source(WorkspaceRateLimitWorkspaceSource value) => new(value);

    public static implicit operator Source(WorkspaceRateLimitOrganizationSource value) =>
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
            throw new AnthropicInvalidDataException("Data did not match any variant of Source");
        }
        this.Switch(
            (workspaceRateLimitWorkspace) => workspaceRateLimitWorkspace.Validate(),
            (workspaceRateLimitOrganization) => workspaceRateLimitOrganization.Validate()
        );
    }

    public virtual bool Equals(Source? other) =>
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
            WorkspaceRateLimitWorkspaceSource _ => 0,
            WorkspaceRateLimitOrganizationSource _ => 1,
            _ => -1,
        };
    }
}

sealed class SourceConverter : JsonConverter<Source>
{
    public override Source? Read(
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
            case "workspace":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<WorkspaceRateLimitWorkspaceSource>(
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
            case "organization":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<WorkspaceRateLimitOrganizationSource>(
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
                return new Source(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Source value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(SourceTypeConverter))]
public enum SourceType
{
    Workspace = 0,
    Organization = 1,
}

sealed class SourceTypeConverter : JsonConverter<SourceType>
{
    public override SourceType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "workspace" => SourceType.Workspace,
            "organization" => SourceType.Organization,
            _ => (SourceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SourceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SourceType.Workspace => "workspace",
                SourceType.Organization => "organization",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
