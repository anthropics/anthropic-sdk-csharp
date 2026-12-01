using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.MemoryStores;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores;

public class BetaManagedAgentsBedrockMemoryStoreTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStore
        {
            ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            ArchivedAt = null,
            Backend = new BetaManagedAgentsManagedMemoryStoreBackend(),
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "Per-user preferences and project context.",
            Metadata = new Dictionary<string, string>(),
            Name = "User Preferences",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string expectedID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        BetaManagedAgentsMemoryStoreBackend expectedBackend =
            new BetaManagedAgentsManagedMemoryStoreBackend();
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsCallerIdentity expectedCreatedBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        string expectedDescription = "Per-user preferences and project context.";
        Dictionary<string, string> expectedMetadata = new();
        string expectedName = "User Preferences";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_store");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Null(model.ArchivedAt);
        Assert.Equal(expectedBackend, model.Backend);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedBy, model.CreatedBy);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, model.Name);
        Assert.Null(model.ResourceArn);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStore
        {
            ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            ArchivedAt = null,
            Backend = new BetaManagedAgentsManagedMemoryStoreBackend(),
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "Per-user preferences and project context.",
            Metadata = new Dictionary<string, string>(),
            Name = "User Preferences",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryStore>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStore
        {
            ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            ArchivedAt = null,
            Backend = new BetaManagedAgentsManagedMemoryStoreBackend(),
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "Per-user preferences and project context.",
            Metadata = new Dictionary<string, string>(),
            Name = "User Preferences",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryStore>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        BetaManagedAgentsMemoryStoreBackend expectedBackend =
            new BetaManagedAgentsManagedMemoryStoreBackend();
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsCallerIdentity expectedCreatedBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        string expectedDescription = "Per-user preferences and project context.";
        Dictionary<string, string> expectedMetadata = new();
        string expectedName = "User Preferences";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_store");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Null(deserialized.ArchivedAt);
        Assert.Equal(expectedBackend, deserialized.Backend);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedBy, deserialized.CreatedBy);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Null(deserialized.ResourceArn);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStore
        {
            ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            ArchivedAt = null,
            Backend = new BetaManagedAgentsManagedMemoryStoreBackend(),
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "Per-user preferences and project context.",
            Metadata = new Dictionary<string, string>(),
            Name = "User Preferences",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStore
        {
            ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            ArchivedAt = null,
            Backend = new BetaManagedAgentsManagedMemoryStoreBackend(),
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "Per-user preferences and project context.",
            Metadata = new Dictionary<string, string>(),
            Name = "User Preferences",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        BetaManagedAgentsBedrockMemoryStore copied = new(model);

        Assert.Equal(model, copied);
    }
}
