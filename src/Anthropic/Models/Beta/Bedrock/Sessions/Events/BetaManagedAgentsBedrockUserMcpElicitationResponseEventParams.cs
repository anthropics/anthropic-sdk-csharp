using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Parameters for answering an `agent.mcp_elicitation` event. Your application must
/// send it while signed in as the person who created the session. Signing in at
/// the link does not complete a consent: after it, the browser returns to your application,
/// and your application reports that return on a route that AWS defines, with the
/// credentials of whoever is signed in to your application in that browser.
///
/// <para>Send `accept` after that step, or in the other cases that `accept` lists.
/// Amazon Bedrock can also send `accept` after that step, as the person. A second
/// answer has no effect, so your application can always send its own. Send `decline`
/// if the person says no, and `cancel` if the person leaves without choosing. An
/// answer, an interrupt, an archive or a delete does not disable the link or take
/// back a consent.</para>
///
/// <para>The service applies only the first answer. A 200 response does not show
/// that the service applied your answer. On a session that accepts events, a repeated
/// answer gets a 200 response, and so does an answer after the call has ended. To
/// find the applied answer, look in the session's event list, not a child thread's,
/// for an event with this `mcp_elicitation_id`. If there is none, the elicitation
/// still waits only if its id is in `stop_reason.event_ids` of the latest status
/// event of a thread that is not `terminated`.</para>
///
/// <para>A send-events request that holds this event can also hold other `user.mcp_elicitation_response`
/// events and `user.interrupt` events, and fails with a 400 error if it holds any
/// other type. Events apply in the order sent, so an `accept` followed by a `user.interrupt`
/// that reaches the thread makes no tool call. If the service does not support MCP
/// elicitation, a request that holds this event fails with a 400 error.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams,
        BetaManagedAgentsBedrockUserMcpElicitationResponseEventParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams : JsonModel
{
    /// <summary>
    /// The id of the `agent.mcp_elicitation` event to answer. 1-128 characters,
    /// starting with `sevt_`. An id that matches no such event in the session fails
    /// with a 400 error. When the error has details, `error.details.error_code`
    /// is `mcp_elicitation_not_found`.
    /// </summary>
    public required string McpElicitationID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("mcp_elicitation_id");
        }
        init { this._rawData.Set("mcp_elicitation_id", value); }
    }

    /// <summary>
    /// The answer, as an object with `type` set to `accept`, `decline` or `cancel`,
    /// for example `{"type": "accept"}`.
    /// </summary>
    public required BetaManagedAgentsBedrockMcpElicitationResponse Response
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsBedrockMcpElicitationResponse>(
                "response"
            );
        }
        init { this._rawData.Set("response", value); }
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
        _ = this.McpElicitationID;
        this.Response.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("user.mcp_elicitation_response")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams()
    {
        this.Type = JsonSerializer.SerializeToElement("user.mcp_elicitation_response");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams(
        BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams betaManagedAgentsBedrockUserMcpElicitationResponseEventParams
    )
        : base(betaManagedAgentsBedrockUserMcpElicitationResponseEventParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user.mcp_elicitation_response");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockUserMcpElicitationResponseEventParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockUserMcpElicitationResponseEventParamsFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams.FromRawUnchecked(rawData);
}
