using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// The update adds an entry, and the request or the Bundle would hold more than the limit.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaRepositoryLimitExceededErrorDetails,
        BetaRepositoryLimitExceededErrorDetailsFromRaw
    >)
)]
public sealed record class BetaRepositoryLimitExceededErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("repository_limit_exceeded")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaRepositoryLimitExceededErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("repository_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaRepositoryLimitExceededErrorDetails(
        BetaRepositoryLimitExceededErrorDetails betaRepositoryLimitExceededErrorDetails
    )
        : base(betaRepositoryLimitExceededErrorDetails) { }
#pragma warning restore CS8618

    public BetaRepositoryLimitExceededErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("repository_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaRepositoryLimitExceededErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaRepositoryLimitExceededErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaRepositoryLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaRepositoryLimitExceededErrorDetailsFromRaw
    : IFromRawJson<BetaRepositoryLimitExceededErrorDetails>
{
    /// <inheritdoc/>
    public BetaRepositoryLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaRepositoryLimitExceededErrorDetails.FromRawUnchecked(rawData);
}
