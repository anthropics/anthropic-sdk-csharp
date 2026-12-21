using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The request includes a host that no credential may reach.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaCredentialHostNotAllowedErrorDetails,
        BetaCredentialHostNotAllowedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaCredentialHostNotAllowedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("credential_host_not_allowed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaCredentialHostNotAllowedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("credential_host_not_allowed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaCredentialHostNotAllowedErrorDetails(
        BetaCredentialHostNotAllowedErrorDetails betaCredentialHostNotAllowedErrorDetails
    )
        : base(betaCredentialHostNotAllowedErrorDetails) { }
#pragma warning restore CS8618

    public BetaCredentialHostNotAllowedErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("credential_host_not_allowed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaCredentialHostNotAllowedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaCredentialHostNotAllowedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaCredentialHostNotAllowedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaCredentialHostNotAllowedErrorDetailsFromRaw
    : IFromRawJson<BetaCredentialHostNotAllowedErrorDetails>
{
    /// <inheritdoc/>
    public BetaCredentialHostNotAllowedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaCredentialHostNotAllowedErrorDetails.FromRawUnchecked(rawData);
}
