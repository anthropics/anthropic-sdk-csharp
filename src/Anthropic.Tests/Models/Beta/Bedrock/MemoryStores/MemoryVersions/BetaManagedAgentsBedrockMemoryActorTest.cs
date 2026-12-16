using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

public class BetaManagedAgentsBedrockMemoryActorTest : TestBase
{
    [Fact]
    public void SessionValidationWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsBedrockSessionActor()
        {
            SessionID = "session_id",
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
        };
        value.Validate();
    }

    [Fact]
    public void PersonValidationWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsPersonActor()
        {
            Issuer = "issuer",
            Subject = "subject",
        };
        value.Validate();
    }

    [Fact]
    public void RoleValidationWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn",
            RoleID = "role_id",
        };
        value.Validate();
    }

    [Fact]
    public void IamUserValidationWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsIamUserActor()
        {
            Arn = "arn",
            IamUserID = "iam_user_id",
        };
        value.Validate();
    }

    [Fact]
    public void RootUserValidationWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsRootUserActor("arn");
        value.Validate();
    }

    [Fact]
    public void SessionSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsBedrockSessionActor()
        {
            SessionID = "session_id",
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryActor>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PersonSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsPersonActor()
        {
            Issuer = "issuer",
            Subject = "subject",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryActor>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RoleSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn",
            RoleID = "role_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryActor>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void IamUserSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsIamUserActor()
        {
            Arn = "arn",
            IamUserID = "iam_user_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryActor>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RootUserSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsRootUserActor("arn");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryActor>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionTypeWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsBedrockSessionActor()
        {
            SessionID = "session_id",
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
        };
        Assert.Equal(BetaManagedAgentsBedrockMemoryActorType.SessionActor, value.Type.Value());
    }

    [Fact]
    public void PersonTypeWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsPersonActor()
        {
            Issuer = "issuer",
            Subject = "subject",
        };
        Assert.Equal(BetaManagedAgentsBedrockMemoryActorType.PersonActor, value.Type.Value());
    }

    [Fact]
    public void RoleTypeWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn",
            RoleID = "role_id",
        };
        Assert.Equal(BetaManagedAgentsBedrockMemoryActorType.RoleActor, value.Type.Value());
    }

    [Fact]
    public void IamUserTypeWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsIamUserActor()
        {
            Arn = "arn",
            IamUserID = "iam_user_id",
        };
        Assert.Equal(BetaManagedAgentsBedrockMemoryActorType.IamUserActor, value.Type.Value());
    }

    [Fact]
    public void RootUserTypeWorks()
    {
        BetaManagedAgentsBedrockMemoryActor value = new BetaManagedAgentsRootUserActor("arn");
        Assert.Equal(BetaManagedAgentsBedrockMemoryActorType.RootUserActor, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockMemoryActor value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "session_actor",
                  "arn": "arn"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockMemoryActorType> expectedType =
            BetaManagedAgentsBedrockMemoryActorType.SessionActor;
        string expectedArn = "arn";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedArn, value.Arn);

        BetaManagedAgentsBedrockMemoryActor emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.Arn);

        BetaManagedAgentsBedrockMemoryActor mismatchedValue = new(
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

public class BetaManagedAgentsBedrockMemoryActorTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockMemoryActorType.SessionActor)]
    [InlineData(BetaManagedAgentsBedrockMemoryActorType.PersonActor)]
    [InlineData(BetaManagedAgentsBedrockMemoryActorType.RoleActor)]
    [InlineData(BetaManagedAgentsBedrockMemoryActorType.IamUserActor)]
    [InlineData(BetaManagedAgentsBedrockMemoryActorType.RootUserActor)]
    public void Validation_Works(BetaManagedAgentsBedrockMemoryActorType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMemoryActorType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMemoryActorType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockMemoryActorType.SessionActor, 1769323798, "session_actor")]
    [InlineData(BetaManagedAgentsBedrockMemoryActorType.PersonActor, 854578599, "person_actor")]
    [InlineData(BetaManagedAgentsBedrockMemoryActorType.RoleActor, 62635179, "role_actor")]
    [InlineData(BetaManagedAgentsBedrockMemoryActorType.IamUserActor, 1486377292, "iam_user_actor")]
    [InlineData(
        BetaManagedAgentsBedrockMemoryActorType.RootUserActor,
        2124639097,
        "root_user_actor"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockMemoryActorType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMemoryActorType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMemoryActorType>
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
            ApiEnum<string, BetaManagedAgentsBedrockMemoryActorType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMemoryActorType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
