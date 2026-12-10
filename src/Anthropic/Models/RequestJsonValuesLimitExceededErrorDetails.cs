using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// The request body holds more JSON values than the limit. Each string, number, boolean,
/// null, array and object counts, at any depth; object keys do not. Send a request
/// with fewer values.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        RequestJsonValuesLimitExceededErrorDetails,
        RequestJsonValuesLimitExceededErrorDetailsFromRaw
    >)
)]
public sealed record class RequestJsonValuesLimitExceededErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("request_json_values_limit_exceeded")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public RequestJsonValuesLimitExceededErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("request_json_values_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RequestJsonValuesLimitExceededErrorDetails(
        RequestJsonValuesLimitExceededErrorDetails requestJsonValuesLimitExceededErrorDetails
    )
        : base(requestJsonValuesLimitExceededErrorDetails) { }
#pragma warning restore CS8618

    public RequestJsonValuesLimitExceededErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("request_json_values_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RequestJsonValuesLimitExceededErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RequestJsonValuesLimitExceededErrorDetailsFromRaw.FromRawUnchecked"/>
    public static RequestJsonValuesLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RequestJsonValuesLimitExceededErrorDetailsFromRaw
    : IFromRawJson<RequestJsonValuesLimitExceededErrorDetails>
{
    /// <inheritdoc/>
    public RequestJsonValuesLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => RequestJsonValuesLimitExceededErrorDetails.FromRawUnchecked(rawData);
}
