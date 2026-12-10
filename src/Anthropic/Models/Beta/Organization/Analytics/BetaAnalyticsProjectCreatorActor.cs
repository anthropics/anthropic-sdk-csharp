using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Analytics;

/// <summary>
/// The user who created the project, identified by user ID and email address.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaAnalyticsProjectCreatorActor,
        BetaAnalyticsProjectCreatorActorFromRaw
    >)
)]
public sealed record class BetaAnalyticsProjectCreatorActor : JsonModel
{
    /// <summary>
    /// Email address of the user
    /// </summary>
    public required string EmailAddress
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("email_address");
        }
        init { this._rawData.Set("email_address", value); }
    }

    /// <summary>
    /// Actor type. Always `user_actor`.
    /// </summary>
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Tagged user identifier (e.g. `user_...`)
    /// </summary>
    public required string UserID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("user_id");
        }
        init { this._rawData.Set("user_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.EmailAddress;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("user_actor")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UserID;
    }

    public BetaAnalyticsProjectCreatorActor()
    {
        this.Type = JsonSerializer.SerializeToElement("user_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaAnalyticsProjectCreatorActor(
        BetaAnalyticsProjectCreatorActor betaAnalyticsProjectCreatorActor
    )
        : base(betaAnalyticsProjectCreatorActor) { }
#pragma warning restore CS8618

    public BetaAnalyticsProjectCreatorActor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaAnalyticsProjectCreatorActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaAnalyticsProjectCreatorActorFromRaw.FromRawUnchecked"/>
    public static BetaAnalyticsProjectCreatorActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaAnalyticsProjectCreatorActorFromRaw : IFromRawJson<BetaAnalyticsProjectCreatorActor>
{
    /// <inheritdoc/>
    public BetaAnalyticsProjectCreatorActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaAnalyticsProjectCreatorActor.FromRawUnchecked(rawData);
}
