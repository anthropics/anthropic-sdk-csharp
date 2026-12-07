using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class BetaUserProfileCyberRequirementsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaUserProfileCyberRequirements
        {
            DataRetention = true,
            HumanReview = true,
        };

        bool expectedDataRetention = true;
        bool expectedHumanReview = true;

        Assert.Equal(expectedDataRetention, model.DataRetention);
        Assert.Equal(expectedHumanReview, model.HumanReview);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaUserProfileCyberRequirements
        {
            DataRetention = true,
            HumanReview = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfileCyberRequirements>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaUserProfileCyberRequirements
        {
            DataRetention = true,
            HumanReview = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfileCyberRequirements>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedDataRetention = true;
        bool expectedHumanReview = true;

        Assert.Equal(expectedDataRetention, deserialized.DataRetention);
        Assert.Equal(expectedHumanReview, deserialized.HumanReview);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaUserProfileCyberRequirements
        {
            DataRetention = true,
            HumanReview = true,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaUserProfileCyberRequirements
        {
            DataRetention = true,
            HumanReview = true,
        };

        BetaUserProfileCyberRequirements copied = new(model);

        Assert.Equal(model, copied);
    }
}
