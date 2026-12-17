using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Sessions;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Sessions;

public class SessionUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new SessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                McpServers =
                [
                    new()
                    {
                        Name = "example-mcp",
                        Url = "https://example-server.modelcontextprotocol.io/sse",
                        Skills = new Agents::BetaManagedAgentsMcpSkillsEnabledParams()
                        {
                            DefaultConfig = new()
                            {
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        },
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
            Title = "Order #1234 inquiry",
            VaultIds = ["string"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        string expectedSessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7";
        BetaManagedAgentsSessionAgentUpdate expectedAgent = new()
        {
            McpServers =
            [
                new()
                {
                    Name = "example-mcp",
                    Url = "https://example-server.modelcontextprotocol.io/sse",
                    Skills = new Agents::BetaManagedAgentsMcpSkillsEnabledParams()
                    {
                        DefaultConfig = new()
                        {
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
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
        string expectedTitle = "Order #1234 inquiry";
        List<string> expectedVaultIds = ["string"];
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];
        string expectedWorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy";

        Assert.Equal(expectedSessionID, parameters.SessionID);
        Assert.Equal(expectedAgent, parameters.Agent);
        Assert.Equal(expectedBudget, parameters.Budget);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(item.Value, value);
        }
        Assert.Equal(expectedTitle, parameters.Title);
        Assert.NotNull(parameters.VaultIds);
        Assert.Equal(expectedVaultIds.Count, parameters.VaultIds.Count);
        for (int i = 0; i < expectedVaultIds.Count; i++)
        {
            Assert.Equal(expectedVaultIds[i], parameters.VaultIds[i]);
        }
        Assert.NotNull(parameters.Betas);
        Assert.Equal(expectedBetas.Count, parameters.Betas.Count);
        for (int i = 0; i < expectedBetas.Count; i++)
        {
            Assert.Equal(expectedBetas[i], parameters.Betas[i]);
        }
        Assert.Equal(expectedWorkspaceID, parameters.WorkspaceID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new SessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Title = "Order #1234 inquiry",
        };

        Assert.Null(parameters.Agent);
        Assert.False(parameters.RawBodyData.ContainsKey("agent"));
        Assert.Null(parameters.VaultIds);
        Assert.False(parameters.RawBodyData.ContainsKey("vault_ids"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new SessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Title = "Order #1234 inquiry",

            // Null should be interpreted as omitted for these properties
            Agent = null,
            VaultIds = null,
            Betas = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.Agent);
        Assert.False(parameters.RawBodyData.ContainsKey("agent"));
        Assert.Null(parameters.VaultIds);
        Assert.False(parameters.RawBodyData.ContainsKey("vault_ids"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new SessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                McpServers =
                [
                    new()
                    {
                        Name = "example-mcp",
                        Url = "https://example-server.modelcontextprotocol.io/sse",
                        Skills = new Agents::BetaManagedAgentsMcpSkillsEnabledParams()
                        {
                            DefaultConfig = new()
                            {
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        },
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
            Title = "Order #1234 inquiry",
            VaultIds = ["string"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        } with
        {
            // Null should be interpreted as omitted for these properties
            Agent = null,
            VaultIds = null,
            Betas = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.Agent);
        Assert.False(parameters.RawBodyData.ContainsKey("agent"));
        Assert.Null(parameters.VaultIds);
        Assert.False(parameters.RawBodyData.ContainsKey("vault_ids"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new SessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                McpServers =
                [
                    new()
                    {
                        Name = "example-mcp",
                        Url = "https://example-server.modelcontextprotocol.io/sse",
                        Skills = new Agents::BetaManagedAgentsMcpSkillsEnabledParams()
                        {
                            DefaultConfig = new()
                            {
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        },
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
            VaultIds = ["string"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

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
        var parameters = new SessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                McpServers =
                [
                    new()
                    {
                        Name = "example-mcp",
                        Url = "https://example-server.modelcontextprotocol.io/sse",
                        Skills = new Agents::BetaManagedAgentsMcpSkillsEnabledParams()
                        {
                            DefaultConfig = new()
                            {
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        },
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
            VaultIds = ["string"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",

            Budget = null,
            Metadata = null,
            Title = null,
        };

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
        SessionUpdateParams parameters = new() { SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7" };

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
        SessionUpdateParams parameters = new()
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22,managed-agents-2026-04-01"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
        Assert.Equal(
            ["wrkspc_011CZkZaBF1tNoB5wlCeusgy"],
            requestMessage.Headers.GetValues("anthropic-workspace-id")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new SessionUpdateParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                McpServers =
                [
                    new()
                    {
                        Name = "example-mcp",
                        Url = "https://example-server.modelcontextprotocol.io/sse",
                        Skills = new Agents::BetaManagedAgentsMcpSkillsEnabledParams()
                        {
                            DefaultConfig = new()
                            {
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        },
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
            Title = "Order #1234 inquiry",
            VaultIds = ["string"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        SessionUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
