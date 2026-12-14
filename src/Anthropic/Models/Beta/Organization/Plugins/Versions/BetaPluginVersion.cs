using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Plugins.Versions;

[JsonConverter(typeof(JsonModelConverter<BetaPluginVersion, BetaPluginVersionFromRaw>))]
public sealed record class BetaPluginVersion : JsonModel
{
    /// <summary>
    /// The version's ID.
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
    /// What the version contains; null when not enumerated.
    /// </summary>
    public required IReadOnlyList<BetaPluginComponent>? Components
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<BetaPluginComponent>>(
                "components"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaPluginComponent>?>(
                "components",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// This version's content scan; null when it has not been scanned.
    /// </summary>
    public required BetaPluginContentScan? ContentScan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaPluginContentScan>("content_scan");
        }
        init { this._rawData.Set("content_scan", value); }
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
    /// Who uploaded this version; null when not recorded.
    /// </summary>
    public required BetaPluginActor? CreatedBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaPluginActor>("created_by");
        }
        init { this._rawData.Set("created_by", value); }
    }

    /// <summary>
    /// The manifest's description; null when it declares none. The value can be
    /// longer than 500 characters, the limit on `description` in an uploaded manifest.
    /// A description that the manifest takes from a `SKILL.md` is cut to its first
    /// 500 characters. So if the manifest's description is the first 500 characters
    /// of exactly one distinct skill `description` in `components`, that skill `description`
    /// is returned instead.
    /// </summary>
    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// The manifest's display name; null when it declares none.
    /// </summary>
    public required string? DisplayName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("display_name");
        }
        init { this._rawData.Set("display_name", value); }
    }

    /// <summary>
    /// The manifest's `version`, normalized for display: one leading `v` or `V` is
    /// dropped, and the result is returned only if it is 1 to 64 characters, starts
    /// with a digit, and uses only ASCII letters, digits, `.`, `+`, and `-`; otherwise
    /// `null`. For example, `"v1.4.0"` is returned as `"1.4.0"`, and `"latest"` as
    /// `null`. For a synchronized plugin, the `version` of its `marketplace.json`
    /// entry can take the place of the manifest's `version`. It is also `null` for
    /// a version stored before claude.ai began recording this field (August 2026).
    /// </summary>
    public required string? ManifestVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("manifest_version");
        }
        init { this._rawData.Set("manifest_version", value); }
    }

    /// <summary>
    /// The Plugin's ID.
    /// </summary>
    public required string PluginID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("plugin_id");
        }
        init { this._rawData.Set("plugin_id", value); }
    }

    /// <summary>
    /// How far the version reaches: `remote`, `privileged`, `contained`, or `null`,
    /// as defined on the Plugin's `reach`.
    /// </summary>
    public required ApiEnum<string, BetaPluginReach>? Reach
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaPluginReach>>("reach");
        }
        init { this._rawData.Set("reach", value); }
    }

    /// <summary>
    /// As supplied with the upload; null when none were supplied.
    /// </summary>
    public required string? ReleaseNotes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("release_notes");
        }
        init { this._rawData.Set("release_notes", value); }
    }

    /// <summary>
    /// Always `plugin_version`.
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
        foreach (var item in this.Components ?? [])
        {
            item.Validate();
        }
        this.ContentScan?.Validate();
        _ = this.CreatedAt;
        this.CreatedBy?.Validate();
        _ = this.Description;
        _ = this.DisplayName;
        _ = this.ManifestVersion;
        _ = this.PluginID;
        this.Reach?.Validate();
        _ = this.ReleaseNotes;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("plugin_version")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaPluginVersion()
    {
        this.Type = JsonSerializer.SerializeToElement("plugin_version");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaPluginVersion(BetaPluginVersion betaPluginVersion)
        : base(betaPluginVersion) { }
#pragma warning restore CS8618

    public BetaPluginVersion(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("plugin_version");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaPluginVersion(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaPluginVersionFromRaw.FromRawUnchecked"/>
    public static BetaPluginVersion FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaPluginVersionFromRaw : IFromRawJson<BetaPluginVersion>
{
    /// <inheritdoc/>
    public BetaPluginVersion FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaPluginVersion.FromRawUnchecked(rawData);
}
