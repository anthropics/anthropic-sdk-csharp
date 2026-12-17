using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// Parameters for approving or denying a pending request to read a skill. If that
/// request has a `skill_version`, the approval covers every file in that version
/// for this session. The approval expires if the MCP server is removed or its `url`
/// or `skills` field changes. It can also expire once the session has many newer approvals.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsUserMcpSkillConfirmationEventParams,
        BetaManagedAgentsUserMcpSkillConfirmationEventParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsUserMcpSkillConfirmationEventParams : JsonModel
{
    /// <summary>
    /// Whether to allow or deny the read.
    /// </summary>
    public required BetaManagedAgentsMcpSkillDecisionParams Decision
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsMcpSkillDecisionParams>(
                "decision"
            );
        }
        init { this._rawData.Set("decision", value); }
    }

    /// <summary>
    /// The id of the `agent.mcp_skill_read` event this confirmation answers. That
    /// event has `evaluated_permission` `ask`.
    /// </summary>
    public required string McpSkillReadID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("mcp_skill_read_id");
        }
        init { this._rawData.Set("mcp_skill_read_id", value); }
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
        this.Decision.Validate();
        _ = this.McpSkillReadID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("user.mcp_skill_confirmation")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsUserMcpSkillConfirmationEventParams()
    {
        this.Type = JsonSerializer.SerializeToElement("user.mcp_skill_confirmation");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsUserMcpSkillConfirmationEventParams(
        BetaManagedAgentsUserMcpSkillConfirmationEventParams betaManagedAgentsUserMcpSkillConfirmationEventParams
    )
        : base(betaManagedAgentsUserMcpSkillConfirmationEventParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsUserMcpSkillConfirmationEventParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user.mcp_skill_confirmation");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsUserMcpSkillConfirmationEventParams(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsUserMcpSkillConfirmationEventParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsUserMcpSkillConfirmationEventParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsUserMcpSkillConfirmationEventParamsFromRaw
    : IFromRawJson<BetaManagedAgentsUserMcpSkillConfirmationEventParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsUserMcpSkillConfirmationEventParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsUserMcpSkillConfirmationEventParams.FromRawUnchecked(rawData);
}
