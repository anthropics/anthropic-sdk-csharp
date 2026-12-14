using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// An IAM user.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaManagedAgentsIamUserActor, BetaManagedAgentsIamUserActorFromRaw>)
)]
public sealed record class BetaManagedAgentsIamUserActor : JsonModel
{
    /// <summary>
    /// The IAM user's ARN at the time of the request. Renaming the user changes
    /// its ARN and not its ID.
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
    /// The IAM user's unique ID.
    /// </summary>
    public required string IamUserID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("iam_user_id");
        }
        init { this._rawData.Set("iam_user_id", value); }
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
        _ = this.IamUserID;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("iam_user_actor")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsIamUserActor()
    {
        this.Type = JsonSerializer.SerializeToElement("iam_user_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsIamUserActor(
        BetaManagedAgentsIamUserActor betaManagedAgentsIamUserActor
    )
        : base(betaManagedAgentsIamUserActor) { }
#pragma warning restore CS8618

    public BetaManagedAgentsIamUserActor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("iam_user_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsIamUserActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsIamUserActorFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsIamUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsIamUserActorFromRaw : IFromRawJson<BetaManagedAgentsIamUserActor>
{
    /// <inheritdoc/>
    public BetaManagedAgentsIamUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsIamUserActor.FromRawUnchecked(rawData);
}
