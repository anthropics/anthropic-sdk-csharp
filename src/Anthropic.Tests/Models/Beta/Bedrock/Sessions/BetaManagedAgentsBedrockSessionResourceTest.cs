using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockSessionResourceTest : TestBase
{
    [Fact]
    public void MemoryStoreValidationWorks()
    {
        BetaManagedAgentsBedrockSessionResource value =
            new BetaManagedAgentsBedrockMemoryStoreResource()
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
        value.Validate();
    }

    [Fact]
    public void S3MountValidationWorks()
    {
        BetaManagedAgentsBedrockSessionResource value = new BetaManagedAgentsS3MountResource()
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
        value.Validate();
    }

    [Fact]
    public void S3ObjectValidationWorks()
    {
        BetaManagedAgentsBedrockSessionResource value = new BetaManagedAgentsS3ObjectResource()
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
        value.Validate();
    }

    [Fact]
    public void SandboxPathValidationWorks()
    {
        BetaManagedAgentsBedrockSessionResource value = new BetaManagedAgentsSandboxPathResource()
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1d",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Rate tables for 2026",
            Instructions = null,
            IsOutput = false,
            Path = "/opt/reference-data",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        value.Validate();
    }

    [Fact]
    public void MemoryStoreSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionResource value =
            new BetaManagedAgentsBedrockMemoryStoreResource()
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
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionResource>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void S3MountSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionResource value = new BetaManagedAgentsS3MountResource()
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
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionResource>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void S3ObjectSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionResource value = new BetaManagedAgentsS3ObjectResource()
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
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionResource>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SandboxPathSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionResource value = new BetaManagedAgentsSandboxPathResource()
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1d",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Rate tables for 2026",
            Instructions = null,
            IsOutput = false,
            Path = "/opt/reference-data",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionResource>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MemoryStoreTypeWorks()
    {
        BetaManagedAgentsBedrockSessionResource value =
            new BetaManagedAgentsBedrockMemoryStoreResource()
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
        Assert.Equal(BetaManagedAgentsBedrockSessionResourceType.MemoryStore, value.Type.Value());
    }

    [Fact]
    public void S3MountTypeWorks()
    {
        BetaManagedAgentsBedrockSessionResource value = new BetaManagedAgentsS3MountResource()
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
        Assert.Equal(BetaManagedAgentsBedrockSessionResourceType.S3Mount, value.Type.Value());
    }

    [Fact]
    public void S3ObjectTypeWorks()
    {
        BetaManagedAgentsBedrockSessionResource value = new BetaManagedAgentsS3ObjectResource()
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
        Assert.Equal(BetaManagedAgentsBedrockSessionResourceType.S3Object, value.Type.Value());
    }

    [Fact]
    public void SandboxPathTypeWorks()
    {
        BetaManagedAgentsBedrockSessionResource value = new BetaManagedAgentsSandboxPathResource()
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1d",
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Description = "Rate tables for 2026",
            Instructions = null,
            IsOutput = false,
            Path = "/opt/reference-data",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        Assert.Equal(BetaManagedAgentsBedrockSessionResourceType.SandboxPath, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockSessionResource value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                  "created_at": "2026-03-15T10:00:00+00:00",
                  "description": "Per-user preferences and project context.",
                  "instructions": "Check the formatting preferences before you write a report.",
                  "type": "memory_store",
                  "updated_at": "2026-03-15T10:00:00+00:00",
                  "is_output": false,
                  "mount_path": "/mnt/claim",
                  "region": "us-east-1",
                  "s3_uri": "s3://acme-agents/claims/2291/"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        string expectedID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00+00:00");
        string expectedDescription = "Per-user preferences and project context.";
        string expectedInstructions = "Check the formatting preferences before you write a report.";
        ApiEnum<string, BetaManagedAgentsBedrockSessionResourceType> expectedType =
            BetaManagedAgentsBedrockSessionResourceType.MemoryStore;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00+00:00");
        bool expectedIsOutput = false;
        string expectedMountPath = "/mnt/claim";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/claims/2291/";

        Assert.Equal(expectedID, value.ID);
        Assert.Equal(expectedCreatedAt, value.CreatedAt);
        Assert.Equal(expectedDescription, value.Description);
        Assert.Equal(expectedInstructions, value.Instructions);
        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedUpdatedAt, value.UpdatedAt);
        Assert.Equal(expectedIsOutput, value.IsOutput);
        Assert.Equal(expectedMountPath, value.MountPath);
        Assert.Equal(expectedRegion, value.Region);
        Assert.Equal(expectedS3Uri, value.S3Uri);

        BetaManagedAgentsBedrockSessionResource emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.ID);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.CreatedAt);
        Assert.Null(emptyValue.Description);
        Assert.Null(emptyValue.Instructions);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.UpdatedAt);
        Assert.Null(emptyValue.IsOutput);
        Assert.Null(emptyValue.MountPath);
        Assert.Null(emptyValue.Region);
        Assert.Null(emptyValue.S3Uri);

        BetaManagedAgentsBedrockSessionResource mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": [
                    "invalid"
                  ],
                  "created_at": [
                    "invalid"
                  ],
                  "description": [
                    "invalid"
                  ],
                  "instructions": [
                    "invalid"
                  ],
                  "updated_at": [
                    "invalid"
                  ],
                  "is_output": [
                    "invalid"
                  ],
                  "mount_path": [
                    "invalid"
                  ],
                  "region": [
                    "invalid"
                  ],
                  "s3_uri": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.ID);
        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.CreatedAt);
        Assert.Null(mismatchedValue.Description);
        Assert.Null(mismatchedValue.Instructions);
        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.UpdatedAt);
        Assert.Null(mismatchedValue.IsOutput);
        Assert.Null(mismatchedValue.MountPath);
        Assert.Null(mismatchedValue.Region);
        Assert.Null(mismatchedValue.S3Uri);
    }
}

public class BetaManagedAgentsBedrockSessionResourceTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionResourceType.MemoryStore)]
    [InlineData(BetaManagedAgentsBedrockSessionResourceType.S3Mount)]
    [InlineData(BetaManagedAgentsBedrockSessionResourceType.S3Object)]
    [InlineData(BetaManagedAgentsBedrockSessionResourceType.SandboxPath)]
    public void Validation_Works(BetaManagedAgentsBedrockSessionResourceType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionResourceType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionResourceType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionResourceType.MemoryStore, 350288229, "memory_store")]
    [InlineData(BetaManagedAgentsBedrockSessionResourceType.S3Mount, 962974538, "s3_mount")]
    [InlineData(BetaManagedAgentsBedrockSessionResourceType.S3Object, 1291557257, "s3_object")]
    [InlineData(BetaManagedAgentsBedrockSessionResourceType.SandboxPath, 729255067, "sandbox_path")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockSessionResourceType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionResourceType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionResourceType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionResourceType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionResourceType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
