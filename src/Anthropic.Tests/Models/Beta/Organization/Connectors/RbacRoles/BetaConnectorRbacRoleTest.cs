using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Connectors.RbacRoles;

namespace Anthropic.Tests.Models.Beta.Organization.Connectors.RbacRoles;

public class BetaConnectorRbacRoleTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaConnectorRbacRole
        {
            ConnectorID = "connector_id",
            GrantedVia = GrantedVia.AllConnectors,
            Permission = Permission.Allow,
            RbacRoleID = "rbac_role_id",
        };

        string expectedConnectorID = "connector_id";
        ApiEnum<string, GrantedVia> expectedGrantedVia = GrantedVia.AllConnectors;
        ApiEnum<string, Permission> expectedPermission = Permission.Allow;
        string expectedRbacRoleID = "rbac_role_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("connector_rbac_role");

        Assert.Equal(expectedConnectorID, model.ConnectorID);
        Assert.Equal(expectedGrantedVia, model.GrantedVia);
        Assert.Equal(expectedPermission, model.Permission);
        Assert.Equal(expectedRbacRoleID, model.RbacRoleID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaConnectorRbacRole
        {
            ConnectorID = "connector_id",
            GrantedVia = GrantedVia.AllConnectors,
            Permission = Permission.Allow,
            RbacRoleID = "rbac_role_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRbacRole>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaConnectorRbacRole
        {
            ConnectorID = "connector_id",
            GrantedVia = GrantedVia.AllConnectors,
            Permission = Permission.Allow,
            RbacRoleID = "rbac_role_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRbacRole>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedConnectorID = "connector_id";
        ApiEnum<string, GrantedVia> expectedGrantedVia = GrantedVia.AllConnectors;
        ApiEnum<string, Permission> expectedPermission = Permission.Allow;
        string expectedRbacRoleID = "rbac_role_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("connector_rbac_role");

        Assert.Equal(expectedConnectorID, deserialized.ConnectorID);
        Assert.Equal(expectedGrantedVia, deserialized.GrantedVia);
        Assert.Equal(expectedPermission, deserialized.Permission);
        Assert.Equal(expectedRbacRoleID, deserialized.RbacRoleID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaConnectorRbacRole
        {
            ConnectorID = "connector_id",
            GrantedVia = GrantedVia.AllConnectors,
            Permission = Permission.Allow,
            RbacRoleID = "rbac_role_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaConnectorRbacRole
        {
            ConnectorID = "connector_id",
            GrantedVia = GrantedVia.AllConnectors,
            Permission = Permission.Allow,
            RbacRoleID = "rbac_role_id",
        };

        BetaConnectorRbacRole copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class GrantedViaTest : TestBase
{
    [Theory]
    [InlineData(GrantedVia.AllConnectors)]
    [InlineData(GrantedVia.Connector)]
    public void Validation_Works(GrantedVia rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, GrantedVia> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, GrantedVia>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(GrantedVia.AllConnectors, 1601539753, "all_connectors")]
    [InlineData(GrantedVia.Connector, 1727719870, "connector")]
    public void EnumMemberSerializationRoundtrip_Works(
        GrantedVia rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, GrantedVia> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, GrantedVia>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, GrantedVia>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, GrantedVia>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class PermissionTest : TestBase
{
    [Theory]
    [InlineData(Permission.Allow)]
    [InlineData(Permission.Ask)]
    [InlineData(Permission.Blocked)]
    [InlineData(Permission.Custom)]
    [InlineData(Permission.Unknown)]
    public void Validation_Works(Permission rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Permission> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Permission>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Permission.Allow, 745158065, "allow")]
    [InlineData(Permission.Ask, 1914513993, "ask")]
    [InlineData(Permission.Blocked, 1036611390, "blocked")]
    [InlineData(Permission.Custom, 201725516, "custom")]
    [InlineData(Permission.Unknown, 1975908460, "unknown")]
    public void EnumMemberSerializationRoundtrip_Works(
        Permission rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Permission> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Permission>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, Permission>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Permission>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
