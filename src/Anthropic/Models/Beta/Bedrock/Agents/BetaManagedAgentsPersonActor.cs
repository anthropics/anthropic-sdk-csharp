using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// A person who signed in through an identity provider.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaManagedAgentsPersonActor, BetaManagedAgentsPersonActorFromRaw>)
)]
public sealed record class BetaManagedAgentsPersonActor : JsonModel
{
    /// <summary>
    /// The person's identity provider.
    /// </summary>
    public required string Issuer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("issuer");
        }
        init { this._rawData.Set("issuer", value); }
    }

    /// <summary>
    /// The person's subject at that identity provider.
    /// </summary>
    public required string Subject
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("subject");
        }
        init { this._rawData.Set("subject", value); }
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
        _ = this.Issuer;
        _ = this.Subject;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("person_actor")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsPersonActor()
    {
        this.Type = JsonSerializer.SerializeToElement("person_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsPersonActor(BetaManagedAgentsPersonActor betaManagedAgentsPersonActor)
        : base(betaManagedAgentsPersonActor) { }
#pragma warning restore CS8618

    public BetaManagedAgentsPersonActor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("person_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsPersonActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsPersonActorFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsPersonActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsPersonActorFromRaw : IFromRawJson<BetaManagedAgentsPersonActor>
{
    /// <inheritdoc/>
    public BetaManagedAgentsPersonActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsPersonActor.FromRawUnchecked(rawData);
}
