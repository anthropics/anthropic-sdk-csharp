using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The credential is read-only: it is changed in claude.ai.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaCredentialReadOnlyErrorDetails,
        BetaCredentialReadOnlyErrorDetailsFromRaw
    >)
)]
public sealed record class BetaCredentialReadOnlyErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("credential_read_only")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaCredentialReadOnlyErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("credential_read_only");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaCredentialReadOnlyErrorDetails(
        BetaCredentialReadOnlyErrorDetails betaCredentialReadOnlyErrorDetails
    )
        : base(betaCredentialReadOnlyErrorDetails) { }
#pragma warning restore CS8618

    public BetaCredentialReadOnlyErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("credential_read_only");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaCredentialReadOnlyErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaCredentialReadOnlyErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaCredentialReadOnlyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaCredentialReadOnlyErrorDetailsFromRaw : IFromRawJson<BetaCredentialReadOnlyErrorDetails>
{
    /// <inheritdoc/>
    public BetaCredentialReadOnlyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaCredentialReadOnlyErrorDetails.FromRawUnchecked(rawData);
}
