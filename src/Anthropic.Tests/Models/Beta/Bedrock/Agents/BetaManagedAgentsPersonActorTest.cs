using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsPersonActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsPersonActor { Issuer = "issuer", Subject = "subject" };

        string expectedIssuer = "issuer";
        string expectedSubject = "subject";
        JsonElement expectedType = JsonSerializer.SerializeToElement("person_actor");

        Assert.Equal(expectedIssuer, model.Issuer);
        Assert.Equal(expectedSubject, model.Subject);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsPersonActor { Issuer = "issuer", Subject = "subject" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsPersonActor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsPersonActor { Issuer = "issuer", Subject = "subject" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsPersonActor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedIssuer = "issuer";
        string expectedSubject = "subject";
        JsonElement expectedType = JsonSerializer.SerializeToElement("person_actor");

        Assert.Equal(expectedIssuer, deserialized.Issuer);
        Assert.Equal(expectedSubject, deserialized.Subject);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsPersonActor { Issuer = "issuer", Subject = "subject" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsPersonActor { Issuer = "issuer", Subject = "subject" };

        BetaManagedAgentsPersonActor copied = new(model);

        Assert.Equal(model, copied);
    }
}
