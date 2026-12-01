using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsS3MountResourceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3MountResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "The documents filed with claim 2291",
            Instructions = "Cite the file and page for every fact you take from these.",
            IsOutput = false,
            MountAs = MountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string expectedID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        string expectedDescription = "The documents filed with claim 2291";
        string expectedInstructions = "Cite the file and page for every fact you take from these.";
        bool expectedIsOutput = false;
        ApiEnum<string, MountAs> expectedMountAs = MountAs.ReadOnly;
        string expectedMountPath = "/mnt/claim";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/claims/2291/";
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_mount");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedInstructions, model.Instructions);
        Assert.Equal(expectedIsOutput, model.IsOutput);
        Assert.Equal(expectedMountAs, model.MountAs);
        Assert.Equal(expectedMountPath, model.MountPath);
        Assert.Equal(expectedRegion, model.Region);
        Assert.Equal(expectedS3Uri, model.S3Uri);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3MountResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "The documents filed with claim 2291",
            Instructions = "Cite the file and page for every fact you take from these.",
            IsOutput = false,
            MountAs = MountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3MountResource>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsS3MountResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "The documents filed with claim 2291",
            Instructions = "Cite the file and page for every fact you take from these.",
            IsOutput = false,
            MountAs = MountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3MountResource>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        string expectedDescription = "The documents filed with claim 2291";
        string expectedInstructions = "Cite the file and page for every fact you take from these.";
        bool expectedIsOutput = false;
        ApiEnum<string, MountAs> expectedMountAs = MountAs.ReadOnly;
        string expectedMountPath = "/mnt/claim";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/claims/2291/";
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_mount");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedInstructions, deserialized.Instructions);
        Assert.Equal(expectedIsOutput, deserialized.IsOutput);
        Assert.Equal(expectedMountAs, deserialized.MountAs);
        Assert.Equal(expectedMountPath, deserialized.MountPath);
        Assert.Equal(expectedRegion, deserialized.Region);
        Assert.Equal(expectedS3Uri, deserialized.S3Uri);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsS3MountResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "The documents filed with claim 2291",
            Instructions = "Cite the file and page for every fact you take from these.",
            IsOutput = false,
            MountAs = MountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsS3MountResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "The documents filed with claim 2291",
            Instructions = "Cite the file and page for every fact you take from these.",
            IsOutput = false,
            MountAs = MountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        BetaManagedAgentsS3MountResource copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MountAsTest : TestBase
{
    [Theory]
    [InlineData(MountAs.ReadWrite)]
    [InlineData(MountAs.ReadOnly)]
    public void Validation_Works(MountAs rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MountAs> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MountAs>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(MountAs.ReadWrite, 1111148852, "read_write")]
    [InlineData(MountAs.ReadOnly, 1290307723, "read_only")]
    public void EnumMemberSerializationRoundtrip_Works(
        MountAs rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MountAs> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MountAs>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, MountAs>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MountAs>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
