using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization;

/// <summary>
/// The organization must accept legal terms each time it enables a connector, which
/// only a signed-in owner can do, so the connector cannot be enabled through this
/// API. An owner who enables it in claude.ai approves the Connector Request.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaLegalAttestationRequiredErrorDetails,
        BetaLegalAttestationRequiredErrorDetailsFromRaw
    >)
)]
public sealed record class BetaLegalAttestationRequiredErrorDetails : JsonModel
{
    public JsonElement ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("error_code");
        }
        init { this._rawData.Set("error_code", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("legal_attestation_required")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaLegalAttestationRequiredErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("legal_attestation_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaLegalAttestationRequiredErrorDetails(
        BetaLegalAttestationRequiredErrorDetails betaLegalAttestationRequiredErrorDetails
    )
        : base(betaLegalAttestationRequiredErrorDetails) { }
#pragma warning restore CS8618

    public BetaLegalAttestationRequiredErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("legal_attestation_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaLegalAttestationRequiredErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaLegalAttestationRequiredErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaLegalAttestationRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaLegalAttestationRequiredErrorDetailsFromRaw
    : IFromRawJson<BetaLegalAttestationRequiredErrorDetails>
{
    /// <inheritdoc/>
    public BetaLegalAttestationRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaLegalAttestationRequiredErrorDetails.FromRawUnchecked(rawData);
}
