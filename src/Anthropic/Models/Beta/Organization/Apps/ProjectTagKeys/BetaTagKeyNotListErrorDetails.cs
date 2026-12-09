using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key accepts any value, so this API does not list its values or add values
/// to it. An owner can switch it to a list in claude.ai's settings.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaTagKeyNotListErrorDetails, BetaTagKeyNotListErrorDetailsFromRaw>)
)]
public sealed record class BetaTagKeyNotListErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("tag_key_not_list")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaTagKeyNotListErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("tag_key_not_list");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaTagKeyNotListErrorDetails(
        BetaTagKeyNotListErrorDetails betaTagKeyNotListErrorDetails
    )
        : base(betaTagKeyNotListErrorDetails) { }
#pragma warning restore CS8618

    public BetaTagKeyNotListErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("tag_key_not_list");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaTagKeyNotListErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaTagKeyNotListErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaTagKeyNotListErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaTagKeyNotListErrorDetailsFromRaw : IFromRawJson<BetaTagKeyNotListErrorDetails>
{
    /// <inheritdoc/>
    public BetaTagKeyNotListErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaTagKeyNotListErrorDetails.FromRawUnchecked(rawData);
}
