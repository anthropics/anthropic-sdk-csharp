using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// The Bundle holds as many Bundle Domains as it can. Only a create returns this.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaDomainLimitExceededErrorDetails,
        BetaDomainLimitExceededErrorDetailsFromRaw
    >)
)]
public sealed record class BetaDomainLimitExceededErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("domain_limit_exceeded")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaDomainLimitExceededErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("domain_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaDomainLimitExceededErrorDetails(
        BetaDomainLimitExceededErrorDetails betaDomainLimitExceededErrorDetails
    )
        : base(betaDomainLimitExceededErrorDetails) { }
#pragma warning restore CS8618

    public BetaDomainLimitExceededErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("domain_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaDomainLimitExceededErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaDomainLimitExceededErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaDomainLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaDomainLimitExceededErrorDetailsFromRaw : IFromRawJson<BetaDomainLimitExceededErrorDetails>
{
    /// <inheritdoc/>
    public BetaDomainLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaDomainLimitExceededErrorDetails.FromRawUnchecked(rawData);
}
