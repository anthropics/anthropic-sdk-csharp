using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.UserProfiles.EligibilityLists;

namespace Anthropic.Tests.Models.Beta.UserProfiles.EligibilityLists;

public class BetaEligibilityListNotFoundErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaEligibilityListNotFoundErrorDetails { };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "eligibility_list_not_found"
        );

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaEligibilityListNotFoundErrorDetails { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaEligibilityListNotFoundErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaEligibilityListNotFoundErrorDetails { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaEligibilityListNotFoundErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "eligibility_list_not_found"
        );

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaEligibilityListNotFoundErrorDetails { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaEligibilityListNotFoundErrorDetails { };

        BetaEligibilityListNotFoundErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
