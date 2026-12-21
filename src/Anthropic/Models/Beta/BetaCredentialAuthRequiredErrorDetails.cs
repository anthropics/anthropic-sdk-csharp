using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The update lets the credential match a request that it did not match before,
/// or changes a setting in `auth`, and leaves the secret out.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaCredentialAuthRequiredErrorDetails,
        BetaCredentialAuthRequiredErrorDetailsFromRaw
    >)
)]
public sealed record class BetaCredentialAuthRequiredErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("credential_auth_required")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaCredentialAuthRequiredErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("credential_auth_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaCredentialAuthRequiredErrorDetails(
        BetaCredentialAuthRequiredErrorDetails betaCredentialAuthRequiredErrorDetails
    )
        : base(betaCredentialAuthRequiredErrorDetails) { }
#pragma warning restore CS8618

    public BetaCredentialAuthRequiredErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("credential_auth_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaCredentialAuthRequiredErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaCredentialAuthRequiredErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaCredentialAuthRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaCredentialAuthRequiredErrorDetailsFromRaw
    : IFromRawJson<BetaCredentialAuthRequiredErrorDetails>
{
    /// <inheritdoc/>
    public BetaCredentialAuthRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaCredentialAuthRequiredErrorDetails.FromRawUnchecked(rawData);
}
