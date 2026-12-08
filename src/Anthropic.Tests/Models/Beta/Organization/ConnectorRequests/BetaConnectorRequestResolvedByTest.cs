using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ConnectorRequests;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequests;

public class BetaConnectorRequestResolvedByTest : TestBase
{
    [Fact]
    public void UserActorValidationWorks()
    {
        BetaConnectorRequestResolvedBy value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        value.Validate();
    }

    [Fact]
    public void ApiActorValidationWorks()
    {
        BetaConnectorRequestResolvedBy value = new BetaConnectorApiActor("api_key_id");
        value.Validate();
    }

    [Fact]
    public void UserActorSerializationRoundtripWorks()
    {
        BetaConnectorRequestResolvedBy value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequestResolvedBy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ApiActorSerializationRoundtripWorks()
    {
        BetaConnectorRequestResolvedBy value = new BetaConnectorApiActor("api_key_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequestResolvedBy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserActorTypeWorks()
    {
        BetaConnectorRequestResolvedBy value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        Assert.Equal(BetaConnectorRequestResolvedByType.UserActor, value.Type.Value());
    }

    [Fact]
    public void ApiActorTypeWorks()
    {
        BetaConnectorRequestResolvedBy value = new BetaConnectorApiActor("api_key_id");
        Assert.Equal(BetaConnectorRequestResolvedByType.ApiActor, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaConnectorRequestResolvedBy value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "user_actor"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaConnectorRequestResolvedByType> expectedType =
            BetaConnectorRequestResolvedByType.UserActor;

        Assert.Equal(expectedType, value.Type);

        BetaConnectorRequestResolvedBy emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaConnectorRequestResolvedByTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaConnectorRequestResolvedByType.UserActor)]
    [InlineData(BetaConnectorRequestResolvedByType.ApiActor)]
    public void Validation_Works(BetaConnectorRequestResolvedByType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaConnectorRequestResolvedByType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaConnectorRequestResolvedByType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaConnectorRequestResolvedByType.UserActor, 339255143, "user_actor")]
    [InlineData(BetaConnectorRequestResolvedByType.ApiActor, 42160694, "api_actor")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaConnectorRequestResolvedByType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaConnectorRequestResolvedByType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaConnectorRequestResolvedByType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaConnectorRequestResolvedByType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaConnectorRequestResolvedByType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
