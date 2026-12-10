using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles.EligibilityLists;

/// <summary>
/// One version of an eligibility list: the organizations that Anthropic has determined
/// meet the definition in one of its policies. Each version is complete, is one
/// file, and never changes.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaEligibilityList, BetaEligibilityListFromRaw>))]
public sealed record class BetaEligibilityList : JsonModel
{
    /// <summary>
    /// Unique identifier for this version, prefixed `elst_`. Each version of a list
    /// has a new one.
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
    /// When Anthropic published this version, in RFC 3339 format.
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
    /// The length and hash of this version's file, for checking a downloaded copy.
    /// </summary>
    public required BetaEligibilityListFile File
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaEligibilityListFile>("file");
        }
        init { this._rawData.Set("file", value); }
    }

    /// <summary>
    /// The policy attestation key that names this version's list.
    /// </summary>
    public required string Policy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("policy");
        }
        init { this._rawData.Set("policy", value); }
    }

    /// <summary>
    /// Object type. Always `eligibility_list`.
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
        this.File.Validate();
        _ = this.Policy;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("eligibility_list")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaEligibilityList()
    {
        this.Type = JsonSerializer.SerializeToElement("eligibility_list");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaEligibilityList(BetaEligibilityList betaEligibilityList)
        : base(betaEligibilityList) { }
#pragma warning restore CS8618

    public BetaEligibilityList(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("eligibility_list");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaEligibilityList(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaEligibilityListFromRaw.FromRawUnchecked"/>
    public static BetaEligibilityList FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaEligibilityListFromRaw : IFromRawJson<BetaEligibilityList>
{
    /// <inheritdoc/>
    public BetaEligibilityList FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaEligibilityList.FromRawUnchecked(rawData);
}
