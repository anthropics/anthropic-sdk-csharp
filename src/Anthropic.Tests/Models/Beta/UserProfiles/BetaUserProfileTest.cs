using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class BetaUserProfileTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaUserProfile
        {
            ID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            AccessType = BetaUserProfileAccessType.Application,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            EnforcementActions = [],
            EnforcementStatus = BetaUserProfileEnforcementStatus.Unrestricted,
            ExternalUserDetails = new()
            {
                AccountStatus = AccountStatus.Active,
                Country = "US",
                EmailHash = null,
                EntityType = EntityType.Business,
                NameHash = null,
                OnboardedAt = DateTimeOffset.Parse("2024-11-02T08:15:00Z"),
                ReferenceID = "user_12345",
            },
            Metadata = new Dictionary<string, string>(),
            Name = "Example User",
            PolicyAttestations = new Dictionary<string, BetaUserProfilePolicyAttestation>(),
            Programs = new()
            {
                Cyber = new()
                {
                    Requirements = null,
                    Status = BetaUserProfileProgramStatus.Active,
                    Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                    {
                        { "a", new(Status.Inactive) },
                        { "b", new(Status.Inactive) },
                        { "c", new(Status.Inactive) },
                    },
                },
                Efs = null,
            },
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string expectedID = "uprof_011CZkZCu8hGbp5mYRQgUmz9";
        ApiEnum<string, BetaUserProfileAccessType> expectedAccessType =
            BetaUserProfileAccessType.Application;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        List<BetaUserProfileEnforcementAction> expectedEnforcementActions = [];
        ApiEnum<string, BetaUserProfileEnforcementStatus> expectedEnforcementStatus =
            BetaUserProfileEnforcementStatus.Unrestricted;
        BetaUserProfileExternalUserDetails expectedExternalUserDetails = new()
        {
            AccountStatus = AccountStatus.Active,
            Country = "US",
            EmailHash = null,
            EntityType = EntityType.Business,
            NameHash = null,
            OnboardedAt = DateTimeOffset.Parse("2024-11-02T08:15:00Z"),
            ReferenceID = "user_12345",
        };
        Dictionary<string, string> expectedMetadata = new();
        string expectedName = "Example User";
        Dictionary<string, BetaUserProfilePolicyAttestation> expectedPolicyAttestations = new();
        BetaUserProfilePrograms expectedPrograms = new()
        {
            Cyber = new()
            {
                Requirements = null,
                Status = BetaUserProfileProgramStatus.Active,
                Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                {
                    { "a", new(Status.Inactive) },
                    { "b", new(Status.Inactive) },
                    { "c", new(Status.Inactive) },
                },
            },
            Efs = null,
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("user_profile");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAccessType, model.AccessType);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedEnforcementActions.Count, model.EnforcementActions.Count);
        for (int i = 0; i < expectedEnforcementActions.Count; i++)
        {
            Assert.Equal(expectedEnforcementActions[i], model.EnforcementActions[i]);
        }
        Assert.Equal(expectedEnforcementStatus, model.EnforcementStatus);
        Assert.Equal(expectedExternalUserDetails, model.ExternalUserDetails);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPolicyAttestations.Count, model.PolicyAttestations.Count);
        foreach (var item in expectedPolicyAttestations)
        {
            Assert.True(model.PolicyAttestations.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.PolicyAttestations[item.Key]);
        }
        Assert.Equal(expectedPrograms, model.Programs);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaUserProfile
        {
            ID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            AccessType = BetaUserProfileAccessType.Application,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            EnforcementActions = [],
            EnforcementStatus = BetaUserProfileEnforcementStatus.Unrestricted,
            ExternalUserDetails = new()
            {
                AccountStatus = AccountStatus.Active,
                Country = "US",
                EmailHash = null,
                EntityType = EntityType.Business,
                NameHash = null,
                OnboardedAt = DateTimeOffset.Parse("2024-11-02T08:15:00Z"),
                ReferenceID = "user_12345",
            },
            Metadata = new Dictionary<string, string>(),
            Name = "Example User",
            PolicyAttestations = new Dictionary<string, BetaUserProfilePolicyAttestation>(),
            Programs = new()
            {
                Cyber = new()
                {
                    Requirements = null,
                    Status = BetaUserProfileProgramStatus.Active,
                    Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                    {
                        { "a", new(Status.Inactive) },
                        { "b", new(Status.Inactive) },
                        { "c", new(Status.Inactive) },
                    },
                },
                Efs = null,
            },
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfile>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaUserProfile
        {
            ID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            AccessType = BetaUserProfileAccessType.Application,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            EnforcementActions = [],
            EnforcementStatus = BetaUserProfileEnforcementStatus.Unrestricted,
            ExternalUserDetails = new()
            {
                AccountStatus = AccountStatus.Active,
                Country = "US",
                EmailHash = null,
                EntityType = EntityType.Business,
                NameHash = null,
                OnboardedAt = DateTimeOffset.Parse("2024-11-02T08:15:00Z"),
                ReferenceID = "user_12345",
            },
            Metadata = new Dictionary<string, string>(),
            Name = "Example User",
            PolicyAttestations = new Dictionary<string, BetaUserProfilePolicyAttestation>(),
            Programs = new()
            {
                Cyber = new()
                {
                    Requirements = null,
                    Status = BetaUserProfileProgramStatus.Active,
                    Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                    {
                        { "a", new(Status.Inactive) },
                        { "b", new(Status.Inactive) },
                        { "c", new(Status.Inactive) },
                    },
                },
                Efs = null,
            },
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfile>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "uprof_011CZkZCu8hGbp5mYRQgUmz9";
        ApiEnum<string, BetaUserProfileAccessType> expectedAccessType =
            BetaUserProfileAccessType.Application;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        List<BetaUserProfileEnforcementAction> expectedEnforcementActions = [];
        ApiEnum<string, BetaUserProfileEnforcementStatus> expectedEnforcementStatus =
            BetaUserProfileEnforcementStatus.Unrestricted;
        BetaUserProfileExternalUserDetails expectedExternalUserDetails = new()
        {
            AccountStatus = AccountStatus.Active,
            Country = "US",
            EmailHash = null,
            EntityType = EntityType.Business,
            NameHash = null,
            OnboardedAt = DateTimeOffset.Parse("2024-11-02T08:15:00Z"),
            ReferenceID = "user_12345",
        };
        Dictionary<string, string> expectedMetadata = new();
        string expectedName = "Example User";
        Dictionary<string, BetaUserProfilePolicyAttestation> expectedPolicyAttestations = new();
        BetaUserProfilePrograms expectedPrograms = new()
        {
            Cyber = new()
            {
                Requirements = null,
                Status = BetaUserProfileProgramStatus.Active,
                Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                {
                    { "a", new(Status.Inactive) },
                    { "b", new(Status.Inactive) },
                    { "c", new(Status.Inactive) },
                },
            },
            Efs = null,
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("user_profile");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAccessType, deserialized.AccessType);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedEnforcementActions.Count, deserialized.EnforcementActions.Count);
        for (int i = 0; i < expectedEnforcementActions.Count; i++)
        {
            Assert.Equal(expectedEnforcementActions[i], deserialized.EnforcementActions[i]);
        }
        Assert.Equal(expectedEnforcementStatus, deserialized.EnforcementStatus);
        Assert.Equal(expectedExternalUserDetails, deserialized.ExternalUserDetails);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPolicyAttestations.Count, deserialized.PolicyAttestations.Count);
        foreach (var item in expectedPolicyAttestations)
        {
            Assert.True(deserialized.PolicyAttestations.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.PolicyAttestations[item.Key]);
        }
        Assert.Equal(expectedPrograms, deserialized.Programs);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaUserProfile
        {
            ID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            AccessType = BetaUserProfileAccessType.Application,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            EnforcementActions = [],
            EnforcementStatus = BetaUserProfileEnforcementStatus.Unrestricted,
            ExternalUserDetails = new()
            {
                AccountStatus = AccountStatus.Active,
                Country = "US",
                EmailHash = null,
                EntityType = EntityType.Business,
                NameHash = null,
                OnboardedAt = DateTimeOffset.Parse("2024-11-02T08:15:00Z"),
                ReferenceID = "user_12345",
            },
            Metadata = new Dictionary<string, string>(),
            Name = "Example User",
            PolicyAttestations = new Dictionary<string, BetaUserProfilePolicyAttestation>(),
            Programs = new()
            {
                Cyber = new()
                {
                    Requirements = null,
                    Status = BetaUserProfileProgramStatus.Active,
                    Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                    {
                        { "a", new(Status.Inactive) },
                        { "b", new(Status.Inactive) },
                        { "c", new(Status.Inactive) },
                    },
                },
                Efs = null,
            },
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaUserProfile
        {
            ID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            AccessType = BetaUserProfileAccessType.Application,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            EnforcementActions = [],
            EnforcementStatus = BetaUserProfileEnforcementStatus.Unrestricted,
            ExternalUserDetails = new()
            {
                AccountStatus = AccountStatus.Active,
                Country = "US",
                EmailHash = null,
                EntityType = EntityType.Business,
                NameHash = null,
                OnboardedAt = DateTimeOffset.Parse("2024-11-02T08:15:00Z"),
                ReferenceID = "user_12345",
            },
            Metadata = new Dictionary<string, string>(),
            Name = "Example User",
            PolicyAttestations = new Dictionary<string, BetaUserProfilePolicyAttestation>(),
            Programs = new()
            {
                Cyber = new()
                {
                    Requirements = null,
                    Status = BetaUserProfileProgramStatus.Active,
                    Tiers = new Dictionary<string, BetaUserProfileCyberTier>()
                    {
                        { "a", new(Status.Inactive) },
                        { "b", new(Status.Inactive) },
                        { "c", new(Status.Inactive) },
                    },
                },
                Efs = null,
            },
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };

        BetaUserProfile copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaUserProfileAccessTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaUserProfileAccessType.Application)]
    [InlineData(BetaUserProfileAccessType.Passthrough)]
    public void Validation_Works(BetaUserProfileAccessType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfileAccessType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaUserProfileAccessType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaUserProfileAccessType.Application, 0, "application")]
    [InlineData(BetaUserProfileAccessType.Passthrough, 1, "passthrough")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaUserProfileAccessType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfileAccessType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaUserProfileAccessType>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaUserProfileAccessType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaUserProfileAccessType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
