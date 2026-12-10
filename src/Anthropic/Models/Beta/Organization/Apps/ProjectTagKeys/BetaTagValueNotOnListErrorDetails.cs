using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key accepts only its active listed values, or the value the project already
/// has. Add the value to the list first; an archived value must be made active again
/// in claude.ai's settings.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaTagValueNotOnListErrorDetails,
        BetaTagValueNotOnListErrorDetailsFromRaw
    >)
)]
public sealed record class BetaTagValueNotOnListErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("tag_value_not_on_list")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaTagValueNotOnListErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("tag_value_not_on_list");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaTagValueNotOnListErrorDetails(
        BetaTagValueNotOnListErrorDetails betaTagValueNotOnListErrorDetails
    )
        : base(betaTagValueNotOnListErrorDetails) { }
#pragma warning restore CS8618

    public BetaTagValueNotOnListErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("tag_value_not_on_list");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaTagValueNotOnListErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaTagValueNotOnListErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaTagValueNotOnListErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaTagValueNotOnListErrorDetailsFromRaw : IFromRawJson<BetaTagValueNotOnListErrorDetails>
{
    /// <inheritdoc/>
    public BetaTagValueNotOnListErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaTagValueNotOnListErrorDetails.FromRawUnchecked(rawData);
}
