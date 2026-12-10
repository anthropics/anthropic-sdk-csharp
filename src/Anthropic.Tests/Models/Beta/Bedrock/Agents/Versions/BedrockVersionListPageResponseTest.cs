using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Agents.Versions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents.Versions;

public class BedrockVersionListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BedrockVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
                    Name = "My First Agent",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Version = 1,
                },
            ],
            NextPage = "page_N",
        };

        List<BetaManagedAgentsBedrockAgentListItem> expectedData =
        [
            new()
            {
                ID = "agent_011CZkYpogX7uDKUyvBTophP",
                ArchivedAt = null,
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
                Name = "My First Agent",
                ResourceArn = null,
                UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                Version = 1,
            },
        ];
        string expectedNextPage = "page_N";

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedNextPage, model.NextPage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BedrockVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
                    Name = "My First Agent",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Version = 1,
                },
            ],
            NextPage = "page_N",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockVersionListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BedrockVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
                    Name = "My First Agent",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Version = 1,
                },
            ],
            NextPage = "page_N",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockVersionListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaManagedAgentsBedrockAgentListItem> expectedData =
        [
            new()
            {
                ID = "agent_011CZkYpogX7uDKUyvBTophP",
                ArchivedAt = null,
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
                Name = "My First Agent",
                ResourceArn = null,
                UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                Version = 1,
            },
        ];
        string expectedNextPage = "page_N";

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedNextPage, deserialized.NextPage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BedrockVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
                    Name = "My First Agent",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Version = 1,
                },
            ],
            NextPage = "page_N",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BedrockVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
                    Name = "My First Agent",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Version = 1,
                },
            ],
        };

        Assert.Null(model.NextPage);
        Assert.False(model.RawData.ContainsKey("next_page"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BedrockVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
                    Name = "My First Agent",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Version = 1,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BedrockVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
                    Name = "My First Agent",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Version = 1,
                },
            ],

            NextPage = null,
        };

        Assert.Null(model.NextPage);
        Assert.True(model.RawData.ContainsKey("next_page"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BedrockVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
                    Name = "My First Agent",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Version = 1,
                },
            ],

            NextPage = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BedrockVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
                    Name = "My First Agent",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Version = 1,
                },
            ],
            NextPage = "page_N",
        };

        BedrockVersionListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
