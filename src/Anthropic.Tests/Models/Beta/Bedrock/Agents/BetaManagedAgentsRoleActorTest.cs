using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsRoleActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsRoleActor { Arn = "arn", RoleID = "role_id" };

        string expectedArn = "arn";
        string expectedRoleID = "role_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("role_actor");

        Assert.Equal(expectedArn, model.Arn);
        Assert.Equal(expectedRoleID, model.RoleID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsRoleActor { Arn = "arn", RoleID = "role_id" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsRoleActor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsRoleActor { Arn = "arn", RoleID = "role_id" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsRoleActor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedArn = "arn";
        string expectedRoleID = "role_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("role_actor");

        Assert.Equal(expectedArn, deserialized.Arn);
        Assert.Equal(expectedRoleID, deserialized.RoleID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsRoleActor { Arn = "arn", RoleID = "role_id" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsRoleActor { Arn = "arn", RoleID = "role_id" };

        BetaManagedAgentsRoleActor copied = new(model);

        Assert.Equal(model, copied);
    }
}
