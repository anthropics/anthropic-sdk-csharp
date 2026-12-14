using System;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.Plugins;

public class PluginRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PluginRetrieveParams
        {
            PluginID = "plugin_id",
            OrganizationID = "organization_id",
        };

        string expectedPluginID = "plugin_id";
        string expectedOrganizationID = "organization_id";

        Assert.Equal(expectedPluginID, parameters.PluginID);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PluginRetrieveParams { PluginID = "plugin_id" };

        Assert.Null(parameters.OrganizationID);
        Assert.False(parameters.RawQueryData.ContainsKey("organization_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PluginRetrieveParams
        {
            PluginID = "plugin_id",

            OrganizationID = null,
        };

        Assert.Null(parameters.OrganizationID);
        Assert.True(parameters.RawQueryData.ContainsKey("organization_id"));
    }

    [Fact]
    public void Url_Works()
    {
        PluginRetrieveParams parameters = new()
        {
            PluginID = "plugin_id",
            OrganizationID = "organization_id",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/plugins/plugin_id?organization_id=organization_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PluginRetrieveParams
        {
            PluginID = "plugin_id",
            OrganizationID = "organization_id",
        };

        PluginRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
