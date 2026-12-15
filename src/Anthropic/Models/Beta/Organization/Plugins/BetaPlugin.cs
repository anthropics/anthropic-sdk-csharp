using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Plugins;

[JsonConverter(typeof(JsonModelConverter<BetaPlugin, BetaPluginFromRaw>))]
public sealed record class BetaPlugin : JsonModel
{
    /// <summary>
    /// The Plugin's ID.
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
    /// What the served version contains; null when not enumerated.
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
    /// The served version's content scan; null when it has not been scanned.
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
    /// Who created the Plugin; null when no creator is recorded.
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
    /// The served version's description.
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
    /// The served version's display name.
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
    /// The newest version.
    /// </summary>
    public required string LatestVersionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("latest_version_id");
        }
        init { this._rawData.Set("latest_version_id", value); }
    }

    /// <summary>
    /// The served version's manifest `version`, normalized for display, or `null`
    /// (the Plugin Version's `manifest_version` says how and when).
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
    /// The ID of the plugin marketplace the Plugin lives in.
    /// </summary>
    public required string MarketplaceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("marketplace_id");
        }
        init { this._rawData.Set("marketplace_id", value); }
    }

    /// <summary>
    /// Lowercase identifier, unique within its plugin marketplace. Fixed for an
    /// organization-owned Plugin's lifetime; a member-owned Plugin's changes when
    /// its owner renames it in claude.ai, while its `id` stays the same.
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
    /// Organization-owned Plugin: the organization-wide installation setting every
    /// member gets unless an RBAC Group they belong to holds its own — the Plugin's
    /// own setting, or its plugin marketplace's default. Null for a member-owned
    /// Plugin, which has shares instead. One of `required`, `auto_install`, `available`,
    /// `not_available`; a value this API does not yet name is returned as stored.
    /// </summary>
    public required ApiEnum<
        string,
        BetaPluginInstallationPreference
    >? OrganizationInstallationPreference
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, BetaPluginInstallationPreference>
            >("organization_installation_preference");
        }
        init { this._rawData.Set("organization_installation_preference", value); }
    }

    /// <summary>
    /// Organization-owned Plugin: true while it has no organization-wide setting
    /// of its own and `organization_installation_preference` is its plugin marketplace's
    /// default. Null for a member-owned Plugin.
    /// </summary>
    public required bool? OrganizationInstallationPreferenceInherited
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "organization_installation_preference_inherited"
            );
        }
        init { this._rawData.Set("organization_installation_preference_inherited", value); }
    }

    /// <summary>
    /// Who owns the Plugin: the organization, or the member whose personal plugin
    /// marketplace it lives in.
    /// </summary>
    public required BetaPluginOwner Owner
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaPluginOwner>("owner");
        }
        init { this._rawData.Set("owner", value); }
    }

    /// <summary>
    /// How far the served version reaches, or `null` if it is not classified.
    ///
    /// <para>`remote` means it declares an MCP server or a CLI, or something that
    /// counts as one. `privileged` means it is not `remote`, but declares a hook
    /// (of any type, even one that posts to a URL), monitor, language server, Claude
    /// Code workflow (any file in a `workflows/` folder at its root counts as one),
    /// or settings, or has a skill, command, or other Markdown file whose frontmatter
    /// pre-approves tools (`allowed-tools` with any value other than an empty one
    /// or one that names only `AskUserQuestion`, `TodoWrite`, and `ToolSearch`).
    /// It is also `privileged` if it is not `remote` and the text of any of its skills
    /// or commands contains a shell command marked with `!`, because Claude Code
    /// can run such a command when it loads that text. The same is true of text
    /// that could become such a command when an argument or a plugin option is filled
    /// in. Text in other Markdown files can count too, for example in any file named
    /// `SKILL.md`, or in every Markdown file if the server cannot tell which ones
    /// Claude Code would load. Otherwise it is `contained`.</para>
    ///
    /// <para>If the frontmatter or text of a skill, command, or other Markdown file
    /// that could change the value could not be read, or was past a size limit,
    /// the version is `null` or `privileged` (or `remote`, if something else it
    /// declares makes it `remote`), not `contained`. The value is normally worked
    /// out when a version is stored, under the rules of that time, so an older version
    /// can be `null`, `contained` where the same files stored today would be `privileged`,
    /// `remote`, or `null`, or `privileged` where they would be `contained` or `remote`.</para>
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
    /// The version claude.ai serves to members.
    /// </summary>
    public required string ServedVersionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("served_version_id");
        }
        init { this._rawData.Set("served_version_id", value); }
    }

    /// <summary>
    /// True once the served version has been pinned, through Update Plugin or in
    /// claude.ai. While false, a new version normally becomes the served version
    /// when it is stored. While the newest version is not the served version, as
    /// when a version saved in claude.ai is waiting for its content scan, `served_version_id`
    /// differs from `latest_version_id`.
    /// </summary>
    public required bool ServedVersionPinned
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("served_version_pinned");
        }
        init { this._rawData.Set("served_version_pinned", value); }
    }

    /// <summary>
    /// Always `plugin`.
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
    /// RFC 3339. Moves on a served-version change (including pinning an unpinned
    /// Plugin to the version it already serves) and, normally, on a new version.
    /// A version saved in claude.ai that waits for its content scan moves it when
    /// it becomes the served version, and not necessarily when it is stored. A change
    /// to the Plugin's installation settings or shares does not move it.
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
        _ = this.LatestVersionID;
        _ = this.ManifestVersion;
        _ = this.MarketplaceID;
        _ = this.Name;
        this.OrganizationInstallationPreference?.Validate();
        _ = this.OrganizationInstallationPreferenceInherited;
        this.Owner.Validate();
        this.Reach?.Validate();
        _ = this.ServedVersionID;
        _ = this.ServedVersionPinned;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("plugin")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
    }

    public BetaPlugin()
    {
        this.Type = JsonSerializer.SerializeToElement("plugin");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaPlugin(BetaPlugin betaPlugin)
        : base(betaPlugin) { }
#pragma warning restore CS8618

    public BetaPlugin(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("plugin");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaPlugin(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaPluginFromRaw.FromRawUnchecked"/>
    public static BetaPlugin FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaPluginFromRaw : IFromRawJson<BetaPlugin>
{
    /// <inheritdoc/>
    public BetaPlugin FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaPlugin.FromRawUnchecked(rawData);
}
