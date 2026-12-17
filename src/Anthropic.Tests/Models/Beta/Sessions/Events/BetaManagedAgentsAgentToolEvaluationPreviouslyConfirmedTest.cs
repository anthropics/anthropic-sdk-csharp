using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Sessions.Events;

public class BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed
        {
            ConfirmationID = "confirmation_id",
        };

        string expectedConfirmationID = "confirmation_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("previously_confirmed");

        Assert.Equal(expectedConfirmationID, model.ConfirmationID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed
        {
            ConfirmationID = "confirmation_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed
        {
            ConfirmationID = "confirmation_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedConfirmationID = "confirmation_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("previously_confirmed");

        Assert.Equal(expectedConfirmationID, deserialized.ConfirmationID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed
        {
            ConfirmationID = "confirmation_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed
        {
            ConfirmationID = "confirmation_id",
        };

        BetaManagedAgentsAgentToolEvaluationPreviouslyConfirmed copied = new(model);

        Assert.Equal(model, copied);
    }
}
