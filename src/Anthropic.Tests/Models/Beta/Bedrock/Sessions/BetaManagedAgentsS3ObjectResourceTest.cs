using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsS3ObjectResourceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1c",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = null,
            Instructions = null,
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string expectedID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1c";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        string expectedMountPath = "/mnt/workspace/report.xlsx";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/templates/report.xlsx";
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_object");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Null(model.Description);
        Assert.Null(model.Instructions);
        Assert.Equal(expectedMountPath, model.MountPath);
        Assert.Equal(expectedRegion, model.Region);
        Assert.Equal(expectedS3Uri, model.S3Uri);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1c",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = null,
            Instructions = null,
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3ObjectResource>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1c",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = null,
            Instructions = null,
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3ObjectResource>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1c";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        string expectedMountPath = "/mnt/workspace/report.xlsx";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/templates/report.xlsx";
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_object");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Null(deserialized.Description);
        Assert.Null(deserialized.Instructions);
        Assert.Equal(expectedMountPath, deserialized.MountPath);
        Assert.Equal(expectedRegion, deserialized.Region);
        Assert.Equal(expectedS3Uri, deserialized.S3Uri);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1c",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = null,
            Instructions = null,
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1c",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = null,
            Instructions = null,
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        BetaManagedAgentsS3ObjectResource copied = new(model);

        Assert.Equal(model, copied);
    }
}
