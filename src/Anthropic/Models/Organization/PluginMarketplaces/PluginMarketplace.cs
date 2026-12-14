using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Models.Organization.PluginMarketplaces;

[JsonConverter(typeof(JsonModelConverter<PluginMarketplace, PluginMarketplaceFromRaw>))]
public sealed record class PluginMarketplace : JsonModel
{
    /// <summary>
    /// The plugin marketplace's ID, prefixed `marketplace_`.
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
    /// RFC 3339.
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
    /// Organization plugin marketplace: the organization-wide setting every Plugin
    /// in it with no setting of its own gets. Null for a member's personal plugin
    /// marketplace. One of `required`, `auto_install`, `available`, `not_available`;
    /// a value this API does not yet name is returned as stored.
    /// </summary>
    public required ApiEnum<string, PluginInstallationPreference>? DefaultInstallationPreference
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, PluginInstallationPreference>>(
                "default_installation_preference"
            );
        }
        init { this._rawData.Set("default_installation_preference", value); }
    }

    /// <summary>
    /// RFC 3339. When the most recent synchronization attempt to finish did so,
    /// whatever its outcome; for a repository plugin marketplace no synchronization
    /// has run on yet, when it was created. Null for a plugin marketplace that is
    /// not synchronized from a repository.
    /// </summary>
    public required DateTimeOffset? LastSyncEndedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("last_sync_ended_at");
        }
        init { this._rawData.Set("last_sync_ended_at", value); }
    }

    /// <summary>
    /// The commit the last synchronization attempt that reached the repository read,
    /// whether or not its content was then accepted (see `sync_status`); an attempt
    /// that ends `failed_auth` or `failed_transient` leaves it unchanged. Null until
    /// an attempt has first read the repository, and for a plugin marketplace that
    /// is not synchronized from a repository.
    /// </summary>
    public required string? LastSyncReadSha
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("last_sync_read_sha");
        }
        init { this._rawData.Set("last_sync_read_sha", value); }
    }

    /// <summary>
    /// Fixed for the plugin marketplace's lifetime.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The organization, or the member whose personal plugin marketplace it is.
    /// </summary>
    public required PluginOwner Owner
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PluginOwner>("owner");
        }
        init { this._rawData.Set("owner", value); }
    }

    /// <summary>
    /// Where the plugin marketplace's Plugins come from: `manual` when they are uploaded;
    /// `github`, `gitlab` or `public_git` when they are synchronized from the Git
    /// repository the owner connected, into which nothing can be uploaded; `directory`
    /// is Anthropic's own catalog, which this API does not list. A value this API
    /// does not yet name is returned as stored.
    /// </summary>
    public required ApiEnum<string, PluginMarketplaceSource> Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, PluginMarketplaceSource>>(
                "source"
            );
        }
        init { this._rawData.Set("source", value); }
    }

    /// <summary>
    /// Outcome of the plugin marketplace's most recent synchronization: one of `success`,
    /// `in_progress`, `failed_content`, `failed_transient`, `failed_auth`, `failed_limits`;
    /// a value this API does not yet name is returned as stored. Null until a synchronization
    /// is first attempted — so always for a `manual` plugin marketplace.
    /// </summary>
    public required ApiEnum<string, PluginMarketplaceSyncStatus>? SyncStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, PluginMarketplaceSyncStatus>>(
                "sync_status"
            );
        }
        init { this._rawData.Set("sync_status", value); }
    }

    /// <summary>
    /// Always `plugin_marketplace`.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.DefaultInstallationPreference?.Validate();
        _ = this.LastSyncEndedAt;
        _ = this.LastSyncReadSha;
        _ = this.Name;
        this.Owner.Validate();
        this.Source.Validate();
        this.SyncStatus?.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("plugin_marketplace")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public PluginMarketplace()
    {
        this.Type = JsonSerializer.SerializeToElement("plugin_marketplace");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PluginMarketplace(PluginMarketplace pluginMarketplace)
        : base(pluginMarketplace) { }
#pragma warning restore CS8618

    public PluginMarketplace(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("plugin_marketplace");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PluginMarketplace(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PluginMarketplaceFromRaw.FromRawUnchecked"/>
    public static PluginMarketplace FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PluginMarketplaceFromRaw : IFromRawJson<PluginMarketplace>
{
    /// <inheritdoc/>
    public PluginMarketplace FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PluginMarketplace.FromRawUnchecked(rawData);
}

/// <summary>
/// Outcome of the plugin marketplace's most recent synchronization: one of `success`,
/// `in_progress`, `failed_content`, `failed_transient`, `failed_auth`, `failed_limits`;
/// a value this API does not yet name is returned as stored. Null until a synchronization
/// is first attempted — so always for a `manual` plugin marketplace.
/// </summary>
[JsonConverter(typeof(PluginMarketplaceSyncStatusConverter))]
public enum PluginMarketplaceSyncStatus
{
    FailedAuth = 483212893,
    FailedContent = 612653865,
    FailedLimits = 1747423647,
    FailedTransient = 309990091,
    InProgress = 1863705547,
    Success = 880005964,
}

sealed class PluginMarketplaceSyncStatusConverter : JsonConverter<PluginMarketplaceSyncStatus>
{
    public override PluginMarketplaceSyncStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "failed_auth" => PluginMarketplaceSyncStatus.FailedAuth,
            "failed_content" => PluginMarketplaceSyncStatus.FailedContent,
            "failed_limits" => PluginMarketplaceSyncStatus.FailedLimits,
            "failed_transient" => PluginMarketplaceSyncStatus.FailedTransient,
            "in_progress" => PluginMarketplaceSyncStatus.InProgress,
            "success" => PluginMarketplaceSyncStatus.Success,
            _ => (PluginMarketplaceSyncStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginMarketplaceSyncStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginMarketplaceSyncStatus.FailedAuth => "failed_auth",
                PluginMarketplaceSyncStatus.FailedContent => "failed_content",
                PluginMarketplaceSyncStatus.FailedLimits => "failed_limits",
                PluginMarketplaceSyncStatus.FailedTransient => "failed_transient",
                PluginMarketplaceSyncStatus.InProgress => "in_progress",
                PluginMarketplaceSyncStatus.Success => "success",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
