using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.UserProfiles.EligibilityLists;

namespace Anthropic.Tests.Models.Beta.UserProfiles.EligibilityLists;

public class BetaEligibilityListFileTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaEligibilityListFile { Sha256 = "sha256", SizeBytes = 0 };

        string expectedSha256 = "sha256";
        int expectedSizeBytes = 0;

        Assert.Equal(expectedSha256, model.Sha256);
        Assert.Equal(expectedSizeBytes, model.SizeBytes);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaEligibilityListFile { Sha256 = "sha256", SizeBytes = 0 };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaEligibilityListFile>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaEligibilityListFile { Sha256 = "sha256", SizeBytes = 0 };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaEligibilityListFile>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedSha256 = "sha256";
        int expectedSizeBytes = 0;

        Assert.Equal(expectedSha256, deserialized.Sha256);
        Assert.Equal(expectedSizeBytes, deserialized.SizeBytes);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaEligibilityListFile { Sha256 = "sha256", SizeBytes = 0 };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaEligibilityListFile { Sha256 = "sha256", SizeBytes = 0 };

        BetaEligibilityListFile copied = new(model);

        Assert.Equal(model, copied);
    }
}
