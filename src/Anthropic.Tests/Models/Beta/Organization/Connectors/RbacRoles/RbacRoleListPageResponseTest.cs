using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Connectors.RbacRoles;

namespace Anthropic.Tests.Models.Beta.Organization.Connectors.RbacRoles;

public class RbacRoleListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RbacRoleListPageResponse
        {
            Data =
            [
                new()
                {
                    ConnectorID = "connector_id",
                    GrantedVia = GrantedVia.AllConnectors,
                    Permission = Permission.Allow,
                    RbacRoleID = "rbac_role_id",
                },
            ],
            NextPage = "next_page",
        };

        List<BetaConnectorRbacRole> expectedData =
        [
            new()
            {
                ConnectorID = "connector_id",
                GrantedVia = GrantedVia.AllConnectors,
                Permission = Permission.Allow,
                RbacRoleID = "rbac_role_id",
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
        var model = new RbacRoleListPageResponse
        {
            Data =
            [
                new()
                {
                    ConnectorID = "connector_id",
                    GrantedVia = GrantedVia.AllConnectors,
                    Permission = Permission.Allow,
                    RbacRoleID = "rbac_role_id",
                },
            ],
            NextPage = "next_page",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RbacRoleListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RbacRoleListPageResponse
        {
            Data =
            [
                new()
                {
                    ConnectorID = "connector_id",
                    GrantedVia = GrantedVia.AllConnectors,
                    Permission = Permission.Allow,
                    RbacRoleID = "rbac_role_id",
                },
            ],
            NextPage = "next_page",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RbacRoleListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaConnectorRbacRole> expectedData =
        [
            new()
            {
                ConnectorID = "connector_id",
                GrantedVia = GrantedVia.AllConnectors,
                Permission = Permission.Allow,
                RbacRoleID = "rbac_role_id",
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
        var model = new RbacRoleListPageResponse
        {
            Data =
            [
                new()
                {
                    ConnectorID = "connector_id",
                    GrantedVia = GrantedVia.AllConnectors,
                    Permission = Permission.Allow,
                    RbacRoleID = "rbac_role_id",
                },
            ],
            NextPage = "next_page",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RbacRoleListPageResponse
        {
            Data =
            [
                new()
                {
                    ConnectorID = "connector_id",
                    GrantedVia = GrantedVia.AllConnectors,
                    Permission = Permission.Allow,
                    RbacRoleID = "rbac_role_id",
                },
            ],
            NextPage = "next_page",
        };

        RbacRoleListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
