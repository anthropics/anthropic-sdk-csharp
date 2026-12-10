using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key is archived. Values cannot be added to it, and a project's value for
/// it can only be removed or sent back unchanged.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaTagKeyArchivedErrorDetails,
        BetaTagKeyArchivedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaTagKeyArchivedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("tag_key_archived")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaTagKeyArchivedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("tag_key_archived");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaTagKeyArchivedErrorDetails(
        BetaTagKeyArchivedErrorDetails betaTagKeyArchivedErrorDetails
    )
        : base(betaTagKeyArchivedErrorDetails) { }
#pragma warning restore CS8618

    public BetaTagKeyArchivedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("tag_key_archived");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaTagKeyArchivedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaTagKeyArchivedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaTagKeyArchivedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaTagKeyArchivedErrorDetailsFromRaw : IFromRawJson<BetaTagKeyArchivedErrorDetails>
{
    /// <inheritdoc/>
    public BetaTagKeyArchivedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaTagKeyArchivedErrorDetails.FromRawUnchecked(rawData);
}
