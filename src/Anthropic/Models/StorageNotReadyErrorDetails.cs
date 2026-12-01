using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// This workspace isn't ready yet: it's still being connected to its storage. Try
/// again in a few minutes.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<StorageNotReadyErrorDetails, StorageNotReadyErrorDetailsFromRaw>)
)]
public sealed record class StorageNotReadyErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("storage_not_ready")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public StorageNotReadyErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("storage_not_ready");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public StorageNotReadyErrorDetails(StorageNotReadyErrorDetails storageNotReadyErrorDetails)
        : base(storageNotReadyErrorDetails) { }
#pragma warning restore CS8618

    public StorageNotReadyErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("storage_not_ready");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    StorageNotReadyErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="StorageNotReadyErrorDetailsFromRaw.FromRawUnchecked"/>
    public static StorageNotReadyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class StorageNotReadyErrorDetailsFromRaw : IFromRawJson<StorageNotReadyErrorDetails>
{
    /// <inheritdoc/>
    public StorageNotReadyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => StorageNotReadyErrorDetails.FromRawUnchecked(rawData);
}
