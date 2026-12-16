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
[JsonConverter(typeof(JsonModelConverter<BetaNoStorage, BetaNoStorageFromRaw>))]
public sealed record class BetaNoStorage : JsonModel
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

    public BetaNoStorage()
    {
        this.Type = JsonSerializer.SerializeToElement("none");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaNoStorage(BetaNoStorage betaNoStorage)
        : base(betaNoStorage) { }
#pragma warning restore CS8618

    public BetaNoStorage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("none");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaNoStorage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaNoStorageFromRaw.FromRawUnchecked"/>
    public static BetaNoStorage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaNoStorageFromRaw : IFromRawJson<BetaNoStorage>
{
    /// <inheritdoc/>
    public BetaNoStorage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaNoStorage.FromRawUnchecked(rawData);
}
