using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// MCP server connection through an Amazon Bedrock AgentCore gateway.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams,
        BetaManagedAgentsAwsAgentCoreGatewayMcpServerParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams : JsonModel
{
    /// <summary>
    /// ARN of the gateway. Each server of an agent names a different gateway.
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
    /// Unique name for this server, referenced by mcp_toolset configurations. 1-255 characters.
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

    public BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
    {
        this.Type = JsonSerializer.SerializeToElement("aws_agentcore_gateway");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams(
        BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams betaManagedAgentsAwsAgentCoreGatewayMcpServerParams
    )
        : base(betaManagedAgentsAwsAgentCoreGatewayMcpServerParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("aws_agentcore_gateway");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsAwsAgentCoreGatewayMcpServerParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsAwsAgentCoreGatewayMcpServerParamsFromRaw
    : IFromRawJson<BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams.FromRawUnchecked(rawData);
}
