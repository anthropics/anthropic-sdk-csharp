using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.UserProfiles.EligibilityLists;

namespace Anthropic.Tests.Models.Beta.UserProfiles.EligibilityLists;

public class BetaEligibilityListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaEligibilityList
        {
            ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
            CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
            File = new()
            {
                Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                SizeBytes = 5641440,
            },
            Policy = "efs_edc_20261119",
        };

        string expectedID = "elst_011CZkZEw1jJdr7oATSiWoB2";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z");
        BetaEligibilityListFile expectedFile = new()
        {
            Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
            SizeBytes = 5641440,
        };
        string expectedPolicy = "efs_edc_20261119";
        JsonElement expectedType = JsonSerializer.SerializeToElement("eligibility_list");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedFile, model.File);
        Assert.Equal(expectedPolicy, model.Policy);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaEligibilityList
        {
            ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
            CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
            File = new()
            {
                Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                SizeBytes = 5641440,
            },
            Policy = "efs_edc_20261119",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaEligibilityList>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaEligibilityList
        {
            ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
            CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
            File = new()
            {
                Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                SizeBytes = 5641440,
            },
            Policy = "efs_edc_20261119",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaEligibilityList>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "elst_011CZkZEw1jJdr7oATSiWoB2";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z");
        BetaEligibilityListFile expectedFile = new()
        {
            Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
            SizeBytes = 5641440,
        };
        string expectedPolicy = "efs_edc_20261119";
        JsonElement expectedType = JsonSerializer.SerializeToElement("eligibility_list");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedFile, deserialized.File);
        Assert.Equal(expectedPolicy, deserialized.Policy);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaEligibilityList
        {
            ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
            CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
            File = new()
            {
                Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                SizeBytes = 5641440,
            },
            Policy = "efs_edc_20261119",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaEligibilityList
        {
            ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
            CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
            File = new()
            {
                Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                SizeBytes = 5641440,
            },
            Policy = "efs_edc_20261119",
        };

        BetaEligibilityList copied = new(model);

        Assert.Equal(model, copied);
    }
}
