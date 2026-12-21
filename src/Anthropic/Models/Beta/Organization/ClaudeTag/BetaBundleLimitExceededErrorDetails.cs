using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// The organization has reached the limit on Bundles.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaBundleLimitExceededErrorDetails,
        BetaBundleLimitExceededErrorDetailsFromRaw
    >)
)]
public sealed record class BetaBundleLimitExceededErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("bundle_limit_exceeded")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaBundleLimitExceededErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("bundle_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaBundleLimitExceededErrorDetails(
        BetaBundleLimitExceededErrorDetails betaBundleLimitExceededErrorDetails
    )
        : base(betaBundleLimitExceededErrorDetails) { }
#pragma warning restore CS8618

    public BetaBundleLimitExceededErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("bundle_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaBundleLimitExceededErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaBundleLimitExceededErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaBundleLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaBundleLimitExceededErrorDetailsFromRaw : IFromRawJson<BetaBundleLimitExceededErrorDetails>
{
    /// <inheritdoc/>
    public BetaBundleLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaBundleLimitExceededErrorDetails.FromRawUnchecked(rawData);
}
