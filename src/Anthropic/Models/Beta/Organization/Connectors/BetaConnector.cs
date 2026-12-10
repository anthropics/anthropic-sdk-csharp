using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// A remote MCP server the organization has added. `enabled` is false exactly when
/// `tool_policies` has a `*` entry of `blocked`, and `installation_source` is `directory`
/// exactly when `directory_connector` is set.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaConnector, BetaConnectorFromRaw>))]
public sealed record class BetaConnector : JsonModel
{
    /// <summary>
    /// Tagged ID of the connector (`mcpsrv_` prefix).
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// RFC 3339 datetime string: when the organization added the connector.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// Who added the connector: a `user_actor` for a member, an `api_actor` for
    /// an Admin API key, or a `system_actor` for an automated Anthropic process
    /// (see its `service`). null when this is not known: a connector at the URL
    /// of one of the default connectors Anthropic adds to organizations, added before
    /// 2026-07-01 UTC, when either Anthropic or a member may have added it; or, rarely,
    /// one added by an account that no longer exists. A `user_actor`'s `name` and
    /// `email_address` are null once the person has left the organization or deleted
    /// their account.
    /// </summary>
    public required CreatedBy? CreatedBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CreatedBy>("created_by");
        }
        init { this._rawData.Set("created_by", value); }
    }

    /// <summary>
    /// The directory listing the connector was added from; null for a custom connector.
    /// </summary>
    public required BetaDirectoryConnector? DirectoryConnector
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaDirectoryConnector>("directory_connector");
        }
        init { this._rawData.Set("directory_connector", value); }
    }

    /// <summary>
    /// The owner's on/off switch: false exactly when `tool_policies` has a `*` entry
    /// of `blocked`.
    /// </summary>
    public required bool Enabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("enabled");
        }
        init { this._rawData.Set("enabled", value); }
    }

    /// <summary>
    /// `directory` when added from a directory listing, otherwise `custom`.
    /// </summary>
    public required ApiEnum<string, BetaConnectorInstallationSource> InstallationSource
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BetaConnectorInstallationSource>>(
                "installation_source"
            );
        }
        init { this._rawData.Set("installation_source", value); }
    }

    /// <summary>
    /// Whether managed sign-in through the organization's identity provider is on.
    /// </summary>
    public required bool ManagedAuth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("managed_auth");
        }
        init { this._rawData.Set("managed_auth", value); }
    }

    /// <summary>
    /// Display name; null when it cannot currently be read.
    /// </summary>
    public required string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The most the owner lets members allow for each tool. A tool without an entry
    /// is unrestricted; `*` comes first, then entries by `tool_name`, each name once.
    /// </summary>
    public required IReadOnlyList<BetaConnectorToolPolicy> ToolPolicies
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaConnectorToolPolicy>>(
                "tool_policies"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaConnectorToolPolicy>>(
                "tool_policies",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Object type. Always `connector`.
    /// </summary>
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// RFC 3339 datetime string: when the connector's name, URL or other settings
    /// last changed. Setting a tool restriction alone does not change it.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// Who last changed the connector's own settings; null until someone has, or
    /// when the last change was Anthropic's. A `user_actor`'s `name` and `email_address`
    /// follow the same rule as on `created_by`.
    /// </summary>
    public required UpdatedBy? UpdatedBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<UpdatedBy>("updated_by");
        }
        init { this._rawData.Set("updated_by", value); }
    }

    /// <summary>
    /// The origin (scheme://host[:port]) of the connector's URL, never its path
    /// or query; null when the stored URL has no publishable origin.
    /// </summary>
    public required string? Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("url");
        }
        init { this._rawData.Set("url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.CreatedBy?.Validate();
        this.DirectoryConnector?.Validate();
        _ = this.Enabled;
        this.InstallationSource.Validate();
        _ = this.ManagedAuth;
        _ = this.Name;
        foreach (var item in this.ToolPolicies)
        {
            item.Validate();
        }
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("connector")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
        this.UpdatedBy?.Validate();
        _ = this.Url;
    }

    public BetaConnector()
    {
        this.Type = JsonSerializer.SerializeToElement("connector");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnector(BetaConnector betaConnector)
        : base(betaConnector) { }
#pragma warning restore CS8618

    public BetaConnector(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("connector");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnector(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorFromRaw.FromRawUnchecked"/>
    public static BetaConnector FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaConnectorFromRaw : IFromRawJson<BetaConnector>
{
    /// <inheritdoc/>
    public BetaConnector FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaConnector.FromRawUnchecked(rawData);
}

/// <summary>
/// Who added the connector: a `user_actor` for a member, an `api_actor` for an Admin
/// API key, or a `system_actor` for an automated Anthropic process (see its `service`).
/// null when this is not known: a connector at the URL of one of the default connectors
/// Anthropic adds to organizations, added before 2026-07-01 UTC, when either Anthropic
/// or a member may have added it; or, rarely, one added by an account that no longer
/// exists. A `user_actor`'s `name` and `email_address` are null once the person has
/// left the organization or deleted their account.
/// </summary>
[JsonConverter(typeof(CreatedByConverter))]
public record class CreatedBy : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, CreatedByType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaConnectorUserActor _ => CreatedByType.UserActor,
                BetaConnectorApiActor _ => CreatedByType.ApiActor,
                BetaConnectorSystemActor _ => CreatedByType.SystemActor,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, CreatedByType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public CreatedBy(BetaConnectorUserActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CreatedBy(BetaConnectorApiActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CreatedBy(BetaConnectorSystemActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CreatedBy(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorUserActor(out var value)) {
    ///     // `value` is of type `BetaConnectorUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorUserActor([NotNullWhen(true)] out BetaConnectorUserActor? value)
    {
        value = this.Value as BetaConnectorUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorApiActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorApiActor(out var value)) {
    ///     // `value` is of type `BetaConnectorApiActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorApiActor([NotNullWhen(true)] out BetaConnectorApiActor? value)
    {
        value = this.Value as BetaConnectorApiActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorSystemActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorSystemActor(out var value)) {
    ///     // `value` is of type `BetaConnectorSystemActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorSystemActor(
        [NotNullWhen(true)] out BetaConnectorSystemActor? value
    )
    {
        value = this.Value as BetaConnectorSystemActor;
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
    ///     (BetaConnectorUserActor value) =&gt; {...},
    ///     (BetaConnectorApiActor value) =&gt; {...},
    ///     (BetaConnectorSystemActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaConnectorUserActor> betaConnectorUserActor,
        Action<BetaConnectorApiActor> betaConnectorApiActor,
        Action<BetaConnectorSystemActor> betaConnectorSystemActor
    )
    {
        switch (this.Value)
        {
            case BetaConnectorUserActor value:
                betaConnectorUserActor(value);
                break;
            case BetaConnectorApiActor value:
                betaConnectorApiActor(value);
                break;
            case BetaConnectorSystemActor value:
                betaConnectorSystemActor(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of CreatedBy"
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
    ///     (BetaConnectorUserActor value) =&gt; {...},
    ///     (BetaConnectorApiActor value) =&gt; {...},
    ///     (BetaConnectorSystemActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaConnectorUserActor, T> betaConnectorUserActor,
        Func<BetaConnectorApiActor, T> betaConnectorApiActor,
        Func<BetaConnectorSystemActor, T> betaConnectorSystemActor
    )
    {
        return this.Value switch
        {
            BetaConnectorUserActor value => betaConnectorUserActor(value),
            BetaConnectorApiActor value => betaConnectorApiActor(value),
            BetaConnectorSystemActor value => betaConnectorSystemActor(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of CreatedBy"
            ),
        };
    }

    public static implicit operator CreatedBy(BetaConnectorUserActor value) => new(value);

    public static implicit operator CreatedBy(BetaConnectorApiActor value) => new(value);

    public static implicit operator CreatedBy(BetaConnectorSystemActor value) => new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of CreatedBy");
        }
        this.Switch(
            (betaConnectorUserActor) => betaConnectorUserActor.Validate(),
            (betaConnectorApiActor) => betaConnectorApiActor.Validate(),
            (betaConnectorSystemActor) => betaConnectorSystemActor.Validate()
        );
    }

    public virtual bool Equals(CreatedBy? other) =>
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
            BetaConnectorUserActor _ => 0,
            BetaConnectorApiActor _ => 1,
            BetaConnectorSystemActor _ => 2,
            _ => -1,
        };
    }
}

sealed class CreatedByConverter : JsonConverter<CreatedBy?>
{
    public override CreatedBy? Read(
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
            case "user_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaConnectorUserActor>(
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
            case "api_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaConnectorApiActor>(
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
            case "system_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaConnectorSystemActor>(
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
                return new CreatedBy(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreatedBy? value,
        JsonSerializerOptions options
    )
    {
        if (value == null)
        {
            writer.WriteNullValue();
            return;
        }

        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(CreatedByTypeConverter))]
public enum CreatedByType
{
    UserActor = 339255143,
    ApiActor = 42160694,
    SystemActor = 816864909,
}

sealed class CreatedByTypeConverter : JsonConverter<CreatedByType>
{
    public override CreatedByType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user_actor" => CreatedByType.UserActor,
            "api_actor" => CreatedByType.ApiActor,
            "system_actor" => CreatedByType.SystemActor,
            _ => (CreatedByType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreatedByType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreatedByType.UserActor => "user_actor",
                CreatedByType.ApiActor => "api_actor",
                CreatedByType.SystemActor => "system_actor",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// `directory` when added from a directory listing, otherwise `custom`.
/// </summary>
[JsonConverter(typeof(BetaConnectorInstallationSourceConverter))]
public enum BetaConnectorInstallationSource
{
    Custom = 201725516,
    Directory = 619648324,
}

sealed class BetaConnectorInstallationSourceConverter
    : JsonConverter<BetaConnectorInstallationSource>
{
    public override BetaConnectorInstallationSource Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "custom" => BetaConnectorInstallationSource.Custom,
            "directory" => BetaConnectorInstallationSource.Directory,
            _ => (BetaConnectorInstallationSource)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaConnectorInstallationSource value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaConnectorInstallationSource.Custom => "custom",
                BetaConnectorInstallationSource.Directory => "directory",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Who last changed the connector's own settings; null until someone has, or when
/// the last change was Anthropic's. A `user_actor`'s `name` and `email_address` follow
/// the same rule as on `created_by`.
/// </summary>
[JsonConverter(typeof(UpdatedByConverter))]
public record class UpdatedBy : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, UpdatedByType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaConnectorUserActor _ => UpdatedByType.UserActor,
                BetaConnectorApiActor _ => UpdatedByType.ApiActor,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, UpdatedByType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public UpdatedBy(BetaConnectorUserActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdatedBy(BetaConnectorApiActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdatedBy(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorUserActor(out var value)) {
    ///     // `value` is of type `BetaConnectorUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorUserActor([NotNullWhen(true)] out BetaConnectorUserActor? value)
    {
        value = this.Value as BetaConnectorUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorApiActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorApiActor(out var value)) {
    ///     // `value` is of type `BetaConnectorApiActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorApiActor([NotNullWhen(true)] out BetaConnectorApiActor? value)
    {
        value = this.Value as BetaConnectorApiActor;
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
    ///     (BetaConnectorUserActor value) =&gt; {...},
    ///     (BetaConnectorApiActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaConnectorUserActor> betaConnectorUserActor,
        Action<BetaConnectorApiActor> betaConnectorApiActor
    )
    {
        switch (this.Value)
        {
            case BetaConnectorUserActor value:
                betaConnectorUserActor(value);
                break;
            case BetaConnectorApiActor value:
                betaConnectorApiActor(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of UpdatedBy"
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
    ///     (BetaConnectorUserActor value) =&gt; {...},
    ///     (BetaConnectorApiActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaConnectorUserActor, T> betaConnectorUserActor,
        Func<BetaConnectorApiActor, T> betaConnectorApiActor
    )
    {
        return this.Value switch
        {
            BetaConnectorUserActor value => betaConnectorUserActor(value),
            BetaConnectorApiActor value => betaConnectorApiActor(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of UpdatedBy"
            ),
        };
    }

    public static implicit operator UpdatedBy(BetaConnectorUserActor value) => new(value);

    public static implicit operator UpdatedBy(BetaConnectorApiActor value) => new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of UpdatedBy");
        }
        this.Switch(
            (betaConnectorUserActor) => betaConnectorUserActor.Validate(),
            (betaConnectorApiActor) => betaConnectorApiActor.Validate()
        );
    }

    public virtual bool Equals(UpdatedBy? other) =>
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
            BetaConnectorUserActor _ => 0,
            BetaConnectorApiActor _ => 1,
            _ => -1,
        };
    }
}

sealed class UpdatedByConverter : JsonConverter<UpdatedBy?>
{
    public override UpdatedBy? Read(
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
            case "user_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaConnectorUserActor>(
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
            case "api_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaConnectorApiActor>(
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
                return new UpdatedBy(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpdatedBy? value,
        JsonSerializerOptions options
    )
    {
        if (value == null)
        {
            writer.WriteNullValue();
            return;
        }

        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(UpdatedByTypeConverter))]
public enum UpdatedByType
{
    UserActor = 339255143,
    ApiActor = 42160694,
}

sealed class UpdatedByTypeConverter : JsonConverter<UpdatedByType>
{
    public override UpdatedByType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user_actor" => UpdatedByType.UserActor,
            "api_actor" => UpdatedByType.ApiActor,
            _ => (UpdatedByType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpdatedByType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                UpdatedByType.UserActor => "user_actor",
                UpdatedByType.ApiActor => "api_actor",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
