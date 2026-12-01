using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockMemoryStoreResourceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStoreResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            Access = Access.ReadWrite,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Per-user preferences and project context.",
            Instructions = "Check the formatting preferences before you write a report.",
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            Name = "User Preferences",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string expectedID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a";
        ApiEnum<string, Access> expectedAccess = Access.ReadWrite;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        string expectedDescription = "Per-user preferences and project context.";
        string expectedInstructions = "Check the formatting preferences before you write a report.";
        string expectedMemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        string expectedName = "User Preferences";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_store");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAccess, model.Access);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedInstructions, model.Instructions);
        Assert.Equal(expectedMemoryStoreID, model.MemoryStoreID);
        Assert.Equal(expectedName, model.Name);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStoreResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            Access = Access.ReadWrite,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Per-user preferences and project context.",
            Instructions = "Check the formatting preferences before you write a report.",
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            Name = "User Preferences",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryStoreResource>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStoreResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            Access = Access.ReadWrite,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Per-user preferences and project context.",
            Instructions = "Check the formatting preferences before you write a report.",
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            Name = "User Preferences",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryStoreResource>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a";
        ApiEnum<string, Access> expectedAccess = Access.ReadWrite;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        string expectedDescription = "Per-user preferences and project context.";
        string expectedInstructions = "Check the formatting preferences before you write a report.";
        string expectedMemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        string expectedName = "User Preferences";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_store");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAccess, deserialized.Access);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedInstructions, deserialized.Instructions);
        Assert.Equal(expectedMemoryStoreID, deserialized.MemoryStoreID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStoreResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            Access = Access.ReadWrite,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Per-user preferences and project context.",
            Instructions = "Check the formatting preferences before you write a report.",
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            Name = "User Preferences",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryStoreResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            Access = Access.ReadWrite,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Per-user preferences and project context.",
            Instructions = "Check the formatting preferences before you write a report.",
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            Name = "User Preferences",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        BetaManagedAgentsBedrockMemoryStoreResource copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AccessTest : TestBase
{
    [Theory]
    [InlineData(Access.ReadWrite)]
    [InlineData(Access.ReadOnly)]
    public void Validation_Works(Access rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Access> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Access>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Access.ReadWrite, 1111148852, "read_write")]
    [InlineData(Access.ReadOnly, 1290307723, "read_only")]
    public void EnumMemberSerializationRoundtrip_Works(Access rawValue, int number, string apiValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Access> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Access>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Access>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Access>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
