using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key accepts any value except the archived values on its list, and this
/// is one of them, so only a project that already has it can keep it. Use another value.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaTagValueArchivedErrorDetails,
        BetaTagValueArchivedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaTagValueArchivedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("tag_value_archived")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaTagValueArchivedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("tag_value_archived");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaTagValueArchivedErrorDetails(
        BetaTagValueArchivedErrorDetails betaTagValueArchivedErrorDetails
    )
        : base(betaTagValueArchivedErrorDetails) { }
#pragma warning restore CS8618

    public BetaTagValueArchivedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("tag_value_archived");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaTagValueArchivedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaTagValueArchivedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaTagValueArchivedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaTagValueArchivedErrorDetailsFromRaw : IFromRawJson<BetaTagValueArchivedErrorDetails>
{
    /// <inheritdoc/>
    public BetaTagValueArchivedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaTagValueArchivedErrorDetails.FromRawUnchecked(rawData);
}
