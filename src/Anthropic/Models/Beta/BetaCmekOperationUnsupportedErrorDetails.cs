using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The request is not supported for an organization that uses customer-managed encryption keys.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaCmekOperationUnsupportedErrorDetails,
        BetaCmekOperationUnsupportedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaCmekOperationUnsupportedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("cmek_operation_unsupported")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaCmekOperationUnsupportedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("cmek_operation_unsupported");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaCmekOperationUnsupportedErrorDetails(
        BetaCmekOperationUnsupportedErrorDetails betaCmekOperationUnsupportedErrorDetails
    )
        : base(betaCmekOperationUnsupportedErrorDetails) { }
#pragma warning restore CS8618

    public BetaCmekOperationUnsupportedErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("cmek_operation_unsupported");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaCmekOperationUnsupportedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaCmekOperationUnsupportedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaCmekOperationUnsupportedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaCmekOperationUnsupportedErrorDetailsFromRaw
    : IFromRawJson<BetaCmekOperationUnsupportedErrorDetails>
{
    /// <inheritdoc/>
    public BetaCmekOperationUnsupportedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaCmekOperationUnsupportedErrorDetails.FromRawUnchecked(rawData);
}
