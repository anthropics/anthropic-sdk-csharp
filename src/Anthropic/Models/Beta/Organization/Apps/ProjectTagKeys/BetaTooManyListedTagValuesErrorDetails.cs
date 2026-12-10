using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key already has the maximum number of active values on its list. Archive
/// values in claude.ai's settings first.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaTooManyListedTagValuesErrorDetails,
        BetaTooManyListedTagValuesErrorDetailsFromRaw
    >)
)]
public sealed record class BetaTooManyListedTagValuesErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("too_many_listed_tag_values")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaTooManyListedTagValuesErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("too_many_listed_tag_values");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaTooManyListedTagValuesErrorDetails(
        BetaTooManyListedTagValuesErrorDetails betaTooManyListedTagValuesErrorDetails
    )
        : base(betaTooManyListedTagValuesErrorDetails) { }
#pragma warning restore CS8618

    public BetaTooManyListedTagValuesErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("too_many_listed_tag_values");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaTooManyListedTagValuesErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaTooManyListedTagValuesErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaTooManyListedTagValuesErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaTooManyListedTagValuesErrorDetailsFromRaw
    : IFromRawJson<BetaTooManyListedTagValuesErrorDetails>
{
    /// <inheritdoc/>
    public BetaTooManyListedTagValuesErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaTooManyListedTagValuesErrorDetails.FromRawUnchecked(rawData);
}
