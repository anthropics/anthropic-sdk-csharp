using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// This stop has no token.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaResumptionUnavailable, BetaResumptionUnavailableFromRaw>)
)]
public sealed record class BetaResumptionUnavailable : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("unavailable")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaResumptionUnavailable()
    {
        this.Type = JsonSerializer.SerializeToElement("unavailable");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaResumptionUnavailable(BetaResumptionUnavailable betaResumptionUnavailable)
        : base(betaResumptionUnavailable) { }
#pragma warning restore CS8618

    public BetaResumptionUnavailable(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("unavailable");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaResumptionUnavailable(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaResumptionUnavailableFromRaw.FromRawUnchecked"/>
    public static BetaResumptionUnavailable FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaResumptionUnavailableFromRaw : IFromRawJson<BetaResumptionUnavailable>
{
    /// <inheritdoc/>
    public BetaResumptionUnavailable FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaResumptionUnavailable.FromRawUnchecked(rawData);
}
