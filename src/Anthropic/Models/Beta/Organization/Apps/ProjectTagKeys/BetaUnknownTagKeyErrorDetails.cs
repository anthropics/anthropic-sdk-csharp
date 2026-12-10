using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// A key in `tags` does not exactly match the name of one of the organization's tag
/// keys (case-sensitive).
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaUnknownTagKeyErrorDetails, BetaUnknownTagKeyErrorDetailsFromRaw>)
)]
public sealed record class BetaUnknownTagKeyErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("unknown_tag_key")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaUnknownTagKeyErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("unknown_tag_key");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaUnknownTagKeyErrorDetails(
        BetaUnknownTagKeyErrorDetails betaUnknownTagKeyErrorDetails
    )
        : base(betaUnknownTagKeyErrorDetails) { }
#pragma warning restore CS8618

    public BetaUnknownTagKeyErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("unknown_tag_key");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaUnknownTagKeyErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaUnknownTagKeyErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaUnknownTagKeyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaUnknownTagKeyErrorDetailsFromRaw : IFromRawJson<BetaUnknownTagKeyErrorDetails>
{
    /// <inheritdoc/>
    public BetaUnknownTagKeyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaUnknownTagKeyErrorDetails.FromRawUnchecked(rawData);
}
