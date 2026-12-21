using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// Another credential of the Bundle has the same `allowed_hosts` and `path_prefixes`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaCredentialAlreadyExistsErrorDetails,
        BetaCredentialAlreadyExistsErrorDetailsFromRaw
    >)
)]
public sealed record class BetaCredentialAlreadyExistsErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("credential_already_exists")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaCredentialAlreadyExistsErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("credential_already_exists");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaCredentialAlreadyExistsErrorDetails(
        BetaCredentialAlreadyExistsErrorDetails betaCredentialAlreadyExistsErrorDetails
    )
        : base(betaCredentialAlreadyExistsErrorDetails) { }
#pragma warning restore CS8618

    public BetaCredentialAlreadyExistsErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("credential_already_exists");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaCredentialAlreadyExistsErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaCredentialAlreadyExistsErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaCredentialAlreadyExistsErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaCredentialAlreadyExistsErrorDetails(string credentialID)
        : this()
    {
        this.CredentialID = credentialID;
    }
}

class BetaCredentialAlreadyExistsErrorDetailsFromRaw
    : IFromRawJson<BetaCredentialAlreadyExistsErrorDetails>
{
    /// <inheritdoc/>
    public BetaCredentialAlreadyExistsErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaCredentialAlreadyExistsErrorDetails.FromRawUnchecked(rawData);
}
