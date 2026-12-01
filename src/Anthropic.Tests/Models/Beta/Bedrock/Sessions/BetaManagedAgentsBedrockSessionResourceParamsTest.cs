using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Sessions = Anthropic.Models.Beta.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockSessionResourceParamsTest : TestBase
{
    [Fact]
    public void MemoryStoreResourceParamValidationWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new Sessions::BetaManagedAgentsMemoryStoreResourceParam()
            {
                MemoryStoreID = "memstore_c",
                Access = Sessions::Access.ReadWrite,
                Instructions = "instructions",
            };
        value.Validate();
    }

    [Fact]
    public void S3MountValidationWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new BetaManagedAgentsS3MountResourceParams()
            {
                MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
                MountPath = "/mnt/claim",
                Region = "us-east-1",
                S3Uri = "s3://acme-agents/claims/2291/",
                Description = "The documents filed with claim 2291",
                Instructions = "Cite the file and page for every fact you take from these.",
                IsOutput = true,
            };
        value.Validate();
    }

    [Fact]
    public void S3ObjectValidationWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new BetaManagedAgentsS3ObjectResourceParams()
            {
                MountPath = "/mnt/workspace/report.xlsx",
                Region = "us-east-1",
                S3Uri = "s3://acme-agents/templates/report.xlsx",
                Description = "description",
                Instructions = "instructions",
            };
        value.Validate();
    }

    [Fact]
    public void SandboxPathValidationWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new BetaManagedAgentsSandboxPathResourceParams()
            {
                Path = "/opt/reference-data",
                Description = "Rate tables for 2026",
                Instructions = "instructions",
                IsOutput = true,
            };
        value.Validate();
    }

    [Fact]
    public void MemoryStoreResourceParamSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new Sessions::BetaManagedAgentsMemoryStoreResourceParam()
            {
                MemoryStoreID = "memstore_c",
                Access = Sessions::Access.ReadWrite,
                Instructions = "instructions",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionResourceParams>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void S3MountSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new BetaManagedAgentsS3MountResourceParams()
            {
                MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
                MountPath = "/mnt/claim",
                Region = "us-east-1",
                S3Uri = "s3://acme-agents/claims/2291/",
                Description = "The documents filed with claim 2291",
                Instructions = "Cite the file and page for every fact you take from these.",
                IsOutput = true,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionResourceParams>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void S3ObjectSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new BetaManagedAgentsS3ObjectResourceParams()
            {
                MountPath = "/mnt/workspace/report.xlsx",
                Region = "us-east-1",
                S3Uri = "s3://acme-agents/templates/report.xlsx",
                Description = "description",
                Instructions = "instructions",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionResourceParams>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SandboxPathSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new BetaManagedAgentsSandboxPathResourceParams()
            {
                Path = "/opt/reference-data",
                Description = "Rate tables for 2026",
                Instructions = "instructions",
                IsOutput = true,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionResourceParams>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MemoryStoreResourceParamTypeWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new Sessions::BetaManagedAgentsMemoryStoreResourceParam()
            {
                MemoryStoreID = "memstore_c",
                Access = Sessions::Access.ReadWrite,
                Instructions = "instructions",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionResourceParamsType.MemoryStore,
            value.Type.Value()
        );
    }

    [Fact]
    public void S3MountTypeWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new BetaManagedAgentsS3MountResourceParams()
            {
                MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
                MountPath = "/mnt/claim",
                Region = "us-east-1",
                S3Uri = "s3://acme-agents/claims/2291/",
                Description = "The documents filed with claim 2291",
                Instructions = "Cite the file and page for every fact you take from these.",
                IsOutput = true,
            };
        Assert.Equal(BetaManagedAgentsBedrockSessionResourceParamsType.S3Mount, value.Type.Value());
    }

    [Fact]
    public void S3ObjectTypeWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new BetaManagedAgentsS3ObjectResourceParams()
            {
                MountPath = "/mnt/workspace/report.xlsx",
                Region = "us-east-1",
                S3Uri = "s3://acme-agents/templates/report.xlsx",
                Description = "description",
                Instructions = "instructions",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionResourceParamsType.S3Object,
            value.Type.Value()
        );
    }

    [Fact]
    public void SandboxPathTypeWorks()
    {
        BetaManagedAgentsBedrockSessionResourceParams value =
            new BetaManagedAgentsSandboxPathResourceParams()
            {
                Path = "/opt/reference-data",
                Description = "Rate tables for 2026",
                Instructions = "instructions",
                IsOutput = true,
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionResourceParamsType.SandboxPath,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockSessionResourceParams value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "s3_mount",
                  "instructions": "instructions",
                  "mount_path": "/mnt/claim",
                  "region": "us-east-1",
                  "s3_uri": "s3://acme-agents/claims/2291/",
                  "description": "The documents filed with claim 2291",
                  "is_output": true
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockSessionResourceParamsType> expectedType =
            BetaManagedAgentsBedrockSessionResourceParamsType.S3Mount;
        string expectedInstructions = "instructions";
        string expectedMountPath = "/mnt/claim";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/claims/2291/";
        string expectedDescription = "The documents filed with claim 2291";
        bool expectedIsOutput = true;

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedInstructions, value.Instructions);
        Assert.Equal(expectedMountPath, value.MountPath);
        Assert.Equal(expectedRegion, value.Region);
        Assert.Equal(expectedS3Uri, value.S3Uri);
        Assert.Equal(expectedDescription, value.Description);
        Assert.Equal(expectedIsOutput, value.IsOutput);

        BetaManagedAgentsBedrockSessionResourceParams emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.Instructions);
        Assert.Null(emptyValue.MountPath);
        Assert.Null(emptyValue.Region);
        Assert.Null(emptyValue.S3Uri);
        Assert.Null(emptyValue.Description);
        Assert.Null(emptyValue.IsOutput);

        BetaManagedAgentsBedrockSessionResourceParams mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "instructions": [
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
                  ],
                  "description": [
                    "invalid"
                  ],
                  "is_output": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.Instructions);
        Assert.Null(mismatchedValue.MountPath);
        Assert.Null(mismatchedValue.Region);
        Assert.Null(mismatchedValue.S3Uri);
        Assert.Null(mismatchedValue.Description);
        Assert.Null(mismatchedValue.IsOutput);
    }
}

public class BetaManagedAgentsBedrockSessionResourceParamsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionResourceParamsType.MemoryStore)]
    [InlineData(BetaManagedAgentsBedrockSessionResourceParamsType.S3Mount)]
    [InlineData(BetaManagedAgentsBedrockSessionResourceParamsType.S3Object)]
    [InlineData(BetaManagedAgentsBedrockSessionResourceParamsType.SandboxPath)]
    public void Validation_Works(BetaManagedAgentsBedrockSessionResourceParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionResourceParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionResourceParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsBedrockSessionResourceParamsType.MemoryStore,
        350288229,
        "memory_store"
    )]
    [InlineData(BetaManagedAgentsBedrockSessionResourceParamsType.S3Mount, 962974538, "s3_mount")]
    [InlineData(
        BetaManagedAgentsBedrockSessionResourceParamsType.S3Object,
        1291557257,
        "s3_object"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionResourceParamsType.SandboxPath,
        729255067,
        "sandbox_path"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockSessionResourceParamsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionResourceParamsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionResourceParamsType>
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
            ApiEnum<string, BetaManagedAgentsBedrockSessionResourceParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionResourceParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
