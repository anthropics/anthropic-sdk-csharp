using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.MemoryStores;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores;

public class BetaManagedAgentsBedrockMemoryStoreListItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStoreListItem
        {
            ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedByMe = true,
            Name = "User Preferences",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string expectedID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        bool expectedCreatedByMe = true;
        string expectedName = "User Preferences";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_store");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Null(model.ArchivedAt);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedByMe, model.CreatedByMe);
        Assert.Equal(expectedName, model.Name);
        Assert.Null(model.ResourceArn);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStoreListItem
        {
            ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedByMe = true,
            Name = "User Preferences",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryStoreListItem>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStoreListItem
        {
            ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedByMe = true,
            Name = "User Preferences",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryStoreListItem>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        bool expectedCreatedByMe = true;
        string expectedName = "User Preferences";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_store");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Null(deserialized.ArchivedAt);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedByMe, deserialized.CreatedByMe);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Null(deserialized.ResourceArn);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStoreListItem
        {
            ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedByMe = true,
            Name = "User Preferences",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStoreListItem
        {
            ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedByMe = true,
            Name = "User Preferences",
            ResourceArn = null,
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        BetaManagedAgentsBedrockMemoryStoreListItem copied = new(model);

        Assert.Equal(model, copied);
    }
}
