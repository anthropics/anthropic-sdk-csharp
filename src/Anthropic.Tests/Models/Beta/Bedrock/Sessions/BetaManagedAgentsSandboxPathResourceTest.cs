using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsSandboxPathResourceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1d",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Rate tables for 2026",
            Instructions = null,
            IsOutput = false,
            Path = "/opt/reference-data",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string expectedID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1d";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        string expectedDescription = "Rate tables for 2026";
        bool expectedIsOutput = false;
        string expectedPath = "/opt/reference-data";
        JsonElement expectedType = JsonSerializer.SerializeToElement("sandbox_path");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Null(model.Instructions);
        Assert.Equal(expectedIsOutput, model.IsOutput);
        Assert.Equal(expectedPath, model.Path);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1d",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Rate tables for 2026",
            Instructions = null,
            IsOutput = false,
            Path = "/opt/reference-data",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSandboxPathResource>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1d",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Rate tables for 2026",
            Instructions = null,
            IsOutput = false,
            Path = "/opt/reference-data",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSandboxPathResource>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1d";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        string expectedDescription = "Rate tables for 2026";
        bool expectedIsOutput = false;
        string expectedPath = "/opt/reference-data";
        JsonElement expectedType = JsonSerializer.SerializeToElement("sandbox_path");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Null(deserialized.Instructions);
        Assert.Equal(expectedIsOutput, deserialized.IsOutput);
        Assert.Equal(expectedPath, deserialized.Path);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1d",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Rate tables for 2026",
            Instructions = null,
            IsOutput = false,
            Path = "/opt/reference-data",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1d",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Rate tables for 2026",
            Instructions = null,
            IsOutput = false,
            Path = "/opt/reference-data",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        BetaManagedAgentsSandboxPathResource copied = new(model);

        Assert.Equal(model, copied);
    }
}
