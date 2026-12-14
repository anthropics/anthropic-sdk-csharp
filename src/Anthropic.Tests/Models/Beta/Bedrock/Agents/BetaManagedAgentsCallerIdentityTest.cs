using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsCallerIdentityTest : TestBase
{
    [Fact]
    public void PersonActorValidationWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsPersonActor()
        {
            Issuer = "issuer",
            Subject = "subject",
        };
        value.Validate();
    }

    [Fact]
    public void RoleActorValidationWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn",
            RoleID = "role_id",
        };
        value.Validate();
    }

    [Fact]
    public void IamUserActorValidationWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsIamUserActor()
        {
            Arn = "arn",
            IamUserID = "iam_user_id",
        };
        value.Validate();
    }

    [Fact]
    public void RootUserActorValidationWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsRootUserActor("arn");
        value.Validate();
    }

    [Fact]
    public void PersonActorSerializationRoundtripWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsPersonActor()
        {
            Issuer = "issuer",
            Subject = "subject",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsCallerIdentity>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RoleActorSerializationRoundtripWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn",
            RoleID = "role_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsCallerIdentity>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void IamUserActorSerializationRoundtripWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsIamUserActor()
        {
            Arn = "arn",
            IamUserID = "iam_user_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsCallerIdentity>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RootUserActorSerializationRoundtripWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsRootUserActor("arn");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsCallerIdentity>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PersonActorTypeWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsPersonActor()
        {
            Issuer = "issuer",
            Subject = "subject",
        };
        Assert.Equal(BetaManagedAgentsCallerIdentityType.PersonActor, value.Type.Value());
    }

    [Fact]
    public void RoleActorTypeWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn",
            RoleID = "role_id",
        };
        Assert.Equal(BetaManagedAgentsCallerIdentityType.RoleActor, value.Type.Value());
    }

    [Fact]
    public void IamUserActorTypeWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsIamUserActor()
        {
            Arn = "arn",
            IamUserID = "iam_user_id",
        };
        Assert.Equal(BetaManagedAgentsCallerIdentityType.IamUserActor, value.Type.Value());
    }

    [Fact]
    public void RootUserActorTypeWorks()
    {
        BetaManagedAgentsCallerIdentity value = new BetaManagedAgentsRootUserActor("arn");
        Assert.Equal(BetaManagedAgentsCallerIdentityType.RootUserActor, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsCallerIdentity value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "role_actor",
                  "arn": "arn"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsCallerIdentityType> expectedType =
            BetaManagedAgentsCallerIdentityType.RoleActor;
        string expectedArn = "arn";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedArn, value.Arn);

        BetaManagedAgentsCallerIdentity emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.Arn);

        BetaManagedAgentsCallerIdentity mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "arn": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.Arn);
    }
}

public class BetaManagedAgentsCallerIdentityTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsCallerIdentityType.PersonActor)]
    [InlineData(BetaManagedAgentsCallerIdentityType.RoleActor)]
    [InlineData(BetaManagedAgentsCallerIdentityType.IamUserActor)]
    [InlineData(BetaManagedAgentsCallerIdentityType.RootUserActor)]
    public void Validation_Works(BetaManagedAgentsCallerIdentityType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsCallerIdentityType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsCallerIdentityType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsCallerIdentityType.PersonActor, 854578599, "person_actor")]
    [InlineData(BetaManagedAgentsCallerIdentityType.RoleActor, 62635179, "role_actor")]
    [InlineData(BetaManagedAgentsCallerIdentityType.IamUserActor, 1486377292, "iam_user_actor")]
    [InlineData(BetaManagedAgentsCallerIdentityType.RootUserActor, 2124639097, "root_user_actor")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsCallerIdentityType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsCallerIdentityType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsCallerIdentityType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsCallerIdentityType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsCallerIdentityType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
