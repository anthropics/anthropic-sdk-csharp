using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class UserProfileUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new UserProfileUpdateParams
        {
            UserProfileID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            AccessType = UserProfileUpdateParamsAccessType.Application,
            ExternalUserDetails = new()
            {
                AccountStatus = BetaUserProfileExternalUserDetailsParamsAccountStatus.Suspended,
                Country = "SE",
                EmailHash = "x",
                EntityType = BetaUserProfileExternalUserDetailsParamsEntityType.Individual,
                NameHash = "x",
                OnboardedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ReferenceID = "x",
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "x",
            PolicyAttestations = new Dictionary<string, BetaUserProfilePolicyAttestationParams?>()
            {
                { "foo", new BetaUserProfilePolicyAttestationListMatch("eligibility_list_id") },
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        string expectedUserProfileID = "uprof_011CZkZCu8hGbp5mYRQgUmz9";
        ApiEnum<string, UserProfileUpdateParamsAccessType> expectedAccessType =
            UserProfileUpdateParamsAccessType.Application;
        BetaUserProfileExternalUserDetailsParams expectedExternalUserDetails = new()
        {
            AccountStatus = BetaUserProfileExternalUserDetailsParamsAccountStatus.Suspended,
            Country = "SE",
            EmailHash = "x",
            EntityType = BetaUserProfileExternalUserDetailsParamsEntityType.Individual,
            NameHash = "x",
            OnboardedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ReferenceID = "x",
        };
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "x";
        Dictionary<string, BetaUserProfilePolicyAttestationParams?> expectedPolicyAttestations =
            new()
            {
                { "foo", new BetaUserProfilePolicyAttestationListMatch("eligibility_list_id") },
            };
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];
        string expectedWorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy";

        Assert.Equal(expectedUserProfileID, parameters.UserProfileID);
        Assert.Equal(expectedAccessType, parameters.AccessType);
        Assert.Equal(expectedExternalUserDetails, parameters.ExternalUserDetails);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, parameters.Name);
        Assert.NotNull(parameters.PolicyAttestations);
        Assert.Equal(expectedPolicyAttestations.Count, parameters.PolicyAttestations.Count);
        foreach (var item in expectedPolicyAttestations)
        {
            Assert.True(parameters.PolicyAttestations.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.PolicyAttestations[item.Key]);
        }
        Assert.NotNull(parameters.Betas);
        Assert.Equal(expectedBetas.Count, parameters.Betas.Count);
        for (int i = 0; i < expectedBetas.Count; i++)
        {
            Assert.Equal(expectedBetas[i], parameters.Betas[i]);
        }
        Assert.Equal(expectedWorkspaceID, parameters.WorkspaceID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new UserProfileUpdateParams
        {
            UserProfileID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            AccessType = UserProfileUpdateParamsAccessType.Application,
            Name = "x",
        };

        Assert.Null(parameters.ExternalUserDetails);
        Assert.False(parameters.RawBodyData.ContainsKey("external_user_details"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.PolicyAttestations);
        Assert.False(parameters.RawBodyData.ContainsKey("policy_attestations"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new UserProfileUpdateParams
        {
            UserProfileID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            AccessType = UserProfileUpdateParamsAccessType.Application,
            Name = "x",

            // Null should be interpreted as omitted for these properties
            ExternalUserDetails = null,
            Metadata = null,
            PolicyAttestations = null,
            Betas = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.ExternalUserDetails);
        Assert.False(parameters.RawBodyData.ContainsKey("external_user_details"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.PolicyAttestations);
        Assert.False(parameters.RawBodyData.ContainsKey("policy_attestations"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new UserProfileUpdateParams
        {
            UserProfileID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            AccessType = UserProfileUpdateParamsAccessType.Application,
            ExternalUserDetails = new()
            {
                AccountStatus = BetaUserProfileExternalUserDetailsParamsAccountStatus.Suspended,
                Country = "SE",
                EmailHash = "x",
                EntityType = BetaUserProfileExternalUserDetailsParamsEntityType.Individual,
                NameHash = "x",
                OnboardedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ReferenceID = "x",
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "x",
            PolicyAttestations = new Dictionary<string, BetaUserProfilePolicyAttestationParams?>()
            {
                { "foo", new BetaUserProfilePolicyAttestationListMatch("eligibility_list_id") },
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        } with
        {
            // Null should be interpreted as omitted for these properties
            ExternalUserDetails = null,
            Metadata = null,
            PolicyAttestations = null,
            Betas = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.ExternalUserDetails);
        Assert.False(parameters.RawBodyData.ContainsKey("external_user_details"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.PolicyAttestations);
        Assert.False(parameters.RawBodyData.ContainsKey("policy_attestations"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new UserProfileUpdateParams
        {
            UserProfileID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            ExternalUserDetails = new()
            {
                AccountStatus = BetaUserProfileExternalUserDetailsParamsAccountStatus.Suspended,
                Country = "SE",
                EmailHash = "x",
                EntityType = BetaUserProfileExternalUserDetailsParamsEntityType.Individual,
                NameHash = "x",
                OnboardedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ReferenceID = "x",
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PolicyAttestations = new Dictionary<string, BetaUserProfilePolicyAttestationParams?>()
            {
                { "foo", new BetaUserProfilePolicyAttestationListMatch("eligibility_list_id") },
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        Assert.Null(parameters.AccessType);
        Assert.False(parameters.RawBodyData.ContainsKey("access_type"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new UserProfileUpdateParams
        {
            UserProfileID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            ExternalUserDetails = new()
            {
                AccountStatus = BetaUserProfileExternalUserDetailsParamsAccountStatus.Suspended,
                Country = "SE",
                EmailHash = "x",
                EntityType = BetaUserProfileExternalUserDetailsParamsEntityType.Individual,
                NameHash = "x",
                OnboardedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ReferenceID = "x",
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PolicyAttestations = new Dictionary<string, BetaUserProfilePolicyAttestationParams?>()
            {
                { "foo", new BetaUserProfilePolicyAttestationListMatch("eligibility_list_id") },
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",

            AccessType = null,
            Name = null,
        };

        Assert.Null(parameters.AccessType);
        Assert.True(parameters.RawBodyData.ContainsKey("access_type"));
        Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void Url_Works()
    {
        UserProfileUpdateParams parameters = new()
        {
            UserProfileID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/user_profiles/uprof_011CZkZCu8hGbp5mYRQgUmz9"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        UserProfileUpdateParams parameters = new()
        {
            UserProfileID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
        Assert.Equal(
            ["wrkspc_011CZkZaBF1tNoB5wlCeusgy"],
            requestMessage.Headers.GetValues("anthropic-workspace-id")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new UserProfileUpdateParams
        {
            UserProfileID = "uprof_011CZkZCu8hGbp5mYRQgUmz9",
            AccessType = UserProfileUpdateParamsAccessType.Application,
            ExternalUserDetails = new()
            {
                AccountStatus = BetaUserProfileExternalUserDetailsParamsAccountStatus.Suspended,
                Country = "SE",
                EmailHash = "x",
                EntityType = BetaUserProfileExternalUserDetailsParamsEntityType.Individual,
                NameHash = "x",
                OnboardedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ReferenceID = "x",
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "x",
            PolicyAttestations = new Dictionary<string, BetaUserProfilePolicyAttestationParams?>()
            {
                { "foo", new BetaUserProfilePolicyAttestationListMatch("eligibility_list_id") },
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        UserProfileUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class UserProfileUpdateParamsAccessTypeTest : TestBase
{
    [Theory]
    [InlineData(UserProfileUpdateParamsAccessType.Application)]
    [InlineData(UserProfileUpdateParamsAccessType.Passthrough)]
    public void Validation_Works(UserProfileUpdateParamsAccessType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UserProfileUpdateParamsAccessType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UserProfileUpdateParamsAccessType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(UserProfileUpdateParamsAccessType.Application, 0, "application")]
    [InlineData(UserProfileUpdateParamsAccessType.Passthrough, 1, "passthrough")]
    public void EnumMemberSerializationRoundtrip_Works(
        UserProfileUpdateParamsAccessType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UserProfileUpdateParamsAccessType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, UserProfileUpdateParamsAccessType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UserProfileUpdateParamsAccessType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, UserProfileUpdateParamsAccessType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
