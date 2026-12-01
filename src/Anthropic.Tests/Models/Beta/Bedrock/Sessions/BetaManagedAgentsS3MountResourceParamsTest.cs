using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsS3MountResourceParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3MountResourceParams
        {
            MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
            Description = "The documents filed with claim 2291",
            Instructions = "Cite the file and page for every fact you take from these.",
            IsOutput = true,
        };

        ApiEnum<string, BetaManagedAgentsS3MountResourceParamsMountAs> expectedMountAs =
            BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly;
        string expectedMountPath = "/mnt/claim";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/claims/2291/";
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_mount");
        string expectedDescription = "The documents filed with claim 2291";
        string expectedInstructions = "Cite the file and page for every fact you take from these.";
        bool expectedIsOutput = true;

        Assert.Equal(expectedMountAs, model.MountAs);
        Assert.Equal(expectedMountPath, model.MountPath);
        Assert.Equal(expectedRegion, model.Region);
        Assert.Equal(expectedS3Uri, model.S3Uri);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedInstructions, model.Instructions);
        Assert.Equal(expectedIsOutput, model.IsOutput);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3MountResourceParams
        {
            MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
            Description = "The documents filed with claim 2291",
            Instructions = "Cite the file and page for every fact you take from these.",
            IsOutput = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3MountResourceParams>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsS3MountResourceParams
        {
            MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
            Description = "The documents filed with claim 2291",
            Instructions = "Cite the file and page for every fact you take from these.",
            IsOutput = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3MountResourceParams>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, BetaManagedAgentsS3MountResourceParamsMountAs> expectedMountAs =
            BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly;
        string expectedMountPath = "/mnt/claim";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/claims/2291/";
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_mount");
        string expectedDescription = "The documents filed with claim 2291";
        string expectedInstructions = "Cite the file and page for every fact you take from these.";
        bool expectedIsOutput = true;

        Assert.Equal(expectedMountAs, deserialized.MountAs);
        Assert.Equal(expectedMountPath, deserialized.MountPath);
        Assert.Equal(expectedRegion, deserialized.Region);
        Assert.Equal(expectedS3Uri, deserialized.S3Uri);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedInstructions, deserialized.Instructions);
        Assert.Equal(expectedIsOutput, deserialized.IsOutput);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsS3MountResourceParams
        {
            MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
            Description = "The documents filed with claim 2291",
            Instructions = "Cite the file and page for every fact you take from these.",
            IsOutput = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsS3MountResourceParams
        {
            MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.Instructions);
        Assert.False(model.RawData.ContainsKey("instructions"));
        Assert.Null(model.IsOutput);
        Assert.False(model.RawData.ContainsKey("is_output"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsS3MountResourceParams
        {
            MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaManagedAgentsS3MountResourceParams
        {
            MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",

            Description = null,
            Instructions = null,
            IsOutput = null,
        };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.Instructions);
        Assert.True(model.RawData.ContainsKey("instructions"));
        Assert.Null(model.IsOutput);
        Assert.True(model.RawData.ContainsKey("is_output"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsS3MountResourceParams
        {
            MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",

            Description = null,
            Instructions = null,
            IsOutput = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsS3MountResourceParams
        {
            MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
            MountPath = "/mnt/claim",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/claims/2291/",
            Description = "The documents filed with claim 2291",
            Instructions = "Cite the file and page for every fact you take from these.",
            IsOutput = true,
        };

        BetaManagedAgentsS3MountResourceParams copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaManagedAgentsS3MountResourceParamsMountAsTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite)]
    [InlineData(BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly)]
    public void Validation_Works(BetaManagedAgentsS3MountResourceParamsMountAs rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsS3MountResourceParamsMountAs> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsS3MountResourceParamsMountAs>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite, 1111148852, "read_write")]
    [InlineData(BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly, 1290307723, "read_only")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsS3MountResourceParamsMountAs rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsS3MountResourceParamsMountAs> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsS3MountResourceParamsMountAs>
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
            ApiEnum<string, BetaManagedAgentsS3MountResourceParamsMountAs>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsS3MountResourceParamsMountAs>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
