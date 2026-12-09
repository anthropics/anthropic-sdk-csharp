using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Deployments;
using Anthropic.Models.Beta.Sessions.Events;
using Sessions = Anthropic.Models.Beta.Sessions;

namespace Anthropic.Tests.Models.Beta.Deployments;

public class DeploymentUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new DeploymentUpdateParams
        {
            DeploymentID = "depl_011CZkZcDH3vPqd7xnEfwTai",
            Agent = "string",
            AsyncTools = new Sessions::BetaManagedAgentsSessionAsyncToolsEnabledParams(),
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Description = "description",
            EnvironmentID = "environment_id",
            InitialEvents =
            [
                new BetaManagedAgentsUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Where is my order #1234?")]
                ),
            ],
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Name = "name",
            Resources =
            [
                new Sessions::BetaManagedAgentsFileResourceParams()
                {
                    FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                    MountPath = "/uploads/receipt.pdf",
                },
            ],
            Schedule = new() { Expression = "0 9 * * 1-5", Timezone = "America/Los_Angeles" },
            VaultIds = ["string"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        string expectedDeploymentID = "depl_011CZkZcDH3vPqd7xnEfwTai";
        DeploymentUpdateParamsAgent expectedAgent = "string";
        Sessions::BetaManagedAgentsSessionAsyncToolsParams expectedAsyncTools =
            new Sessions::BetaManagedAgentsSessionAsyncToolsEnabledParams();
        Sessions::BetaManagedAgentsBudgetLimit expectedBudget = new(
            new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
        );
        string expectedDescription = "description";
        string expectedEnvironmentID = "environment_id";
        List<BetaManagedAgentsDeploymentInitialEventParams> expectedInitialEvents =
        [
            new BetaManagedAgentsUserMessageEventParams(
                [new BetaManagedAgentsTextBlock("Where is my order #1234?")]
            ),
        ];
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "name";
        List<DeploymentUpdateParamsResource> expectedResources =
        [
            new Sessions::BetaManagedAgentsFileResourceParams()
            {
                FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                MountPath = "/uploads/receipt.pdf",
            },
        ];
        BetaManagedAgentsScheduleParams expectedSchedule = new()
        {
            Expression = "0 9 * * 1-5",
            Timezone = "America/Los_Angeles",
        };
        List<string> expectedVaultIds = ["string"];
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];
        string expectedWorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy";

        Assert.Equal(expectedDeploymentID, parameters.DeploymentID);
        Assert.Equal(expectedAgent, parameters.Agent);
        Assert.Equal(expectedAsyncTools, parameters.AsyncTools);
        Assert.Equal(expectedBudget, parameters.Budget);
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.Equal(expectedEnvironmentID, parameters.EnvironmentID);
        Assert.NotNull(parameters.InitialEvents);
        Assert.Equal(expectedInitialEvents.Count, parameters.InitialEvents.Count);
        for (int i = 0; i < expectedInitialEvents.Count; i++)
        {
            Assert.Equal(expectedInitialEvents[i], parameters.InitialEvents[i]);
        }
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, parameters.Name);
        Assert.NotNull(parameters.Resources);
        Assert.Equal(expectedResources.Count, parameters.Resources.Count);
        for (int i = 0; i < expectedResources.Count; i++)
        {
            Assert.Equal(expectedResources[i], parameters.Resources[i]);
        }
        Assert.Equal(expectedSchedule, parameters.Schedule);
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
        var parameters = new DeploymentUpdateParams
        {
            DeploymentID = "depl_011CZkZcDH3vPqd7xnEfwTai",
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Description = "description",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Resources =
            [
                new Sessions::BetaManagedAgentsFileResourceParams()
                {
                    FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                    MountPath = "/uploads/receipt.pdf",
                },
            ],
            Schedule = new() { Expression = "0 9 * * 1-5", Timezone = "America/Los_Angeles" },
            VaultIds = ["string"],
        };

        Assert.Null(parameters.Agent);
        Assert.False(parameters.RawBodyData.ContainsKey("agent"));
        Assert.Null(parameters.AsyncTools);
        Assert.False(parameters.RawBodyData.ContainsKey("async_tools"));
        Assert.Null(parameters.EnvironmentID);
        Assert.False(parameters.RawBodyData.ContainsKey("environment_id"));
        Assert.Null(parameters.InitialEvents);
        Assert.False(parameters.RawBodyData.ContainsKey("initial_events"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new DeploymentUpdateParams
        {
            DeploymentID = "depl_011CZkZcDH3vPqd7xnEfwTai",
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Description = "description",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Resources =
            [
                new Sessions::BetaManagedAgentsFileResourceParams()
                {
                    FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                    MountPath = "/uploads/receipt.pdf",
                },
            ],
            Schedule = new() { Expression = "0 9 * * 1-5", Timezone = "America/Los_Angeles" },
            VaultIds = ["string"],

            // Null should be interpreted as omitted for these properties
            Agent = null,
            AsyncTools = null,
            EnvironmentID = null,
            InitialEvents = null,
            Name = null,
            Betas = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.Agent);
        Assert.False(parameters.RawBodyData.ContainsKey("agent"));
        Assert.Null(parameters.AsyncTools);
        Assert.False(parameters.RawBodyData.ContainsKey("async_tools"));
        Assert.Null(parameters.EnvironmentID);
        Assert.False(parameters.RawBodyData.ContainsKey("environment_id"));
        Assert.Null(parameters.InitialEvents);
        Assert.False(parameters.RawBodyData.ContainsKey("initial_events"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new DeploymentUpdateParams
        {
            DeploymentID = "depl_011CZkZcDH3vPqd7xnEfwTai",
            Agent = "string",
            AsyncTools = new Sessions::BetaManagedAgentsSessionAsyncToolsEnabledParams(),
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Description = "description",
            EnvironmentID = "environment_id",
            InitialEvents =
            [
                new BetaManagedAgentsUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Where is my order #1234?")]
                ),
            ],
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Name = "name",
            Resources =
            [
                new Sessions::BetaManagedAgentsFileResourceParams()
                {
                    FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                    MountPath = "/uploads/receipt.pdf",
                },
            ],
            Schedule = new() { Expression = "0 9 * * 1-5", Timezone = "America/Los_Angeles" },
            VaultIds = ["string"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        } with
        {
            // Null should be interpreted as omitted for these properties
            Agent = null,
            AsyncTools = null,
            EnvironmentID = null,
            InitialEvents = null,
            Name = null,
            Betas = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.Agent);
        Assert.False(parameters.RawBodyData.ContainsKey("agent"));
        Assert.Null(parameters.AsyncTools);
        Assert.False(parameters.RawBodyData.ContainsKey("async_tools"));
        Assert.Null(parameters.EnvironmentID);
        Assert.False(parameters.RawBodyData.ContainsKey("environment_id"));
        Assert.Null(parameters.InitialEvents);
        Assert.False(parameters.RawBodyData.ContainsKey("initial_events"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new DeploymentUpdateParams
        {
            DeploymentID = "depl_011CZkZcDH3vPqd7xnEfwTai",
            Agent = "string",
            AsyncTools = new Sessions::BetaManagedAgentsSessionAsyncToolsEnabledParams(),
            EnvironmentID = "environment_id",
            InitialEvents =
            [
                new BetaManagedAgentsUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Where is my order #1234?")]
                ),
            ],
            Name = "name",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        Assert.Null(parameters.Budget);
        Assert.False(parameters.RawBodyData.ContainsKey("budget"));
        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Resources);
        Assert.False(parameters.RawBodyData.ContainsKey("resources"));
        Assert.Null(parameters.Schedule);
        Assert.False(parameters.RawBodyData.ContainsKey("schedule"));
        Assert.Null(parameters.VaultIds);
        Assert.False(parameters.RawBodyData.ContainsKey("vault_ids"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new DeploymentUpdateParams
        {
            DeploymentID = "depl_011CZkZcDH3vPqd7xnEfwTai",
            Agent = "string",
            AsyncTools = new Sessions::BetaManagedAgentsSessionAsyncToolsEnabledParams(),
            EnvironmentID = "environment_id",
            InitialEvents =
            [
                new BetaManagedAgentsUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Where is my order #1234?")]
                ),
            ],
            Name = "name",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",

            Budget = null,
            Description = null,
            Metadata = null,
            Resources = null,
            Schedule = null,
            VaultIds = null,
        };

        Assert.Null(parameters.Budget);
        Assert.True(parameters.RawBodyData.ContainsKey("budget"));
        Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Resources);
        Assert.True(parameters.RawBodyData.ContainsKey("resources"));
        Assert.Null(parameters.Schedule);
        Assert.True(parameters.RawBodyData.ContainsKey("schedule"));
        Assert.Null(parameters.VaultIds);
        Assert.True(parameters.RawBodyData.ContainsKey("vault_ids"));
    }

    [Fact]
    public void Url_Works()
    {
        DeploymentUpdateParams parameters = new()
        {
            DeploymentID = "depl_011CZkZcDH3vPqd7xnEfwTai",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.anthropic.com/v1/deployments/depl_011CZkZcDH3vPqd7xnEfwTai"),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        DeploymentUpdateParams parameters = new()
        {
            DeploymentID = "depl_011CZkZcDH3vPqd7xnEfwTai",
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
        var parameters = new DeploymentUpdateParams
        {
            DeploymentID = "depl_011CZkZcDH3vPqd7xnEfwTai",
            Agent = "string",
            AsyncTools = new Sessions::BetaManagedAgentsSessionAsyncToolsEnabledParams(),
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Description = "description",
            EnvironmentID = "environment_id",
            InitialEvents =
            [
                new BetaManagedAgentsUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Where is my order #1234?")]
                ),
            ],
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Name = "name",
            Resources =
            [
                new Sessions::BetaManagedAgentsFileResourceParams()
                {
                    FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                    MountPath = "/uploads/receipt.pdf",
                },
            ],
            Schedule = new() { Expression = "0 9 * * 1-5", Timezone = "America/Los_Angeles" },
            VaultIds = ["string"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        DeploymentUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class DeploymentUpdateParamsAgentTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        DeploymentUpdateParamsAgent value = "string";
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsAgentParamsValidationWorks()
    {
        DeploymentUpdateParamsAgent value = new Sessions::BetaManagedAgentsAgentParams()
        {
            ID = "x",
            Version = 0,
        };
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        DeploymentUpdateParamsAgent value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DeploymentUpdateParamsAgent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsAgentParamsSerializationRoundtripWorks()
    {
        DeploymentUpdateParamsAgent value = new Sessions::BetaManagedAgentsAgentParams()
        {
            ID = "x",
            Version = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DeploymentUpdateParamsAgent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class DeploymentUpdateParamsResourceTest : TestBase
{
    [Fact]
    public void BetaManagedAgentsGitHubRepositoryResourceParamsValidationWorks()
    {
        DeploymentUpdateParamsResource value =
            new Sessions::BetaManagedAgentsGitHubRepositoryResourceParams()
            {
                Url = "https://github.com/example-org/example-repo",
                AuthorizationToken = "ghp_exampletoken",
                Checkout = new Sessions::BetaManagedAgentsBranchCheckout("main"),
                MountPath = "x",
            };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsFileResourceParamsValidationWorks()
    {
        DeploymentUpdateParamsResource value = new Sessions::BetaManagedAgentsFileResourceParams()
        {
            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
            MountPath = "/uploads/receipt.pdf",
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsMemoryStoreResourceParamValidationWorks()
    {
        DeploymentUpdateParamsResource value =
            new Sessions::BetaManagedAgentsMemoryStoreResourceParam()
            {
                MemoryStoreID = "memstore_c",
                Access = Sessions::Access.ReadWrite,
                Instructions = "instructions",
            };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsGitHubRepositoryResourceParamsSerializationRoundtripWorks()
    {
        DeploymentUpdateParamsResource value =
            new Sessions::BetaManagedAgentsGitHubRepositoryResourceParams()
            {
                Url = "https://github.com/example-org/example-repo",
                AuthorizationToken = "ghp_exampletoken",
                Checkout = new Sessions::BetaManagedAgentsBranchCheckout("main"),
                MountPath = "x",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DeploymentUpdateParamsResource>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsFileResourceParamsSerializationRoundtripWorks()
    {
        DeploymentUpdateParamsResource value = new Sessions::BetaManagedAgentsFileResourceParams()
        {
            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
            MountPath = "/uploads/receipt.pdf",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DeploymentUpdateParamsResource>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsMemoryStoreResourceParamSerializationRoundtripWorks()
    {
        DeploymentUpdateParamsResource value =
            new Sessions::BetaManagedAgentsMemoryStoreResourceParam()
            {
                MemoryStoreID = "memstore_c",
                Access = Sessions::Access.ReadWrite,
                Instructions = "instructions",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DeploymentUpdateParamsResource>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsGitHubRepositoryResourceParamsTypeWorks()
    {
        DeploymentUpdateParamsResource value =
            new Sessions::BetaManagedAgentsGitHubRepositoryResourceParams()
            {
                Url = "https://github.com/example-org/example-repo",
                AuthorizationToken = "ghp_exampletoken",
                Checkout = new Sessions::BetaManagedAgentsBranchCheckout("main"),
                MountPath = "x",
            };
        Assert.Equal(DeploymentUpdateParamsResourceType.GitHubRepository, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsFileResourceParamsTypeWorks()
    {
        DeploymentUpdateParamsResource value = new Sessions::BetaManagedAgentsFileResourceParams()
        {
            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
            MountPath = "/uploads/receipt.pdf",
        };
        Assert.Equal(DeploymentUpdateParamsResourceType.File, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsMemoryStoreResourceParamTypeWorks()
    {
        DeploymentUpdateParamsResource value =
            new Sessions::BetaManagedAgentsMemoryStoreResourceParam()
            {
                MemoryStoreID = "memstore_c",
                Access = Sessions::Access.ReadWrite,
                Instructions = "instructions",
            };
        Assert.Equal(DeploymentUpdateParamsResourceType.MemoryStore, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        DeploymentUpdateParamsResource value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "file",
                  "mount_path": "x"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, DeploymentUpdateParamsResourceType> expectedType =
            DeploymentUpdateParamsResourceType.File;
        string expectedMountPath = "x";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedMountPath, value.MountPath);

        DeploymentUpdateParamsResource emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.MountPath);

        DeploymentUpdateParamsResource mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "mount_path": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.MountPath);
    }
}

public class DeploymentUpdateParamsResourceTypeTest : TestBase
{
    [Theory]
    [InlineData(DeploymentUpdateParamsResourceType.GitHubRepository)]
    [InlineData(DeploymentUpdateParamsResourceType.File)]
    [InlineData(DeploymentUpdateParamsResourceType.MemoryStore)]
    public void Validation_Works(DeploymentUpdateParamsResourceType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DeploymentUpdateParamsResourceType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DeploymentUpdateParamsResourceType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(DeploymentUpdateParamsResourceType.GitHubRepository, 0, "github_repository")]
    [InlineData(DeploymentUpdateParamsResourceType.File, 1, "file")]
    [InlineData(DeploymentUpdateParamsResourceType.MemoryStore, 2, "memory_store")]
    public void EnumMemberSerializationRoundtrip_Works(
        DeploymentUpdateParamsResourceType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DeploymentUpdateParamsResourceType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DeploymentUpdateParamsResourceType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DeploymentUpdateParamsResourceType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DeploymentUpdateParamsResourceType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
