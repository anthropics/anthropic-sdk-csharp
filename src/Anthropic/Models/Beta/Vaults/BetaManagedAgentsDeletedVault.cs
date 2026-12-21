using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Vaults;

/// <summary>
/// Confirmation of a deleted vault.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaManagedAgentsDeletedVault, BetaManagedAgentsDeletedVaultFromRaw>)
)]
public sealed record class BetaManagedAgentsDeletedVault : JsonModel
{
    /// <summary>
    /// The unique ID of the deleted vault (`vlt_...`).
    /// </summary>
    [Obsolete("Use `vault_id` instead; `id` always has the same value.")]
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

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
    /// The unique ID of the deleted vault (`vlt_...`).
    /// </summary>
    public required string VaultID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("vault_id");
        }
        init { this._rawData.Set("vault_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("vault_deleted")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.VaultID;
    }

    [Obsolete("Required properties are deprecated: id")]
    public BetaManagedAgentsDeletedVault()
    {
        this.Type = JsonSerializer.SerializeToElement("vault_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public BetaManagedAgentsDeletedVault(
        BetaManagedAgentsDeletedVault betaManagedAgentsDeletedVault
    )
        : base(betaManagedAgentsDeletedVault) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public BetaManagedAgentsDeletedVault(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("vault_deleted");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    BetaManagedAgentsDeletedVault(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsDeletedVaultFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsDeletedVault FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsDeletedVaultFromRaw : IFromRawJson<BetaManagedAgentsDeletedVault>
{
    /// <inheritdoc/>
    public BetaManagedAgentsDeletedVault FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsDeletedVault.FromRawUnchecked(rawData);
}
