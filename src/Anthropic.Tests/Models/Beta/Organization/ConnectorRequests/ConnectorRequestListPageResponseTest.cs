using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ConnectorRequests;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequests;

public class ConnectorRequestListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ConnectorRequestListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        List<BetaConnectorRequest> expectedData =
        [
            new()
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
            },
        ];
        string expectedNextPage = "next_page";

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedNextPage, model.NextPage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ConnectorRequestListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConnectorRequestListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ConnectorRequestListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConnectorRequestListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaConnectorRequest> expectedData =
        [
            new()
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
            },
        ];
        string expectedNextPage = "next_page";

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedNextPage, deserialized.NextPage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ConnectorRequestListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ConnectorRequestListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        ConnectorRequestListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
