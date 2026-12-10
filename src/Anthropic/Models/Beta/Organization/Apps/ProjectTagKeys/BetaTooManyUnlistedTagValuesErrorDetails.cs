using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key accepts any value and has reached its limit of different values that
/// are not on its list. Use a value it has had before, use another tag key, or have
/// an owner switch it to a list in claude.ai's settings and add the value to the list.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaTooManyUnlistedTagValuesErrorDetails,
        BetaTooManyUnlistedTagValuesErrorDetailsFromRaw
    >)
)]
public sealed record class BetaTooManyUnlistedTagValuesErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("too_many_unlisted_tag_values")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaTooManyUnlistedTagValuesErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("too_many_unlisted_tag_values");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaTooManyUnlistedTagValuesErrorDetails(
        BetaTooManyUnlistedTagValuesErrorDetails betaTooManyUnlistedTagValuesErrorDetails
    )
        : base(betaTooManyUnlistedTagValuesErrorDetails) { }
#pragma warning restore CS8618

    public BetaTooManyUnlistedTagValuesErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("too_many_unlisted_tag_values");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaTooManyUnlistedTagValuesErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaTooManyUnlistedTagValuesErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaTooManyUnlistedTagValuesErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaTooManyUnlistedTagValuesErrorDetailsFromRaw
    : IFromRawJson<BetaTooManyUnlistedTagValuesErrorDetails>
{
    /// <inheritdoc/>
    public BetaTooManyUnlistedTagValuesErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaTooManyUnlistedTagValuesErrorDetails.FromRawUnchecked(rawData);
}
