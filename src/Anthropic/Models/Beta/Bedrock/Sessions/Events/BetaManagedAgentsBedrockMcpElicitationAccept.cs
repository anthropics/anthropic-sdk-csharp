using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Send this in any of three cases: your application has completed the consent (see
/// the parameters of `user.mcp_elicitation_response`), the person has already given
/// the same consent at a different link, or the person needs a new link. The service
/// then makes the tool call again with the same input, and writes no second `agent.mcp_tool_use`
/// event. If the tool is by then removed or disabled, or the `mcp_servers` entry
/// of that name has changed, the service does not make the call, and the tool call
/// ends with an error result. If the first call already changed something, that change
/// can happen twice. `accept` does not show that the consent succeeded: only the
/// MCP server knows that, and it can ask again with a new `agent.mcp_elicitation`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockMcpElicitationAccept,
        BetaManagedAgentsBedrockMcpElicitationAcceptFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockMcpElicitationAccept : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("accept")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockMcpElicitationAccept()
    {
        this.Type = JsonSerializer.SerializeToElement("accept");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMcpElicitationAccept(
        BetaManagedAgentsBedrockMcpElicitationAccept betaManagedAgentsBedrockMcpElicitationAccept
    )
        : base(betaManagedAgentsBedrockMcpElicitationAccept) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockMcpElicitationAccept(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("accept");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockMcpElicitationAccept(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockMcpElicitationAcceptFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockMcpElicitationAccept FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockMcpElicitationAcceptFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockMcpElicitationAccept>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockMcpElicitationAccept FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockMcpElicitationAccept.FromRawUnchecked(rawData);
}
