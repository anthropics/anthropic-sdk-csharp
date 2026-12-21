using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The turn filled the model's context window.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaModelContextWindowExceededStopDetails,
        BetaModelContextWindowExceededStopDetailsFromRaw
    >)
)]
public sealed record class BetaModelContextWindowExceededStopDetails : JsonModel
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
                JsonSerializer.SerializeToElement("model_context_window_exceeded")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaModelContextWindowExceededStopDetails()
    {
        this.Type = JsonSerializer.SerializeToElement("model_context_window_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaModelContextWindowExceededStopDetails(
        BetaModelContextWindowExceededStopDetails betaModelContextWindowExceededStopDetails
    )
        : base(betaModelContextWindowExceededStopDetails) { }
#pragma warning restore CS8618

    public BetaModelContextWindowExceededStopDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("model_context_window_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaModelContextWindowExceededStopDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaModelContextWindowExceededStopDetailsFromRaw.FromRawUnchecked"/>
    public static BetaModelContextWindowExceededStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaModelContextWindowExceededStopDetailsFromRaw
    : IFromRawJson<BetaModelContextWindowExceededStopDetails>
{
    /// <inheritdoc/>
    public BetaModelContextWindowExceededStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaModelContextWindowExceededStopDetails.FromRawUnchecked(rawData);
}
