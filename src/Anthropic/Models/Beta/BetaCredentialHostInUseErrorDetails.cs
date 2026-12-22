using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// `allowed_hosts` covers a host that a read-only credential of the Bundle also covers.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaCredentialHostInUseErrorDetails,
        BetaCredentialHostInUseErrorDetailsFromRaw
    >)
)]
public sealed record class BetaCredentialHostInUseErrorDetails : JsonModel
{
    /// <summary>
    /// That credential's identifier, starting with `apc_`.
    /// </summary>
    public required string CredentialID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("credential_id");
        }
        init { this._rawData.Set("credential_id", value); }
    }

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
        _ = this.CredentialID;
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("credential_host_in_use")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaCredentialHostInUseErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("credential_host_in_use");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaCredentialHostInUseErrorDetails(
        BetaCredentialHostInUseErrorDetails betaCredentialHostInUseErrorDetails
    )
        : base(betaCredentialHostInUseErrorDetails) { }
#pragma warning restore CS8618

    public BetaCredentialHostInUseErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("credential_host_in_use");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaCredentialHostInUseErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaCredentialHostInUseErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaCredentialHostInUseErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaCredentialHostInUseErrorDetails(string credentialID)
        : this()
    {
        this.CredentialID = credentialID;
    }
}

class BetaCredentialHostInUseErrorDetailsFromRaw : IFromRawJson<BetaCredentialHostInUseErrorDetails>
{
    /// <inheritdoc/>
    public BetaCredentialHostInUseErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaCredentialHostInUseErrorDetails.FromRawUnchecked(rawData);
}
