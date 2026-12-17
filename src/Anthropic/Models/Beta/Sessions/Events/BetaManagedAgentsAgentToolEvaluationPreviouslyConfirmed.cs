using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// The client already approved this version of the MCP skill in this session. The
/// agent can read the skill, and evaluated_permission is "allow".
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed,
        BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmedFromRaw
    >)
)]
public sealed record class BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed : JsonModel
{
    /// <summary>
    /// The id of the `user.mcp_skill_confirmation` event that gave the approval.
    /// </summary>
    public required string ConfirmationID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("confirmation_id");
        }
        init { this._rawData.Set("confirmation_id", value); }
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
        _ = this.ConfirmationID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("previously_confirmed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed()
    {
        this.Type = JsonSerializer.SerializeToElement("previously_confirmed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed(
        BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed betaManagedAgentsAgentToolEvaluationPreviouslyConfirmed
    )
        : base(betaManagedAgentsAgentToolEvaluationPreviouslyConfirmed) { }
#pragma warning restore CS8618

    public BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("previously_confirmed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmedFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed(string confirmationID)
        : this()
    {
        this.ConfirmationID = confirmationID;
    }
}

class BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmedFromRaw
    : IFromRawJson<BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed>
{
    /// <inheritdoc/>
    public BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed.FromRawUnchecked(rawData);
}
