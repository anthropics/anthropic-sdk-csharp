using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class BetaUserProfileEfsProgramTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaUserProfileEfsProgram
        {
            Features = new Dictionary<string, BetaUserProfileEfsFeature>()
            {
                { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
            },
            Status = BetaUserProfileProgramStatus.Active,
        };

        Dictionary<string, BetaUserProfileEfsFeature> expectedFeatures = new()
        {
            { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
            { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
            { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
        };
        ApiEnum<string, BetaUserProfileProgramStatus> expectedStatus =
            BetaUserProfileProgramStatus.Active;

        Assert.Equal(expectedFeatures.Count, model.Features.Count);
        foreach (var item in expectedFeatures)
        {
            Assert.True(model.Features.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Features[item.Key]);
        }
        Assert.Equal(expectedStatus, model.Status);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaUserProfileEfsProgram
        {
            Features = new Dictionary<string, BetaUserProfileEfsFeature>()
            {
                { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
            },
            Status = BetaUserProfileProgramStatus.Active,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfileEfsProgram>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaUserProfileEfsProgram
        {
            Features = new Dictionary<string, BetaUserProfileEfsFeature>()
            {
                { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
            },
            Status = BetaUserProfileProgramStatus.Active,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfileEfsProgram>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Dictionary<string, BetaUserProfileEfsFeature> expectedFeatures = new()
        {
            { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
            { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
            { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
        };
        ApiEnum<string, BetaUserProfileProgramStatus> expectedStatus =
            BetaUserProfileProgramStatus.Active;

        Assert.Equal(expectedFeatures.Count, deserialized.Features.Count);
        foreach (var item in expectedFeatures)
        {
            Assert.True(deserialized.Features.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Features[item.Key]);
        }
        Assert.Equal(expectedStatus, deserialized.Status);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaUserProfileEfsProgram
        {
            Features = new Dictionary<string, BetaUserProfileEfsFeature>()
            {
                { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
            },
            Status = BetaUserProfileProgramStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaUserProfileEfsProgram
        {
            Features = new Dictionary<string, BetaUserProfileEfsFeature>()
            {
                { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
            },
            Status = BetaUserProfileProgramStatus.Active,
        };

        BetaUserProfileEfsProgram copied = new(model);

        Assert.Equal(model, copied);
    }
}
