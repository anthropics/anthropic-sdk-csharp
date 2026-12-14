using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.RbacGroups;

[JsonConverter(typeof(JsonModelConverter<DeletedRbacGroup, DeletedRbacGroupFromRaw>))]
public sealed record class DeletedRbacGroup : JsonModel
{
    /// <summary>
    /// ID of the RBAC Group.
    /// </summary>
    [Obsolete("Use `rbac_group_id` instead; `id` always has the same value.")]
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
    /// ID of the RBAC Group.
    /// </summary>
    public required string RbacGroupID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("rbac_group_id");
        }
        init { this._rawData.Set("rbac_group_id", value); }
    }

    /// <summary>
    /// Deleted object type.
    ///
    /// <para>For RBAC Groups, this is always `"rbac_group_deleted"`.</para>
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
        _ = this.RbacGroupID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("rbac_group_deleted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    [Obsolete("Required properties are deprecated: id")]
    public DeletedRbacGroup()
    {
        this.Type = JsonSerializer.SerializeToElement("rbac_group_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public DeletedRbacGroup(DeletedRbacGroup deletedRbacGroup)
        : base(deletedRbacGroup) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public DeletedRbacGroup(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("rbac_group_deleted");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    DeletedRbacGroup(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DeletedRbacGroupFromRaw.FromRawUnchecked"/>
    public static DeletedRbacGroup FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DeletedRbacGroupFromRaw : IFromRawJson<DeletedRbacGroup>
{
    /// <inheritdoc/>
    public DeletedRbacGroup FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DeletedRbacGroup.FromRawUnchecked(rawData);
}
