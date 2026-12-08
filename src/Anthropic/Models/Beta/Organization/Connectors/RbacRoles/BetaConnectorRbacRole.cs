using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors.RbacRoles;

/// <summary>
/// One of the organization's RBAC Roles paired with what it grants for the connector.
/// RBAC Roles limit only members whose organization role is `managed`, who can use
/// the connector when any RBAC Role they hold grants it, and the connector's `enabled`
/// switch and `tool_policies` still apply.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaConnectorRbacRole, BetaConnectorRbacRoleFromRaw>))]
public sealed record class BetaConnectorRbacRole : JsonModel
{
    /// <summary>
    /// Tagged ID of the connector (`mcpsrv_` prefix).
    /// </summary>
    public required string ConnectorID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("connector_id");
        }
        init { this._rawData.Set("connector_id", value); }
    }

    /// <summary>
    /// null when `permission` is `blocked` or `unknown`; otherwise `connector` when
    /// a tool-access grant of the role is on this connector or one of its tools,
    /// and `all_connectors` when only the role's grant on all connectors grants
    /// it. It says where a grant exists, not which grant set the level.
    /// </summary>
    public required ApiEnum<string, GrantedVia>? GrantedVia
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, GrantedVia>>("granted_via");
        }
        init { this._rawData.Set("granted_via", value); }
    }

    /// <summary>
    /// `allow` (members need not approve each tool call), `ask` (members approve
    /// tool calls), `blocked` (the role does not grant the connector), `custom`
    /// (the role grants some of the connector's tools individually) or `unknown`
    /// (this endpoint did not read the role's grants, because the role holds more
    /// permissions than this endpoint reads or was no longer found when its grants
    /// were read; list them with the List RBAC Role Permissions endpoint).
    /// </summary>
    public required ApiEnum<string, Permission> Permission
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Permission>>("permission");
        }
        init { this._rawData.Set("permission", value); }
    }

    /// <summary>
    /// Tagged ID of the RBAC Role (`rbac_role_` prefix), as the RBAC Roles endpoints
    /// list it.
    /// </summary>
    public required string RbacRoleID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("rbac_role_id");
        }
        init { this._rawData.Set("rbac_role_id", value); }
    }

    /// <summary>
    /// Object type. Always `connector_rbac_role`.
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
        _ = this.ConnectorID;
        this.GrantedVia?.Validate();
        this.Permission.Validate();
        _ = this.RbacRoleID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("connector_rbac_role")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaConnectorRbacRole()
    {
        this.Type = JsonSerializer.SerializeToElement("connector_rbac_role");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorRbacRole(BetaConnectorRbacRole betaConnectorRbacRole)
        : base(betaConnectorRbacRole) { }
#pragma warning restore CS8618

    public BetaConnectorRbacRole(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("connector_rbac_role");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorRbacRole(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorRbacRoleFromRaw.FromRawUnchecked"/>
    public static BetaConnectorRbacRole FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaConnectorRbacRoleFromRaw : IFromRawJson<BetaConnectorRbacRole>
{
    /// <inheritdoc/>
    public BetaConnectorRbacRole FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorRbacRole.FromRawUnchecked(rawData);
}

/// <summary>
/// null when `permission` is `blocked` or `unknown`; otherwise `connector` when
/// a tool-access grant of the role is on this connector or one of its tools, and
/// `all_connectors` when only the role's grant on all connectors grants it. It says
/// where a grant exists, not which grant set the level.
/// </summary>
[JsonConverter(typeof(GrantedViaConverter))]
public enum GrantedVia
{
    AllConnectors = 1601539753,
    Connector = 1727719870,
}

sealed class GrantedViaConverter : JsonConverter<GrantedVia>
{
    public override GrantedVia Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "all_connectors" => GrantedVia.AllConnectors,
            "connector" => GrantedVia.Connector,
            _ => (GrantedVia)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        GrantedVia value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                GrantedVia.AllConnectors => "all_connectors",
                GrantedVia.Connector => "connector",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// `allow` (members need not approve each tool call), `ask` (members approve tool
/// calls), `blocked` (the role does not grant the connector), `custom` (the role
/// grants some of the connector's tools individually) or `unknown` (this endpoint
/// did not read the role's grants, because the role holds more permissions than
/// this endpoint reads or was no longer found when its grants were read; list them
/// with the List RBAC Role Permissions endpoint).
/// </summary>
[JsonConverter(typeof(PermissionConverter))]
public enum Permission
{
    Allow = 745158065,
    Ask = 1914513993,
    Blocked = 1036611390,
    Custom = 201725516,
    Unknown = 1975908460,
}

sealed class PermissionConverter : JsonConverter<Permission>
{
    public override Permission Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "allow" => Permission.Allow,
            "ask" => Permission.Ask,
            "blocked" => Permission.Blocked,
            "custom" => Permission.Custom,
            "unknown" => Permission.Unknown,
            _ => (Permission)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        Permission value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Permission.Allow => "allow",
                Permission.Ask => "ask",
                Permission.Blocked => "blocked",
                Permission.Custom => "custom",
                Permission.Unknown => "unknown",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
