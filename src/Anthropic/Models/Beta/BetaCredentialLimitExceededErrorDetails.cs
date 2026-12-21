using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The Bundle holds as many credentials as it can. Only a create returns this.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaCredentialLimitExceededErrorDetails,
        BetaCredentialLimitExceededErrorDetailsFromRaw
    >)
)]
public sealed record class BetaCredentialLimitExceededErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("credential_limit_exceeded")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaCredentialLimitExceededErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("credential_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaCredentialLimitExceededErrorDetails(
        BetaCredentialLimitExceededErrorDetails betaCredentialLimitExceededErrorDetails
    )
        : base(betaCredentialLimitExceededErrorDetails) { }
#pragma warning restore CS8618

    public BetaCredentialLimitExceededErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("credential_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaCredentialLimitExceededErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaCredentialLimitExceededErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaCredentialLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaCredentialLimitExceededErrorDetailsFromRaw
    : IFromRawJson<BetaCredentialLimitExceededErrorDetails>
{
    /// <inheritdoc/>
    public BetaCredentialLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaCredentialLimitExceededErrorDetails.FromRawUnchecked(rawData);
}
