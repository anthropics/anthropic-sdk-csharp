using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsSandboxPathResourceParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResourceParams
        {
            Path = "/opt/reference-data",
            Description = "Rate tables for 2026",
            Instructions = "instructions",
            IsOutput = true,
        };

        string expectedPath = "/opt/reference-data";
        JsonElement expectedType = JsonSerializer.SerializeToElement("sandbox_path");
        string expectedDescription = "Rate tables for 2026";
        string expectedInstructions = "instructions";
        bool expectedIsOutput = true;

        Assert.Equal(expectedPath, model.Path);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedInstructions, model.Instructions);
        Assert.Equal(expectedIsOutput, model.IsOutput);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResourceParams
        {
            Path = "/opt/reference-data",
            Description = "Rate tables for 2026",
            Instructions = "instructions",
            IsOutput = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSandboxPathResourceParams>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResourceParams
        {
            Path = "/opt/reference-data",
            Description = "Rate tables for 2026",
            Instructions = "instructions",
            IsOutput = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSandboxPathResourceParams>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedPath = "/opt/reference-data";
        JsonElement expectedType = JsonSerializer.SerializeToElement("sandbox_path");
        string expectedDescription = "Rate tables for 2026";
        string expectedInstructions = "instructions";
        bool expectedIsOutput = true;

        Assert.Equal(expectedPath, deserialized.Path);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedInstructions, deserialized.Instructions);
        Assert.Equal(expectedIsOutput, deserialized.IsOutput);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResourceParams
        {
            Path = "/opt/reference-data",
            Description = "Rate tables for 2026",
            Instructions = "instructions",
            IsOutput = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResourceParams { Path = "/opt/reference-data" };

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
        var model = new BetaManagedAgentsSandboxPathResourceParams { Path = "/opt/reference-data" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResourceParams
        {
            Path = "/opt/reference-data",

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
        var model = new BetaManagedAgentsSandboxPathResourceParams
        {
            Path = "/opt/reference-data",

            Description = null,
            Instructions = null,
            IsOutput = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsSandboxPathResourceParams
        {
            Path = "/opt/reference-data",
            Description = "Rate tables for 2026",
            Instructions = "instructions",
            IsOutput = true,
        };

        BetaManagedAgentsSandboxPathResourceParams copied = new(model);

        Assert.Equal(model, copied);
    }
}
