using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsS3ObjectResourceParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResourceParams
        {
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
            Description = "description",
            Instructions = "instructions",
        };

        string expectedMountPath = "/mnt/workspace/report.xlsx";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/templates/report.xlsx";
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_object");
        string expectedDescription = "description";
        string expectedInstructions = "instructions";

        Assert.Equal(expectedMountPath, model.MountPath);
        Assert.Equal(expectedRegion, model.Region);
        Assert.Equal(expectedS3Uri, model.S3Uri);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedInstructions, model.Instructions);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResourceParams
        {
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
            Description = "description",
            Instructions = "instructions",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3ObjectResourceParams>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResourceParams
        {
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
            Description = "description",
            Instructions = "instructions",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3ObjectResourceParams>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedMountPath = "/mnt/workspace/report.xlsx";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/templates/report.xlsx";
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_object");
        string expectedDescription = "description";
        string expectedInstructions = "instructions";

        Assert.Equal(expectedMountPath, deserialized.MountPath);
        Assert.Equal(expectedRegion, deserialized.Region);
        Assert.Equal(expectedS3Uri, deserialized.S3Uri);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedInstructions, deserialized.Instructions);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResourceParams
        {
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
            Description = "description",
            Instructions = "instructions",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResourceParams
        {
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.Instructions);
        Assert.False(model.RawData.ContainsKey("instructions"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResourceParams
        {
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResourceParams
        {
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",

            Description = null,
            Instructions = null,
        };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.Instructions);
        Assert.True(model.RawData.ContainsKey("instructions"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResourceParams
        {
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",

            Description = null,
            Instructions = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsS3ObjectResourceParams
        {
            MountPath = "/mnt/workspace/report.xlsx",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/templates/report.xlsx",
            Description = "description",
            Instructions = "instructions",
        };

        BetaManagedAgentsS3ObjectResourceParams copied = new(model);

        Assert.Equal(model, copied);
    }
}
