using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// MCP server connection through an Amazon Bedrock AgentCore gateway as returned
/// in API responses.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsAwsAgentCoreGatewayMcpServer,
        BetaManagedAgentsAwsAgentCoreGatewayMcpServerFromRaw
    >)
)]
public sealed record class BetaManagedAgentsAwsAgentCoreGatewayMcpServer : JsonModel
{
    /// <summary>
    /// ARN of the gateway.
    /// </summary>
    public required string GatewayArn
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("gateway_arn");
        }
        init { this._rawData.Set("gateway_arn", value); }
    }

    /// <summary>
    /// Unique name of this server, referenced by mcp_toolset configurations.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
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
        _ = this.GatewayArn;
        _ = this.Name;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("aws_agentcore_gateway")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
    {
        this.Type = JsonSerializer.SerializeToElement("aws_agentcore_gateway");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsAwsAgentCoreGatewayMcpServer(
        BetaManagedAgentsAwsAgentCoreGatewayMcpServer betaManagedAgentsAwsAgentCoreGatewayMcpServer
    )
        : base(betaManagedAgentsAwsAgentCoreGatewayMcpServer) { }
#pragma warning restore CS8618

    public BetaManagedAgentsAwsAgentCoreGatewayMcpServer(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("aws_agentcore_gateway");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsAwsAgentCoreGatewayMcpServer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsAwsAgentCoreGatewayMcpServerFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsAwsAgentCoreGatewayMcpServer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsAwsAgentCoreGatewayMcpServerFromRaw
    : IFromRawJson<BetaManagedAgentsAwsAgentCoreGatewayMcpServer>
{
    /// <inheritdoc/>
    public BetaManagedAgentsAwsAgentCoreGatewayMcpServer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsAwsAgentCoreGatewayMcpServer.FromRawUnchecked(rawData);
}
