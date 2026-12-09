using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// Remote sessions are not enabled for the organization.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaRemoteSessionsNotEnabledErrorDetails,
        BetaRemoteSessionsNotEnabledErrorDetailsFromRaw
    >)
)]
public sealed record class BetaRemoteSessionsNotEnabledErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("remote_sessions_not_enabled")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaRemoteSessionsNotEnabledErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("remote_sessions_not_enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaRemoteSessionsNotEnabledErrorDetails(
        BetaRemoteSessionsNotEnabledErrorDetails betaRemoteSessionsNotEnabledErrorDetails
    )
        : base(betaRemoteSessionsNotEnabledErrorDetails) { }
#pragma warning restore CS8618

    public BetaRemoteSessionsNotEnabledErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("remote_sessions_not_enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaRemoteSessionsNotEnabledErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaRemoteSessionsNotEnabledErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaRemoteSessionsNotEnabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaRemoteSessionsNotEnabledErrorDetailsFromRaw
    : IFromRawJson<BetaRemoteSessionsNotEnabledErrorDetails>
{
    /// <inheritdoc/>
    public BetaRemoteSessionsNotEnabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaRemoteSessionsNotEnabledErrorDetails.FromRawUnchecked(rawData);
}
