using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ConnectorRequests;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequests;

public class BetaConnectorRequestTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaConnectorRequest
        {
            Blocked = true,
            ConnectorID = "connector_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
            LatestRequestedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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

        bool expectedBlocked = true;
        string expectedConnectorID = "connector_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaDirectoryConnector expectedDirectoryConnector = new()
        {
            ID = "id",
            Description = "description",
            DirectoryUrl = "directory_url",
            Name = "name",
            Url = "url",
        };
        DateTimeOffset expectedLatestRequestedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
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
        JsonElement expectedType = JsonSerializer.SerializeToElement("connector_request");

        Assert.Equal(expectedBlocked, model.Blocked);
        Assert.Equal(expectedConnectorID, model.ConnectorID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDirectoryConnector, model.DirectoryConnector);
        Assert.Equal(expectedLatestRequestedAt, model.LatestRequestedAt);
        Assert.Equal(expectedResolutionID, model.ResolutionID);
        Assert.Equal(expectedResolvedAt, model.ResolvedAt);
        Assert.Equal(expectedResolvedBy, model.ResolvedBy);
        Assert.Equal(expectedStatus, model.Status);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaConnectorRequest
        {
            Blocked = true,
            ConnectorID = "connector_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
            LatestRequestedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequest>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaConnectorRequest
        {
            Blocked = true,
            ConnectorID = "connector_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
            LatestRequestedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequest>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedBlocked = true;
        string expectedConnectorID = "connector_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaDirectoryConnector expectedDirectoryConnector = new()
        {
            ID = "id",
            Description = "description",
            DirectoryUrl = "directory_url",
            Name = "name",
            Url = "url",
        };
        DateTimeOffset expectedLatestRequestedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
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
        JsonElement expectedType = JsonSerializer.SerializeToElement("connector_request");

        Assert.Equal(expectedBlocked, deserialized.Blocked);
        Assert.Equal(expectedConnectorID, deserialized.ConnectorID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDirectoryConnector, deserialized.DirectoryConnector);
        Assert.Equal(expectedLatestRequestedAt, deserialized.LatestRequestedAt);
        Assert.Equal(expectedResolutionID, deserialized.ResolutionID);
        Assert.Equal(expectedResolvedAt, deserialized.ResolvedAt);
        Assert.Equal(expectedResolvedBy, deserialized.ResolvedBy);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaConnectorRequest
        {
            Blocked = true,
            ConnectorID = "connector_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
            LatestRequestedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
        var model = new BetaConnectorRequest
        {
            Blocked = true,
            ConnectorID = "connector_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
            LatestRequestedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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

        BetaConnectorRequest copied = new(model);

        Assert.Equal(model, copied);
    }
}
