using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ExternalStorage;

/// <summary>
/// Anthropic has no room for this External Storage at the moment. Contact your Anthropic
/// account team.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaStorageCapacityReachedErrorDetails,
        BetaStorageCapacityReachedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaStorageCapacityReachedErrorDetails : JsonModel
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

    /// <summary>
    /// The request field at fault.
    /// </summary>
    public required string Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("field");
        }
        init { this._rawData.Set("field", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("storage_capacity_reached")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Field;
    }

    public BetaStorageCapacityReachedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("storage_capacity_reached");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaStorageCapacityReachedErrorDetails(
        BetaStorageCapacityReachedErrorDetails betaStorageCapacityReachedErrorDetails
    )
        : base(betaStorageCapacityReachedErrorDetails) { }
#pragma warning restore CS8618

    public BetaStorageCapacityReachedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("storage_capacity_reached");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaStorageCapacityReachedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaStorageCapacityReachedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaStorageCapacityReachedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaStorageCapacityReachedErrorDetails(string field)
        : this()
    {
        this.Field = field;
    }
}

class BetaStorageCapacityReachedErrorDetailsFromRaw
    : IFromRawJson<BetaStorageCapacityReachedErrorDetails>
{
    /// <inheritdoc/>
    public BetaStorageCapacityReachedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaStorageCapacityReachedErrorDetails.FromRawUnchecked(rawData);
}
