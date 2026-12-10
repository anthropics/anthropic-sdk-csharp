using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsBedrockAgentListItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentListItem
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
            Name = "My First Agent",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
        };

        string expectedID = "agent_011CZkYpogX7uDKUyvBTophP";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsBedrockAgentListItemModel expectedModel = new(
            BetaManagedAgentsModel.ClaudeFable5_2
        );
        string expectedName = "My First Agent";
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        int expectedVersion = 1;

        Assert.Equal(expectedID, model.ID);
        Assert.Null(model.ArchivedAt);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedModel, model.Model);
        Assert.Equal(expectedName, model.Name);
        Assert.Null(model.ResourceArn);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedVersion, model.Version);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentListItem
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
            Name = "My First Agent",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentListItem>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentListItem
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
            Name = "My First Agent",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentListItem>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "agent_011CZkYpogX7uDKUyvBTophP";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsBedrockAgentListItemModel expectedModel = new(
            BetaManagedAgentsModel.ClaudeFable5_2
        );
        string expectedName = "My First Agent";
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        int expectedVersion = 1;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Null(deserialized.ArchivedAt);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedModel, deserialized.Model);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Null(deserialized.ResourceArn);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedVersion, deserialized.Version);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentListItem
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
            Name = "My First Agent",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentListItem
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Model = new(BetaManagedAgentsModel.ClaudeFable5_2),
            Name = "My First Agent",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
        };

        BetaManagedAgentsBedrockAgentListItem copied = new(model);

        Assert.Equal(model, copied);
    }
}
