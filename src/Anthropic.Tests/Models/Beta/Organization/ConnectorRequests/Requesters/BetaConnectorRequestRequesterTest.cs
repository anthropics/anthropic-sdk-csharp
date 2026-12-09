using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ConnectorRequests;
using Anthropic.Models.Beta.Organization.ConnectorRequests.Requesters;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequests.Requesters;

public class BetaConnectorRequestRequesterTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaConnectorRequestRequester
        {
            Actor = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnectorID = "directory_connector_id",
            ResolutionID = "resolution_id",
            ResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ResolvedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            Status = BetaConnectorRequestStatus.Approved,
        };

        Actor expectedActor = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedDirectoryConnectorID = "directory_connector_id";
        string expectedResolutionID = "resolution_id";
        DateTimeOffset expectedResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaConnectorRequestResolvedBy expectedResolvedBy = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        ApiEnum<string, BetaConnectorRequestStatus> expectedStatus =
            BetaConnectorRequestStatus.Approved;
        JsonElement expectedType = JsonSerializer.SerializeToElement("connector_request_requester");

        Assert.Equal(expectedActor, model.Actor);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDirectoryConnectorID, model.DirectoryConnectorID);
        Assert.Equal(expectedResolutionID, model.ResolutionID);
        Assert.Equal(expectedResolvedAt, model.ResolvedAt);
        Assert.Equal(expectedResolvedBy, model.ResolvedBy);
        Assert.Equal(expectedStatus, model.Status);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaConnectorRequestRequester
        {
            Actor = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnectorID = "directory_connector_id",
            ResolutionID = "resolution_id",
            ResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ResolvedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            Status = BetaConnectorRequestStatus.Approved,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequestRequester>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaConnectorRequestRequester
        {
            Actor = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnectorID = "directory_connector_id",
            ResolutionID = "resolution_id",
            ResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ResolvedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            Status = BetaConnectorRequestStatus.Approved,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequestRequester>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Actor expectedActor = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedDirectoryConnectorID = "directory_connector_id";
        string expectedResolutionID = "resolution_id";
        DateTimeOffset expectedResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaConnectorRequestResolvedBy expectedResolvedBy = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        ApiEnum<string, BetaConnectorRequestStatus> expectedStatus =
            BetaConnectorRequestStatus.Approved;
        JsonElement expectedType = JsonSerializer.SerializeToElement("connector_request_requester");

        Assert.Equal(expectedActor, deserialized.Actor);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDirectoryConnectorID, deserialized.DirectoryConnectorID);
        Assert.Equal(expectedResolutionID, deserialized.ResolutionID);
        Assert.Equal(expectedResolvedAt, deserialized.ResolvedAt);
        Assert.Equal(expectedResolvedBy, deserialized.ResolvedBy);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaConnectorRequestRequester
        {
            Actor = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnectorID = "directory_connector_id",
            ResolutionID = "resolution_id",
            ResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ResolvedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            Status = BetaConnectorRequestStatus.Approved,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaConnectorRequestRequester
        {
            Actor = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnectorID = "directory_connector_id",
            ResolutionID = "resolution_id",
            ResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ResolvedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            Status = BetaConnectorRequestStatus.Approved,
        };

        BetaConnectorRequestRequester copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ActorTest : TestBase
{
    [Fact]
    public void BetaConnectorUserValidationWorks()
    {
        Actor value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        value.Validate();
    }

    [Fact]
    public void BetaConnectorApiValidationWorks()
    {
        Actor value = new BetaConnectorApiActor("api_key_id");
        value.Validate();
    }

    [Fact]
    public void BetaConnectorUserSerializationRoundtripWorks()
    {
        Actor value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Actor>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorApiSerializationRoundtripWorks()
    {
        Actor value = new BetaConnectorApiActor("api_key_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Actor>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorUserTypeWorks()
    {
        Actor value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        Assert.Equal(ActorType.UserActor, value.Type.Value());
    }

    [Fact]
    public void BetaConnectorApiTypeWorks()
    {
        Actor value = new BetaConnectorApiActor("api_key_id");
        Assert.Equal(ActorType.ApiActor, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        Actor value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "user_actor"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, ActorType> expectedType = ActorType.UserActor;

        Assert.Equal(expectedType, value.Type);

        Actor emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class ActorTypeTest : TestBase
{
    [Theory]
    [InlineData(ActorType.UserActor)]
    [InlineData(ActorType.ApiActor)]
    public void Validation_Works(ActorType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ActorType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ActorType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ActorType.UserActor, 339255143, "user_actor")]
    [InlineData(ActorType.ApiActor, 42160694, "api_actor")]
    public void EnumMemberSerializationRoundtrip_Works(
        ActorType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ActorType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ActorType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ActorType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ActorType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
