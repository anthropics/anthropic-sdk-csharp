using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using ApiKeys = Anthropic.Models.Organization.ApiKeys;

namespace Anthropic.Tests.Models.Organization.ApiKeys;

public class ApiKeyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ApiKeys::ApiKey
        {
            ID = "apikey_01BcDeFgHjKmNpQrStUvWxYz",
            CreatedAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z"),
            CreatedBy = new() { ID = "user_01WxYzAbCdEfGhJkMnPqRsTu", Type = ApiKeys::Type.User },
            ExpiresAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z"),
            KeyType = ApiKeys::ApiKeyType.User,
            Name = "Developer Key",
            PartialKeyHint = "sk-ant-api03-R2D...igAA",
            Principal = new ApiKeys::ApiKeyUserActor("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            Scope = new ApiKeys::ApiKeyWorkspaceScope("wrkspc_01AbCdEfGhJkLmNpQrStUvWx"),
            Status = ApiKeys::ApiKeyStatus.Active,
        };

        string expectedID = "apikey_01BcDeFgHjKmNpQrStUvWxYz";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z");
        ApiKeys::ApiKeyCreatedBy expectedCreatedBy = new()
        {
            ID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            Type = ApiKeys::Type.User,
        };
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z");
        ApiEnum<string, ApiKeys::ApiKeyType> expectedKeyType = ApiKeys::ApiKeyType.User;
        string expectedName = "Developer Key";
        string expectedPartialKeyHint = "sk-ant-api03-R2D...igAA";
        ApiKeys::Principal expectedPrincipal = new ApiKeys::ApiKeyUserActor(
            "user_01WxYzAbCdEfGhJkMnPqRsTu"
        );
        ApiKeys::Scope expectedScope = new ApiKeys::ApiKeyWorkspaceScope(
            "wrkspc_01AbCdEfGhJkLmNpQrStUvWx"
        );
        ApiEnum<string, ApiKeys::ApiKeyStatus> expectedStatus = ApiKeys::ApiKeyStatus.Active;
        JsonElement expectedType = JsonSerializer.SerializeToElement("api_key");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedBy, model.CreatedBy);
        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedKeyType, model.KeyType);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPartialKeyHint, model.PartialKeyHint);
        Assert.Equal(expectedPrincipal, model.Principal);
        Assert.Equal(expectedScope, model.Scope);
        Assert.Equal(expectedStatus, model.Status);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ApiKeys::ApiKey
        {
            ID = "apikey_01BcDeFgHjKmNpQrStUvWxYz",
            CreatedAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z"),
            CreatedBy = new() { ID = "user_01WxYzAbCdEfGhJkMnPqRsTu", Type = ApiKeys::Type.User },
            ExpiresAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z"),
            KeyType = ApiKeys::ApiKeyType.User,
            Name = "Developer Key",
            PartialKeyHint = "sk-ant-api03-R2D...igAA",
            Principal = new ApiKeys::ApiKeyUserActor("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            Scope = new ApiKeys::ApiKeyWorkspaceScope("wrkspc_01AbCdEfGhJkLmNpQrStUvWx"),
            Status = ApiKeys::ApiKeyStatus.Active,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiKeys::ApiKey>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ApiKeys::ApiKey
        {
            ID = "apikey_01BcDeFgHjKmNpQrStUvWxYz",
            CreatedAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z"),
            CreatedBy = new() { ID = "user_01WxYzAbCdEfGhJkMnPqRsTu", Type = ApiKeys::Type.User },
            ExpiresAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z"),
            KeyType = ApiKeys::ApiKeyType.User,
            Name = "Developer Key",
            PartialKeyHint = "sk-ant-api03-R2D...igAA",
            Principal = new ApiKeys::ApiKeyUserActor("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            Scope = new ApiKeys::ApiKeyWorkspaceScope("wrkspc_01AbCdEfGhJkLmNpQrStUvWx"),
            Status = ApiKeys::ApiKeyStatus.Active,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiKeys::ApiKey>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "apikey_01BcDeFgHjKmNpQrStUvWxYz";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z");
        ApiKeys::ApiKeyCreatedBy expectedCreatedBy = new()
        {
            ID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            Type = ApiKeys::Type.User,
        };
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z");
        ApiEnum<string, ApiKeys::ApiKeyType> expectedKeyType = ApiKeys::ApiKeyType.User;
        string expectedName = "Developer Key";
        string expectedPartialKeyHint = "sk-ant-api03-R2D...igAA";
        ApiKeys::Principal expectedPrincipal = new ApiKeys::ApiKeyUserActor(
            "user_01WxYzAbCdEfGhJkMnPqRsTu"
        );
        ApiKeys::Scope expectedScope = new ApiKeys::ApiKeyWorkspaceScope(
            "wrkspc_01AbCdEfGhJkLmNpQrStUvWx"
        );
        ApiEnum<string, ApiKeys::ApiKeyStatus> expectedStatus = ApiKeys::ApiKeyStatus.Active;
        JsonElement expectedType = JsonSerializer.SerializeToElement("api_key");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedBy, deserialized.CreatedBy);
        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedKeyType, deserialized.KeyType);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPartialKeyHint, deserialized.PartialKeyHint);
        Assert.Equal(expectedPrincipal, deserialized.Principal);
        Assert.Equal(expectedScope, deserialized.Scope);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ApiKeys::ApiKey
        {
            ID = "apikey_01BcDeFgHjKmNpQrStUvWxYz",
            CreatedAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z"),
            CreatedBy = new() { ID = "user_01WxYzAbCdEfGhJkMnPqRsTu", Type = ApiKeys::Type.User },
            ExpiresAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z"),
            KeyType = ApiKeys::ApiKeyType.User,
            Name = "Developer Key",
            PartialKeyHint = "sk-ant-api03-R2D...igAA",
            Principal = new ApiKeys::ApiKeyUserActor("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            Scope = new ApiKeys::ApiKeyWorkspaceScope("wrkspc_01AbCdEfGhJkLmNpQrStUvWx"),
            Status = ApiKeys::ApiKeyStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ApiKeys::ApiKey
        {
            ID = "apikey_01BcDeFgHjKmNpQrStUvWxYz",
            CreatedAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z"),
            CreatedBy = new() { ID = "user_01WxYzAbCdEfGhJkMnPqRsTu", Type = ApiKeys::Type.User },
            ExpiresAt = DateTimeOffset.Parse("2024-10-30T23:58:27.427722Z"),
            KeyType = ApiKeys::ApiKeyType.User,
            Name = "Developer Key",
            PartialKeyHint = "sk-ant-api03-R2D...igAA",
            Principal = new ApiKeys::ApiKeyUserActor("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            Scope = new ApiKeys::ApiKeyWorkspaceScope("wrkspc_01AbCdEfGhJkLmNpQrStUvWx"),
            Status = ApiKeys::ApiKeyStatus.Active,
        };

        ApiKeys::ApiKey copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PrincipalTest : TestBase
{
    [Fact]
    public void ApiKeyUserActorValidationWorks()
    {
        ApiKeys::Principal value = new ApiKeys::ApiKeyUserActor("user_01WxYzAbCdEfGhJkMnPqRsTu");
        value.Validate();
    }

    [Fact]
    public void ApiKeyServiceAccountActorValidationWorks()
    {
        ApiKeys::Principal value = new ApiKeys::ApiKeyServiceAccountActor(
            "svac_01Hk3R9TWxq7CfQak00OiVw4"
        );
        value.Validate();
    }

    [Fact]
    public void ApiKeyUserActorSerializationRoundtripWorks()
    {
        ApiKeys::Principal value = new ApiKeys::ApiKeyUserActor("user_01WxYzAbCdEfGhJkMnPqRsTu");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiKeys::Principal>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ApiKeyServiceAccountActorSerializationRoundtripWorks()
    {
        ApiKeys::Principal value = new ApiKeys::ApiKeyServiceAccountActor(
            "svac_01Hk3R9TWxq7CfQak00OiVw4"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiKeys::Principal>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ApiKeyUserActorTypeWorks()
    {
        ApiKeys::Principal value = new ApiKeys::ApiKeyUserActor("user_01WxYzAbCdEfGhJkMnPqRsTu");
        Assert.Equal(ApiKeys::PrincipalType.UserActor, value.Type.Value());
    }

    [Fact]
    public void ApiKeyServiceAccountActorTypeWorks()
    {
        ApiKeys::Principal value = new ApiKeys::ApiKeyServiceAccountActor(
            "svac_01Hk3R9TWxq7CfQak00OiVw4"
        );
        Assert.Equal(ApiKeys::PrincipalType.ServiceAccountActor, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        ApiKeys::Principal value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "user_actor"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, ApiKeys::PrincipalType> expectedType = ApiKeys::PrincipalType.UserActor;

        Assert.Equal(expectedType, value.Type);

        ApiKeys::Principal emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class PrincipalTypeTest : TestBase
{
    [Theory]
    [InlineData(ApiKeys::PrincipalType.UserActor)]
    [InlineData(ApiKeys::PrincipalType.ServiceAccountActor)]
    public void Validation_Works(ApiKeys::PrincipalType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ApiKeys::PrincipalType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::PrincipalType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ApiKeys::PrincipalType.UserActor, 0, "user_actor")]
    [InlineData(ApiKeys::PrincipalType.ServiceAccountActor, 1, "service_account_actor")]
    public void EnumMemberSerializationRoundtrip_Works(
        ApiKeys::PrincipalType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ApiKeys::PrincipalType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::PrincipalType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::PrincipalType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::PrincipalType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ScopeTest : TestBase
{
    [Fact]
    public void ApiKeyOrganizationValidationWorks()
    {
        ApiKeys::Scope value = new ApiKeys::ApiKeyOrganizationScope();
        value.Validate();
    }

    [Fact]
    public void ApiKeyWorkspaceValidationWorks()
    {
        ApiKeys::Scope value = new ApiKeys::ApiKeyWorkspaceScope("wrkspc_01AbCdEfGhJkLmNpQrStUvWx");
        value.Validate();
    }

    [Fact]
    public void ApiKeyOrganizationSerializationRoundtripWorks()
    {
        ApiKeys::Scope value = new ApiKeys::ApiKeyOrganizationScope();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiKeys::Scope>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ApiKeyWorkspaceSerializationRoundtripWorks()
    {
        ApiKeys::Scope value = new ApiKeys::ApiKeyWorkspaceScope("wrkspc_01AbCdEfGhJkLmNpQrStUvWx");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiKeys::Scope>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ApiKeyOrganizationTypeWorks()
    {
        ApiKeys::Scope value = new ApiKeys::ApiKeyOrganizationScope();
        Assert.Equal(ApiKeys::ScopeType.Organization, value.Type.Value());
    }

    [Fact]
    public void ApiKeyWorkspaceTypeWorks()
    {
        ApiKeys::Scope value = new ApiKeys::ApiKeyWorkspaceScope("wrkspc_01AbCdEfGhJkLmNpQrStUvWx");
        Assert.Equal(ApiKeys::ScopeType.Workspace, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        ApiKeys::Scope value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "workspace"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, ApiKeys::ScopeType> expectedType = ApiKeys::ScopeType.Workspace;

        Assert.Equal(expectedType, value.Type);

        ApiKeys::Scope emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class ScopeTypeTest : TestBase
{
    [Theory]
    [InlineData(ApiKeys::ScopeType.Organization)]
    [InlineData(ApiKeys::ScopeType.Workspace)]
    public void Validation_Works(ApiKeys::ScopeType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ApiKeys::ScopeType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::ScopeType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ApiKeys::ScopeType.Organization, 0, "organization")]
    [InlineData(ApiKeys::ScopeType.Workspace, 1, "workspace")]
    public void EnumMemberSerializationRoundtrip_Works(
        ApiKeys::ScopeType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ApiKeys::ScopeType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::ScopeType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::ScopeType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::ScopeType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ApiKeyStatusTest : TestBase
{
    [Theory]
    [InlineData(ApiKeys::ApiKeyStatus.Active)]
    [InlineData(ApiKeys::ApiKeyStatus.Archived)]
    [InlineData(ApiKeys::ApiKeyStatus.Expired)]
    [InlineData(ApiKeys::ApiKeyStatus.Inactive)]
    public void Validation_Works(ApiKeys::ApiKeyStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ApiKeys::ApiKeyStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::ApiKeyStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ApiKeys::ApiKeyStatus.Active, 0, "active")]
    [InlineData(ApiKeys::ApiKeyStatus.Archived, 1, "archived")]
    [InlineData(ApiKeys::ApiKeyStatus.Expired, 2, "expired")]
    [InlineData(ApiKeys::ApiKeyStatus.Inactive, 3, "inactive")]
    public void EnumMemberSerializationRoundtrip_Works(
        ApiKeys::ApiKeyStatus rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ApiKeys::ApiKeyStatus> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::ApiKeyStatus>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::ApiKeyStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ApiKeys::ApiKeyStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
