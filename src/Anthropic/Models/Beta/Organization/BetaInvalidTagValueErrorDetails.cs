using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization;

/// <summary>
/// A tag value is not a string of 1 to 256 characters with no leading or trailing
/// whitespace, no `anthropic:` prefix in any letter case, and no control, line-break,
/// invisible or blank-looking characters. A project's tags also take `null`, which
/// removes a key's value.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaInvalidTagValueErrorDetails,
        BetaInvalidTagValueErrorDetailsFromRaw
    >)
)]
public sealed record class BetaInvalidTagValueErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("invalid_tag_value")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaInvalidTagValueErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("invalid_tag_value");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaInvalidTagValueErrorDetails(
        BetaInvalidTagValueErrorDetails betaInvalidTagValueErrorDetails
    )
        : base(betaInvalidTagValueErrorDetails) { }
#pragma warning restore CS8618

    public BetaInvalidTagValueErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("invalid_tag_value");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaInvalidTagValueErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaInvalidTagValueErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaInvalidTagValueErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaInvalidTagValueErrorDetailsFromRaw : IFromRawJson<BetaInvalidTagValueErrorDetails>
{
    /// <inheritdoc/>
    public BetaInvalidTagValueErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaInvalidTagValueErrorDetails.FromRawUnchecked(rawData);
}
