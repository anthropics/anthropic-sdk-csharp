using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Plugins = Anthropic.Models.Beta.Organization.Plugins;

namespace Anthropic.Models.Beta.Organization.PluginMarketplaces;

[JsonConverter(typeof(JsonModelConverter<BetaPluginMarketplace, BetaPluginMarketplaceFromRaw>))]
public sealed record class BetaPluginMarketplace : JsonModel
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
    public required ApiEnum<
        string,
        Plugins::BetaPluginInstallationPreference
    >? DefaultInstallationPreference
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, Plugins::BetaPluginInstallationPreference>
            >("default_installation_preference");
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
    public required Plugins::BetaPluginOwner Owner
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Plugins::BetaPluginOwner>("owner");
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
    public required ApiEnum<string, BetaPluginMarketplaceSource> Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BetaPluginMarketplaceSource>>(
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
    public required ApiEnum<string, SyncStatus>? SyncStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, SyncStatus>>("sync_status");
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

    public BetaPluginMarketplace()
    {
        this.Type = JsonSerializer.SerializeToElement("plugin_marketplace");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaPluginMarketplace(BetaPluginMarketplace betaPluginMarketplace)
        : base(betaPluginMarketplace) { }
#pragma warning restore CS8618

    public BetaPluginMarketplace(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("plugin_marketplace");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaPluginMarketplace(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaPluginMarketplaceFromRaw.FromRawUnchecked"/>
    public static BetaPluginMarketplace FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaPluginMarketplaceFromRaw : IFromRawJson<BetaPluginMarketplace>
{
    /// <inheritdoc/>
    public BetaPluginMarketplace FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaPluginMarketplace.FromRawUnchecked(rawData);
}

/// <summary>
/// Outcome of the plugin marketplace's most recent synchronization: one of `success`,
/// `in_progress`, `failed_content`, `failed_transient`, `failed_auth`, `failed_limits`;
/// a value this API does not yet name is returned as stored. Null until a synchronization
/// is first attempted — so always for a `manual` plugin marketplace.
/// </summary>
[JsonConverter(typeof(SyncStatusConverter))]
public enum SyncStatus
{
    FailedAuth = 0,
    FailedContent = 1,
    FailedLimits = 2,
    FailedTransient = 3,
    InProgress = 4,
    Success = 5,
}

sealed class SyncStatusConverter : JsonConverter<SyncStatus>
{
    public override SyncStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "failed_auth" => SyncStatus.FailedAuth,
            "failed_content" => SyncStatus.FailedContent,
            "failed_limits" => SyncStatus.FailedLimits,
            "failed_transient" => SyncStatus.FailedTransient,
            "in_progress" => SyncStatus.InProgress,
            "success" => SyncStatus.Success,
            _ => (SyncStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SyncStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SyncStatus.FailedAuth => "failed_auth",
                SyncStatus.FailedContent => "failed_content",
                SyncStatus.FailedLimits => "failed_limits",
                SyncStatus.FailedTransient => "failed_transient",
                SyncStatus.InProgress => "in_progress",
                SyncStatus.Success => "success",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
