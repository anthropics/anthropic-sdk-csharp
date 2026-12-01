using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// An IAM role.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaManagedAgentsRoleActor, BetaManagedAgentsRoleActorFromRaw>)
)]
public sealed record class BetaManagedAgentsRoleActor : JsonModel
{
    /// <summary>
    /// The IAM role's ARN.
    /// </summary>
    public required string Arn
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("arn");
        }
        init { this._rawData.Set("arn", value); }
    }

    /// <summary>
    /// The IAM role's unique ID.
    /// </summary>
    public required string RoleID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("role_id");
        }
        init { this._rawData.Set("role_id", value); }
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
        _ = this.Arn;
        _ = this.RoleID;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("role_actor")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsRoleActor()
    {
        this.Type = JsonSerializer.SerializeToElement("role_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsRoleActor(BetaManagedAgentsRoleActor betaManagedAgentsRoleActor)
        : base(betaManagedAgentsRoleActor) { }
#pragma warning restore CS8618

    public BetaManagedAgentsRoleActor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("role_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsRoleActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsRoleActorFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsRoleActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsRoleActorFromRaw : IFromRawJson<BetaManagedAgentsRoleActor>
{
    /// <inheritdoc/>
    public BetaManagedAgentsRoleActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsRoleActor.FromRawUnchecked(rawData);
}
