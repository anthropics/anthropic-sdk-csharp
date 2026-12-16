using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsIamUserActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsIamUserActor { Arn = "arn", IamUserID = "iam_user_id" };

        string expectedArn = "arn";
        string expectedIamUserID = "iam_user_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("iam_user_actor");

        Assert.Equal(expectedArn, model.Arn);
        Assert.Equal(expectedIamUserID, model.IamUserID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsIamUserActor { Arn = "arn", IamUserID = "iam_user_id" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsIamUserActor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsIamUserActor { Arn = "arn", IamUserID = "iam_user_id" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsIamUserActor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedArn = "arn";
        string expectedIamUserID = "iam_user_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("iam_user_actor");

        Assert.Equal(expectedArn, deserialized.Arn);
        Assert.Equal(expectedIamUserID, deserialized.IamUserID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsIamUserActor { Arn = "arn", IamUserID = "iam_user_id" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsIamUserActor { Arn = "arn", IamUserID = "iam_user_id" };

        BetaManagedAgentsIamUserActor copied = new(model);

        Assert.Equal(model, copied);
    }
}
