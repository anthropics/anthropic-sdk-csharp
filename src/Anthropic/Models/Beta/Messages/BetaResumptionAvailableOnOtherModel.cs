using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// This refusal has a token for another model.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaResumptionAvailableOnOtherModel,
        BetaResumptionAvailableOnOtherModelFromRaw
    >)
)]
public sealed record class BetaResumptionAvailableOnOtherModel : JsonModel
{
    /// <summary>
    /// Opaque token that lets another model take over the turn. Send the request
    /// again with `model` set to a permitted fallback target of the model that refused,
    /// without `fallbacks`, and with `resumption` set to `{"type": "enabled", "token":
    /// "..."}`, using this value as the token. To continue the turn, end `messages`
    /// in all of the complete blocks of the turn. To start again, send none of them.
    /// The token expires 5 minutes after the refusal.
    /// </summary>
    public required string Token
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("token");
        }
        init { this._rawData.Set("token", value); }
    }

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
        _ = this.Token;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("available_on_other_model")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaResumptionAvailableOnOtherModel()
    {
        this.Type = JsonSerializer.SerializeToElement("available_on_other_model");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaResumptionAvailableOnOtherModel(
        BetaResumptionAvailableOnOtherModel betaResumptionAvailableOnOtherModel
    )
        : base(betaResumptionAvailableOnOtherModel) { }
#pragma warning restore CS8618

    public BetaResumptionAvailableOnOtherModel(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("available_on_other_model");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaResumptionAvailableOnOtherModel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaResumptionAvailableOnOtherModelFromRaw.FromRawUnchecked"/>
    public static BetaResumptionAvailableOnOtherModel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaResumptionAvailableOnOtherModel(string token)
        : this()
    {
        this.Token = token;
    }
}

class BetaResumptionAvailableOnOtherModelFromRaw : IFromRawJson<BetaResumptionAvailableOnOtherModel>
{
    /// <inheritdoc/>
    public BetaResumptionAvailableOnOtherModel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaResumptionAvailableOnOtherModel.FromRawUnchecked(rawData);
}
