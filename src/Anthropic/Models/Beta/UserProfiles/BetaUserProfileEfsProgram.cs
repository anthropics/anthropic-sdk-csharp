using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// A user profile's standing in Enterprise Frontier Safeguards, a program under which
/// Anthropic approves the entity the profile represents and may approve any of the
/// program's features.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaUserProfileEfsProgram, BetaUserProfileEfsProgramFromRaw>)
)]
public sealed record class BetaUserProfileEfsProgram : JsonModel
{
    /// <summary>
    /// The program's features, keyed by feature: `data_retention_exemption` (use
    /// of models that normally require data retention, without the data being retained),
    /// `cmek` (customer-managed encryption keys) and `storage` (customer-owned storage).
    /// Every feature that the caller's organization may read has a key, whether
    /// or not it is approved; a missing key does not mean that the feature is inactive.
    /// Anthropic may add features; ignore a key you do not recognize.
    /// </summary>
    public required IReadOnlyDictionary<string, BetaUserProfileEfsFeature> Features
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                FrozenDictionary<string, BetaUserProfileEfsFeature>
            >("features");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, BetaUserProfileEfsFeature>>(
                "features",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Anthropic's decision on the entity the profile represents: `pending` while
    /// it is awaited, `active` once Anthropic has approved the entity for the program,
    /// or `rejected` once Anthropic has declined or has removed the entity from the
    /// program. `active` does not mean that any one feature is approved: read the
    /// feature you need in `features`.
    /// </summary>
    public required ApiEnum<string, BetaUserProfileProgramStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BetaUserProfileProgramStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Features.Values)
        {
            item.Validate();
        }
        this.Status.Validate();
    }

    public BetaUserProfileEfsProgram() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaUserProfileEfsProgram(BetaUserProfileEfsProgram betaUserProfileEfsProgram)
        : base(betaUserProfileEfsProgram) { }
#pragma warning restore CS8618

    public BetaUserProfileEfsProgram(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaUserProfileEfsProgram(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaUserProfileEfsProgramFromRaw.FromRawUnchecked"/>
    public static BetaUserProfileEfsProgram FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaUserProfileEfsProgramFromRaw : IFromRawJson<BetaUserProfileEfsProgram>
{
    /// <inheritdoc/>
    public BetaUserProfileEfsProgram FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaUserProfileEfsProgram.FromRawUnchecked(rawData);
}
