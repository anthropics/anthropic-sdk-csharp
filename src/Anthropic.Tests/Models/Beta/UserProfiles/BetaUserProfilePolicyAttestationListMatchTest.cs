using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class BetaUserProfilePolicyAttestationListMatchTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaUserProfilePolicyAttestationListMatch
        {
            EligibilityListID = "eligibility_list_id",
        };

        string expectedEligibilityListID = "eligibility_list_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("list");

        Assert.Equal(expectedEligibilityListID, model.EligibilityListID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaUserProfilePolicyAttestationListMatch
        {
            EligibilityListID = "eligibility_list_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfilePolicyAttestationListMatch>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaUserProfilePolicyAttestationListMatch
        {
            EligibilityListID = "eligibility_list_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfilePolicyAttestationListMatch>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedEligibilityListID = "eligibility_list_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("list");

        Assert.Equal(expectedEligibilityListID, deserialized.EligibilityListID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaUserProfilePolicyAttestationListMatch
        {
            EligibilityListID = "eligibility_list_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaUserProfilePolicyAttestationListMatch
        {
            EligibilityListID = "eligibility_list_id",
        };

        BetaUserProfilePolicyAttestationListMatch copied = new(model);

        Assert.Equal(model, copied);
    }
}
