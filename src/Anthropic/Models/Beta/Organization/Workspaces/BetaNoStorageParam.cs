using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Workspaces;

/// <summary>
/// The organization's zero data retention applies. For `safeguards_storage` only.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaNoStorageParam, BetaNoStorageParamFromRaw>))]
public sealed record class BetaNoStorageParam : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("none")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaNoStorageParam()
    {
        this.Type = JsonSerializer.SerializeToElement("none");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaNoStorageParam(BetaNoStorageParam betaNoStorageParam)
        : base(betaNoStorageParam) { }
#pragma warning restore CS8618

    public BetaNoStorageParam(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("none");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaNoStorageParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaNoStorageParamFromRaw.FromRawUnchecked"/>
    public static BetaNoStorageParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaNoStorageParamFromRaw : IFromRawJson<BetaNoStorageParam>
{
    /// <inheritdoc/>
    public BetaNoStorageParam FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaNoStorageParam.FromRawUnchecked(rawData);
}
