using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// The root user of an AWS account.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsRootUserActor,
        BetaManagedAgentsRootUserActorFromRaw
    >)
)]
public sealed record class BetaManagedAgentsRootUserActor : JsonModel
{
    /// <summary>
    /// The root user's ARN.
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
        if (
            !JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("root_user_actor"))
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsRootUserActor()
    {
        this.Type = JsonSerializer.SerializeToElement("root_user_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsRootUserActor(
        BetaManagedAgentsRootUserActor betaManagedAgentsRootUserActor
    )
        : base(betaManagedAgentsRootUserActor) { }
#pragma warning restore CS8618

    public BetaManagedAgentsRootUserActor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("root_user_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsRootUserActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsRootUserActorFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsRootUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsRootUserActor(string arn)
        : this()
    {
        this.Arn = arn;
    }
}

class BetaManagedAgentsRootUserActorFromRaw : IFromRawJson<BetaManagedAgentsRootUserActor>
{
    /// <inheritdoc/>
    public BetaManagedAgentsRootUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsRootUserActor.FromRawUnchecked(rawData);
}
