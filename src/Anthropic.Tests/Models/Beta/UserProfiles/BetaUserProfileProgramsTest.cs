using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class BetaUserProfileProgramsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaUserProfilePrograms
        {
            Cyber = new()
            {
                Requirements = new() { DataRetention = true, HumanReview = true },
                Status = BetaUserProfileProgramStatus.Active,
                Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                {
                    { "a", new(Status.Inactive) },
                    { "b", new(Status.Active) },
                    { "c", new(Status.Inactive) },
                },
            },
            Efs = new()
            {
                Features = new Dictionary<string, BetaUserProfileEfsFeature>()
                {
                    { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                    { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                    { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                },
                Status = BetaUserProfileProgramStatus.Active,
            },
        };

        BetaUserProfileCyberProgram expectedCyber = new()
        {
            Requirements = new() { DataRetention = true, HumanReview = true },
            Status = BetaUserProfileProgramStatus.Active,
            Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
            {
                { "a", new(Status.Inactive) },
                { "b", new(Status.Active) },
                { "c", new(Status.Inactive) },
            },
        };
        BetaUserProfileEfsProgram expectedEfs = new()
        {
            Features = new Dictionary<string, BetaUserProfileEfsFeature>()
            {
                { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
            },
            Status = BetaUserProfileProgramStatus.Active,
        };

        Assert.Equal(expectedCyber, model.Cyber);
        Assert.Equal(expectedEfs, model.Efs);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaUserProfilePrograms
        {
            Cyber = new()
            {
                Requirements = new() { DataRetention = true, HumanReview = true },
                Status = BetaUserProfileProgramStatus.Active,
                Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                {
                    { "a", new(Status.Inactive) },
                    { "b", new(Status.Active) },
                    { "c", new(Status.Inactive) },
                },
            },
            Efs = new()
            {
                Features = new Dictionary<string, BetaUserProfileEfsFeature>()
                {
                    { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                    { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                    { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                },
                Status = BetaUserProfileProgramStatus.Active,
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfilePrograms>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaUserProfilePrograms
        {
            Cyber = new()
            {
                Requirements = new() { DataRetention = true, HumanReview = true },
                Status = BetaUserProfileProgramStatus.Active,
                Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                {
                    { "a", new(Status.Inactive) },
                    { "b", new(Status.Active) },
                    { "c", new(Status.Inactive) },
                },
            },
            Efs = new()
            {
                Features = new Dictionary<string, BetaUserProfileEfsFeature>()
                {
                    { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                    { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                    { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                },
                Status = BetaUserProfileProgramStatus.Active,
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfilePrograms>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaUserProfileCyberProgram expectedCyber = new()
        {
            Requirements = new() { DataRetention = true, HumanReview = true },
            Status = BetaUserProfileProgramStatus.Active,
            Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
            {
                { "a", new(Status.Inactive) },
                { "b", new(Status.Active) },
                { "c", new(Status.Inactive) },
            },
        };
        BetaUserProfileEfsProgram expectedEfs = new()
        {
            Features = new Dictionary<string, BetaUserProfileEfsFeature>()
            {
                { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
            },
            Status = BetaUserProfileProgramStatus.Active,
        };

        Assert.Equal(expectedCyber, deserialized.Cyber);
        Assert.Equal(expectedEfs, deserialized.Efs);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaUserProfilePrograms
        {
            Cyber = new()
            {
                Requirements = new() { DataRetention = true, HumanReview = true },
                Status = BetaUserProfileProgramStatus.Active,
                Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                {
                    { "a", new(Status.Inactive) },
                    { "b", new(Status.Active) },
                    { "c", new(Status.Inactive) },
                },
            },
            Efs = new()
            {
                Features = new Dictionary<string, BetaUserProfileEfsFeature>()
                {
                    { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                    { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                    { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                },
                Status = BetaUserProfileProgramStatus.Active,
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaUserProfilePrograms
        {
            Cyber = new()
            {
                Requirements = new() { DataRetention = true, HumanReview = true },
                Status = BetaUserProfileProgramStatus.Active,
                Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                {
                    { "a", new(Status.Inactive) },
                    { "b", new(Status.Active) },
                    { "c", new(Status.Inactive) },
                },
            },
            Efs = new()
            {
                Features = new Dictionary<string, BetaUserProfileEfsFeature>()
                {
                    { "data_retention_exemption", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                    { "cmek", new(BetaUserProfileEfsFeatureStatus.Active) },
                    { "storage", new(BetaUserProfileEfsFeatureStatus.Inactive) },
                },
                Status = BetaUserProfileProgramStatus.Active,
            },
        };

        BetaUserProfilePrograms copied = new(model);

        Assert.Equal(model, copied);
    }
}
