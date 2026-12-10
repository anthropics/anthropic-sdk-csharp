using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.UserProfiles.EligibilityLists;

/// <summary>
/// The length and hash of a version's file: of the file itself, not of a compressed transfer.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaEligibilityListFile, BetaEligibilityListFileFromRaw>))]
public sealed record class BetaEligibilityListFile : JsonModel
{
    /// <summary>
    /// The SHA-256 of the file's bytes, as 64 lowercase hexadecimal characters.
    /// </summary>
    public required string Sha256
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("sha256");
        }
        init { this._rawData.Set("sha256", value); }
    }

    /// <summary>
    /// The file's length in bytes.
    /// </summary>
    public required int SizeBytes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("size_bytes");
        }
        init { this._rawData.Set("size_bytes", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Sha256;
        _ = this.SizeBytes;
    }

    public BetaEligibilityListFile() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaEligibilityListFile(BetaEligibilityListFile betaEligibilityListFile)
        : base(betaEligibilityListFile) { }
#pragma warning restore CS8618

    public BetaEligibilityListFile(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaEligibilityListFile(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaEligibilityListFileFromRaw.FromRawUnchecked"/>
    public static BetaEligibilityListFile FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaEligibilityListFileFromRaw : IFromRawJson<BetaEligibilityListFile>
{
    /// <inheritdoc/>
    public BetaEligibilityListFile FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaEligibilityListFile.FromRawUnchecked(rawData);
}
