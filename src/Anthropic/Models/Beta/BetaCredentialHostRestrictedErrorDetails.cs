using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The organization has a network rule that blocks requests to a host in the request
/// or requires approval for them.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaCredentialHostRestrictedErrorDetails,
        BetaCredentialHostRestrictedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaCredentialHostRestrictedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("credential_host_restricted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaCredentialHostRestrictedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("credential_host_restricted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaCredentialHostRestrictedErrorDetails(
        BetaCredentialHostRestrictedErrorDetails betaCredentialHostRestrictedErrorDetails
    )
        : base(betaCredentialHostRestrictedErrorDetails) { }
#pragma warning restore CS8618

    public BetaCredentialHostRestrictedErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("credential_host_restricted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaCredentialHostRestrictedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaCredentialHostRestrictedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaCredentialHostRestrictedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaCredentialHostRestrictedErrorDetailsFromRaw
    : IFromRawJson<BetaCredentialHostRestrictedErrorDetails>
{
    /// <inheritdoc/>
    public BetaCredentialHostRestrictedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaCredentialHostRestrictedErrorDetails.FromRawUnchecked(rawData);
}
