using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Academy.Enrollments;

namespace Anthropic.Tests.Models.Beta.Organization.Academy.Enrollments;

public class BetaAcademyEnrollmentUserActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaAcademyEnrollmentUserActor
        {
            EmailAddress = "user@example.com",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };

        string expectedEmailAddress = "user@example.com";
        JsonElement expectedType = JsonSerializer.SerializeToElement("user_actor");
        string expectedUserID = "user_01WxYzAbCdEfGhJkMnPqRsTu";

        Assert.Equal(expectedEmailAddress, model.EmailAddress);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUserID, model.UserID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaAcademyEnrollmentUserActor
        {
            EmailAddress = "user@example.com",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAcademyEnrollmentUserActor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaAcademyEnrollmentUserActor
        {
            EmailAddress = "user@example.com",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAcademyEnrollmentUserActor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedEmailAddress = "user@example.com";
        JsonElement expectedType = JsonSerializer.SerializeToElement("user_actor");
        string expectedUserID = "user_01WxYzAbCdEfGhJkMnPqRsTu";

        Assert.Equal(expectedEmailAddress, deserialized.EmailAddress);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUserID, deserialized.UserID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaAcademyEnrollmentUserActor
        {
            EmailAddress = "user@example.com",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaAcademyEnrollmentUserActor
        {
            EmailAddress = "user@example.com",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };

        BetaAcademyEnrollmentUserActor copied = new(model);

        Assert.Equal(model, copied);
    }
}
