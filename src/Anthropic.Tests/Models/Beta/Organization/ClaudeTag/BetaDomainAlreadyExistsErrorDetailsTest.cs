using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag;

public class BetaDomainAlreadyExistsErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaDomainAlreadyExistsErrorDetails { DomainID = "domain_id" };

        string expectedDomainID = "domain_id";
        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("domain_already_exists");

        Assert.Equal(expectedDomainID, model.DomainID);
        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaDomainAlreadyExistsErrorDetails { DomainID = "domain_id" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDomainAlreadyExistsErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaDomainAlreadyExistsErrorDetails { DomainID = "domain_id" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDomainAlreadyExistsErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedDomainID = "domain_id";
        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("domain_already_exists");

        Assert.Equal(expectedDomainID, deserialized.DomainID);
        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaDomainAlreadyExistsErrorDetails { DomainID = "domain_id" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaDomainAlreadyExistsErrorDetails { DomainID = "domain_id" };

        BetaDomainAlreadyExistsErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
