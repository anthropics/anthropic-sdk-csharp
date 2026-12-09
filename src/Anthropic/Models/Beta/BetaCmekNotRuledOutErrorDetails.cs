using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The request is not supported for an organization that may use customer-managed
/// encryption keys.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaCmekNotRuledOutErrorDetails,
        BetaCmekNotRuledOutErrorDetailsFromRaw
    >)
)]
public sealed record class BetaCmekNotRuledOutErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("cmek_not_ruled_out")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaCmekNotRuledOutErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("cmek_not_ruled_out");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaCmekNotRuledOutErrorDetails(
        BetaCmekNotRuledOutErrorDetails betaCmekNotRuledOutErrorDetails
    )
        : base(betaCmekNotRuledOutErrorDetails) { }
#pragma warning restore CS8618

    public BetaCmekNotRuledOutErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("cmek_not_ruled_out");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaCmekNotRuledOutErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaCmekNotRuledOutErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaCmekNotRuledOutErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaCmekNotRuledOutErrorDetailsFromRaw : IFromRawJson<BetaCmekNotRuledOutErrorDetails>
{
    /// <inheritdoc/>
    public BetaCmekNotRuledOutErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaCmekNotRuledOutErrorDetails.FromRawUnchecked(rawData);
}
