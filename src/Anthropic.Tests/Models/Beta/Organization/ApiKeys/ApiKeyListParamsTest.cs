using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ApiKeys;

namespace Anthropic.Tests.Models.Beta.Organization.ApiKeys;

public class ApiKeyListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ApiKeyListParams
        {
            AfterID = "after_id",
            BeforeID = "before_id",
            CreatedByUserID = "created_by_user_id",
            KeyTypes = [BetaApiKeyType.User],
            Limit = 1,
            PrincipalIds = ["string"],
            Status = ApiKeyListParamsStatus.Active,
            WorkspaceID = "workspace_id",
        };

        string expectedAfterID = "after_id";
        string expectedBeforeID = "before_id";
        string expectedCreatedByUserID = "created_by_user_id";
        List<ApiEnum<string, BetaApiKeyType>> expectedKeyTypes = [BetaApiKeyType.User];
        long expectedLimit = 1;
        List<string> expectedPrincipalIds = ["string"];
        ApiEnum<string, ApiKeyListParamsStatus> expectedStatus = ApiKeyListParamsStatus.Active;
        string expectedWorkspaceID = "workspace_id";

        Assert.Equal(expectedAfterID, parameters.AfterID);
        Assert.Equal(expectedBeforeID, parameters.BeforeID);
        Assert.Equal(expectedCreatedByUserID, parameters.CreatedByUserID);
        Assert.NotNull(parameters.KeyTypes);
        Assert.Equal(expectedKeyTypes.Count, parameters.KeyTypes.Count);
        for (int i = 0; i < expectedKeyTypes.Count; i++)
        {
            Assert.Equal(expectedKeyTypes[i], parameters.KeyTypes[i]);
        }
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.NotNull(parameters.PrincipalIds);
        Assert.Equal(expectedPrincipalIds.Count, parameters.PrincipalIds.Count);
        for (int i = 0; i < expectedPrincipalIds.Count; i++)
        {
            Assert.Equal(expectedPrincipalIds[i], parameters.PrincipalIds[i]);
        }
        Assert.Equal(expectedStatus, parameters.Status);
        Assert.Equal(expectedWorkspaceID, parameters.WorkspaceID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ApiKeyListParams
        {
            CreatedByUserID = "created_by_user_id",
            Status = ApiKeyListParamsStatus.Active,
            WorkspaceID = "workspace_id",
        };

        Assert.Null(parameters.AfterID);
        Assert.False(parameters.RawQueryData.ContainsKey("after_id"));
        Assert.Null(parameters.BeforeID);
        Assert.False(parameters.RawQueryData.ContainsKey("before_id"));
        Assert.Null(parameters.KeyTypes);
        Assert.False(parameters.RawQueryData.ContainsKey("key_types"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.PrincipalIds);
        Assert.False(parameters.RawQueryData.ContainsKey("principal_ids"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new ApiKeyListParams
        {
            CreatedByUserID = "created_by_user_id",
            Status = ApiKeyListParamsStatus.Active,
            WorkspaceID = "workspace_id",

            // Null should be interpreted as omitted for these properties
            AfterID = null,
            BeforeID = null,
            KeyTypes = null,
            Limit = null,
            PrincipalIds = null,
        };

        Assert.Null(parameters.AfterID);
        Assert.False(parameters.RawQueryData.ContainsKey("after_id"));
        Assert.Null(parameters.BeforeID);
        Assert.False(parameters.RawQueryData.ContainsKey("before_id"));
        Assert.Null(parameters.KeyTypes);
        Assert.False(parameters.RawQueryData.ContainsKey("key_types"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.PrincipalIds);
        Assert.False(parameters.RawQueryData.ContainsKey("principal_ids"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new ApiKeyListParams
        {
            AfterID = "after_id",
            BeforeID = "before_id",
            CreatedByUserID = "created_by_user_id",
            KeyTypes = [BetaApiKeyType.User],
            Limit = 1,
            PrincipalIds = ["string"],
            Status = ApiKeyListParamsStatus.Active,
            WorkspaceID = "workspace_id",
        } with
        {
            // Null should be interpreted as omitted for these properties
            AfterID = null,
            BeforeID = null,
            KeyTypes = null,
            Limit = null,
            PrincipalIds = null,
        };

        Assert.Null(parameters.AfterID);
        Assert.False(parameters.RawQueryData.ContainsKey("after_id"));
        Assert.Null(parameters.BeforeID);
        Assert.False(parameters.RawQueryData.ContainsKey("before_id"));
        Assert.Null(parameters.KeyTypes);
        Assert.False(parameters.RawQueryData.ContainsKey("key_types"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.PrincipalIds);
        Assert.False(parameters.RawQueryData.ContainsKey("principal_ids"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ApiKeyListParams
        {
            AfterID = "after_id",
            BeforeID = "before_id",
            KeyTypes = [BetaApiKeyType.User],
            Limit = 1,
            PrincipalIds = ["string"],
        };

        Assert.Null(parameters.CreatedByUserID);
        Assert.False(parameters.RawQueryData.ContainsKey("created_by_user_id"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawQueryData.ContainsKey("workspace_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new ApiKeyListParams
        {
            AfterID = "after_id",
            BeforeID = "before_id",
            KeyTypes = [BetaApiKeyType.User],
            Limit = 1,
            PrincipalIds = ["string"],

            CreatedByUserID = null,
            Status = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.CreatedByUserID);
        Assert.True(parameters.RawQueryData.ContainsKey("created_by_user_id"));
        Assert.Null(parameters.Status);
        Assert.True(parameters.RawQueryData.ContainsKey("status"));
        Assert.Null(parameters.WorkspaceID);
        Assert.True(parameters.RawQueryData.ContainsKey("workspace_id"));
    }

    [Fact]
    public void Url_Works()
    {
        ApiKeyListParams parameters = new()
        {
            AfterID = "after_id",
            BeforeID = "before_id",
            CreatedByUserID = "created_by_user_id",
            KeyTypes = [BetaApiKeyType.User],
            Limit = 1,
            PrincipalIds = ["string"],
            Status = ApiKeyListParamsStatus.Active,
            WorkspaceID = "workspace_id",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/api_keys?after_id=after_id&before_id=before_id&created_by_user_id=created_by_user_id&key_types%5B%5D=user&limit=1&principal_ids%5B%5D=string&status=active&workspace_id=workspace_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new ApiKeyListParams
        {
            AfterID = "after_id",
            BeforeID = "before_id",
            CreatedByUserID = "created_by_user_id",
            KeyTypes = [BetaApiKeyType.User],
            Limit = 1,
            PrincipalIds = ["string"],
            Status = ApiKeyListParamsStatus.Active,
            WorkspaceID = "workspace_id",
        };

        ApiKeyListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ApiKeyListParamsStatusTest : TestBase
{
    [Theory]
    [InlineData(ApiKeyListParamsStatus.Active)]
    [InlineData(ApiKeyListParamsStatus.Archived)]
    [InlineData(ApiKeyListParamsStatus.Expired)]
    [InlineData(ApiKeyListParamsStatus.Inactive)]
    public void Validation_Works(ApiKeyListParamsStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ApiKeyListParamsStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ApiKeyListParamsStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ApiKeyListParamsStatus.Active, 0, "active")]
    [InlineData(ApiKeyListParamsStatus.Archived, 1, "archived")]
    [InlineData(ApiKeyListParamsStatus.Expired, 2, "expired")]
    [InlineData(ApiKeyListParamsStatus.Inactive, 3, "inactive")]
    public void EnumMemberSerializationRoundtrip_Works(
        ApiKeyListParamsStatus rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ApiKeyListParamsStatus> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ApiKeyListParamsStatus>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ApiKeyListParamsStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ApiKeyListParamsStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
