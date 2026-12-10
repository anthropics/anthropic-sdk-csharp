using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Sessions;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BedrockSessionUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BedrockSessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Tools =
                [
                    new Agents::BetaManagedAgentsAgentToolset20260401Params()
                    {
                        Configs =
                        [
                            new Agents::BetaManagedAgentsBashToolConfigParams()
                            {
                                Enabled = true,
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                                Type = Agents::Type.Bash,
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Title = "Claim 2291",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedSessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7";
        BetaManagedAgentsBedrockSessionAgentUpdate expectedAgent = new()
        {
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Tools =
            [
                new Agents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new Agents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = Agents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
        };
        BetaManagedAgentsBudgetLimit expectedBudget = new(
            new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
        );
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };
        string expectedTitle = "Claim 2291";
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedSessionID, parameters.SessionID);
        Assert.Equal(expectedAgent, parameters.Agent);
        Assert.Equal(expectedBudget, parameters.Budget);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedTitle, parameters.Title);
        Assert.NotNull(parameters.Betas);
        Assert.Equal(expectedBetas.Count, parameters.Betas.Count);
        for (int i = 0; i < expectedBetas.Count; i++)
        {
            Assert.Equal(expectedBetas[i], parameters.Betas[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BedrockSessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Tools =
                [
                    new Agents::BetaManagedAgentsAgentToolset20260401Params()
                    {
                        Configs =
                        [
                            new Agents::BetaManagedAgentsBashToolConfigParams()
                            {
                                Enabled = true,
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                                Type = Agents::Type.Bash,
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Title = "Claim 2291",
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BedrockSessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Tools =
                [
                    new Agents::BetaManagedAgentsAgentToolset20260401Params()
                    {
                        Configs =
                        [
                            new Agents::BetaManagedAgentsBashToolConfigParams()
                            {
                                Enabled = true,
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                                Type = Agents::Type.Bash,
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Title = "Claim 2291",

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new BedrockSessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Tools =
                [
                    new Agents::BetaManagedAgentsAgentToolset20260401Params()
                    {
                        Configs =
                        [
                            new Agents::BetaManagedAgentsBashToolConfigParams()
                            {
                                Enabled = true,
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                                Type = Agents::Type.Bash,
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Title = "Claim 2291",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BedrockSessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.Agent);
        Assert.False(parameters.RawBodyData.ContainsKey("agent"));
        Assert.Null(parameters.Budget);
        Assert.False(parameters.RawBodyData.ContainsKey("budget"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Title);
        Assert.False(parameters.RawBodyData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new BedrockSessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            Agent = null,
            Budget = null,
            Metadata = null,
            Title = null,
        };

        Assert.Null(parameters.Agent);
        Assert.True(parameters.RawBodyData.ContainsKey("agent"));
        Assert.Null(parameters.Budget);
        Assert.True(parameters.RawBodyData.ContainsKey("budget"));
        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Title);
        Assert.True(parameters.RawBodyData.ContainsKey("title"));
    }

    [Fact]
    public void Url_Works()
    {
        BedrockSessionUpdateParams parameters = new()
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.anthropic.com/v1/sessions/sesn_011CZkZAtmR3yMPDzynEDxu7"),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BedrockSessionUpdateParams parameters = new()
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22,managed-agents-2026-04-01"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BedrockSessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Tools =
                [
                    new Agents::BetaManagedAgentsAgentToolset20260401Params()
                    {
                        Configs =
                        [
                            new Agents::BetaManagedAgentsBashToolConfigParams()
                            {
                                Enabled = true,
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                                Type = Agents::Type.Bash,
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Title = "Claim 2291",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BedrockSessionUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
