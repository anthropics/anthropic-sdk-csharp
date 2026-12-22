using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The model's output didn't match your schema.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaSchemaEnforcementFailedStopDetails,
        BetaSchemaEnforcementFailedStopDetailsFromRaw
    >)
)]
public sealed record class BetaSchemaEnforcementFailedStopDetails : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("schema_enforcement_failed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaSchemaEnforcementFailedStopDetails()
    {
        this.Type = JsonSerializer.SerializeToElement("schema_enforcement_failed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaSchemaEnforcementFailedStopDetails(
        BetaSchemaEnforcementFailedStopDetails betaSchemaEnforcementFailedStopDetails
    )
        : base(betaSchemaEnforcementFailedStopDetails) { }
#pragma warning restore CS8618

    public BetaSchemaEnforcementFailedStopDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("schema_enforcement_failed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaSchemaEnforcementFailedStopDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaSchemaEnforcementFailedStopDetailsFromRaw.FromRawUnchecked"/>
    public static BetaSchemaEnforcementFailedStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaSchemaEnforcementFailedStopDetailsFromRaw
    : IFromRawJson<BetaSchemaEnforcementFailedStopDetails>
{
    /// <inheritdoc/>
    public BetaSchemaEnforcementFailedStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaSchemaEnforcementFailedStopDetails.FromRawUnchecked(rawData);
}
