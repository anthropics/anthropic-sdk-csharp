using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// The request sets no `inference_geo`, and its workspace has no default inference
/// geo that the request can use. Set `inference_geo` on the request, or set the
/// workspace's default.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InferenceGeoRequiredErrorDetails,
        InferenceGeoRequiredErrorDetailsFromRaw
    >)
)]
public sealed record class InferenceGeoRequiredErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("inference_geo_required")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public InferenceGeoRequiredErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("inference_geo_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InferenceGeoRequiredErrorDetails(
        InferenceGeoRequiredErrorDetails inferenceGeoRequiredErrorDetails
    )
        : base(inferenceGeoRequiredErrorDetails) { }
#pragma warning restore CS8618

    public InferenceGeoRequiredErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("inference_geo_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InferenceGeoRequiredErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InferenceGeoRequiredErrorDetailsFromRaw.FromRawUnchecked"/>
    public static InferenceGeoRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InferenceGeoRequiredErrorDetailsFromRaw : IFromRawJson<InferenceGeoRequiredErrorDetails>
{
    /// <inheritdoc/>
    public InferenceGeoRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InferenceGeoRequiredErrorDetails.FromRawUnchecked(rawData);
}
