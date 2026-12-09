using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.Connectors;

public class BetaConnectorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaConnector
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
            Enabled = true,
            InstallationSource = BetaConnectorInstallationSource.Custom,
            ManagedAuth = true,
            Name = "name",
            ToolPolicies = [new() { MaxPermission = MaxPermission.Allow, ToolName = "tool_name" }],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            Url = "url",
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        CreatedBy expectedCreatedBy = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        BetaDirectoryConnector expectedDirectoryConnector = new()
        {
            ID = "id",
            Description = "description",
            DirectoryUrl = "directory_url",
            Name = "name",
            Url = "url",
        };
        bool expectedEnabled = true;
        ApiEnum<string, BetaConnectorInstallationSource> expectedInstallationSource =
            BetaConnectorInstallationSource.Custom;
        bool expectedManagedAuth = true;
        string expectedName = "name";
        List<BetaConnectorToolPolicy> expectedToolPolicies =
        [
            new() { MaxPermission = MaxPermission.Allow, ToolName = "tool_name" },
        ];
        JsonElement expectedType = JsonSerializer.SerializeToElement("connector");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        UpdatedBy expectedUpdatedBy = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        string expectedUrl = "url";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedBy, model.CreatedBy);
        Assert.Equal(expectedDirectoryConnector, model.DirectoryConnector);
        Assert.Equal(expectedEnabled, model.Enabled);
        Assert.Equal(expectedInstallationSource, model.InstallationSource);
        Assert.Equal(expectedManagedAuth, model.ManagedAuth);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedToolPolicies.Count, model.ToolPolicies.Count);
        for (int i = 0; i < expectedToolPolicies.Count; i++)
        {
            Assert.Equal(expectedToolPolicies[i], model.ToolPolicies[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedUpdatedBy, model.UpdatedBy);
        Assert.Equal(expectedUrl, model.Url);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaConnector
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
            Enabled = true,
            InstallationSource = BetaConnectorInstallationSource.Custom,
            ManagedAuth = true,
            Name = "name",
            ToolPolicies = [new() { MaxPermission = MaxPermission.Allow, ToolName = "tool_name" }],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            Url = "url",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnector>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaConnector
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
            Enabled = true,
            InstallationSource = BetaConnectorInstallationSource.Custom,
            ManagedAuth = true,
            Name = "name",
            ToolPolicies = [new() { MaxPermission = MaxPermission.Allow, ToolName = "tool_name" }],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            Url = "url",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnector>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        CreatedBy expectedCreatedBy = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        BetaDirectoryConnector expectedDirectoryConnector = new()
        {
            ID = "id",
            Description = "description",
            DirectoryUrl = "directory_url",
            Name = "name",
            Url = "url",
        };
        bool expectedEnabled = true;
        ApiEnum<string, BetaConnectorInstallationSource> expectedInstallationSource =
            BetaConnectorInstallationSource.Custom;
        bool expectedManagedAuth = true;
        string expectedName = "name";
        List<BetaConnectorToolPolicy> expectedToolPolicies =
        [
            new() { MaxPermission = MaxPermission.Allow, ToolName = "tool_name" },
        ];
        JsonElement expectedType = JsonSerializer.SerializeToElement("connector");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        UpdatedBy expectedUpdatedBy = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        string expectedUrl = "url";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedBy, deserialized.CreatedBy);
        Assert.Equal(expectedDirectoryConnector, deserialized.DirectoryConnector);
        Assert.Equal(expectedEnabled, deserialized.Enabled);
        Assert.Equal(expectedInstallationSource, deserialized.InstallationSource);
        Assert.Equal(expectedManagedAuth, deserialized.ManagedAuth);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedToolPolicies.Count, deserialized.ToolPolicies.Count);
        for (int i = 0; i < expectedToolPolicies.Count; i++)
        {
            Assert.Equal(expectedToolPolicies[i], deserialized.ToolPolicies[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedUpdatedBy, deserialized.UpdatedBy);
        Assert.Equal(expectedUrl, deserialized.Url);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaConnector
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
            Enabled = true,
            InstallationSource = BetaConnectorInstallationSource.Custom,
            ManagedAuth = true,
            Name = "name",
            ToolPolicies = [new() { MaxPermission = MaxPermission.Allow, ToolName = "tool_name" }],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            Url = "url",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaConnector
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
            Enabled = true,
            InstallationSource = BetaConnectorInstallationSource.Custom,
            ManagedAuth = true,
            Name = "name",
            ToolPolicies = [new() { MaxPermission = MaxPermission.Allow, ToolName = "tool_name" }],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedBy = new BetaConnectorUserActor()
            {
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_id",
            },
            Url = "url",
        };

        BetaConnector copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreatedByTest : TestBase
{
    [Fact]
    public void BetaConnectorUserActorValidationWorks()
    {
        CreatedBy value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        value.Validate();
    }

    [Fact]
    public void BetaConnectorApiActorValidationWorks()
    {
        CreatedBy value = new BetaConnectorApiActor("api_key_id");
        value.Validate();
    }

    [Fact]
    public void BetaConnectorSystemActorValidationWorks()
    {
        CreatedBy value = new BetaConnectorSystemActor("default-connectors");
        value.Validate();
    }

    [Fact]
    public void BetaConnectorUserActorSerializationRoundtripWorks()
    {
        CreatedBy value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreatedBy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorApiActorSerializationRoundtripWorks()
    {
        CreatedBy value = new BetaConnectorApiActor("api_key_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreatedBy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorSystemActorSerializationRoundtripWorks()
    {
        CreatedBy value = new BetaConnectorSystemActor("default-connectors");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreatedBy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorUserActorTypeWorks()
    {
        CreatedBy value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        Assert.Equal(CreatedByType.UserActor, value.Type.Value());
    }

    [Fact]
    public void BetaConnectorApiActorTypeWorks()
    {
        CreatedBy value = new BetaConnectorApiActor("api_key_id");
        Assert.Equal(CreatedByType.ApiActor, value.Type.Value());
    }

    [Fact]
    public void BetaConnectorSystemActorTypeWorks()
    {
        CreatedBy value = new BetaConnectorSystemActor("default-connectors");
        Assert.Equal(CreatedByType.SystemActor, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        CreatedBy value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "user_actor"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, CreatedByType> expectedType = CreatedByType.UserActor;

        Assert.Equal(expectedType, value.Type);

        CreatedBy emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class CreatedByTypeTest : TestBase
{
    [Theory]
    [InlineData(CreatedByType.UserActor)]
    [InlineData(CreatedByType.ApiActor)]
    [InlineData(CreatedByType.SystemActor)]
    public void Validation_Works(CreatedByType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreatedByType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CreatedByType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreatedByType.UserActor, 339255143, "user_actor")]
    [InlineData(CreatedByType.ApiActor, 42160694, "api_actor")]
    [InlineData(CreatedByType.SystemActor, 816864909, "system_actor")]
    public void EnumMemberSerializationRoundtrip_Works(
        CreatedByType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreatedByType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, CreatedByType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, CreatedByType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, CreatedByType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class BetaConnectorInstallationSourceTest : TestBase
{
    [Theory]
    [InlineData(BetaConnectorInstallationSource.Custom)]
    [InlineData(BetaConnectorInstallationSource.Directory)]
    public void Validation_Works(BetaConnectorInstallationSource rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaConnectorInstallationSource> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaConnectorInstallationSource>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaConnectorInstallationSource.Custom, 201725516, "custom")]
    [InlineData(BetaConnectorInstallationSource.Directory, 619648324, "directory")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaConnectorInstallationSource rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaConnectorInstallationSource> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaConnectorInstallationSource>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaConnectorInstallationSource>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaConnectorInstallationSource>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UpdatedByTest : TestBase
{
    [Fact]
    public void BetaConnectorUserActorValidationWorks()
    {
        UpdatedBy value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        value.Validate();
    }

    [Fact]
    public void BetaConnectorApiActorValidationWorks()
    {
        UpdatedBy value = new BetaConnectorApiActor("api_key_id");
        value.Validate();
    }

    [Fact]
    public void BetaConnectorUserActorSerializationRoundtripWorks()
    {
        UpdatedBy value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpdatedBy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorApiActorSerializationRoundtripWorks()
    {
        UpdatedBy value = new BetaConnectorApiActor("api_key_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpdatedBy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorUserActorTypeWorks()
    {
        UpdatedBy value = new BetaConnectorUserActor()
        {
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_id",
        };
        Assert.Equal(UpdatedByType.UserActor, value.Type.Value());
    }

    [Fact]
    public void BetaConnectorApiActorTypeWorks()
    {
        UpdatedBy value = new BetaConnectorApiActor("api_key_id");
        Assert.Equal(UpdatedByType.ApiActor, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        UpdatedBy value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "user_actor"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, UpdatedByType> expectedType = UpdatedByType.UserActor;

        Assert.Equal(expectedType, value.Type);

        UpdatedBy emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class UpdatedByTypeTest : TestBase
{
    [Theory]
    [InlineData(UpdatedByType.UserActor)]
    [InlineData(UpdatedByType.ApiActor)]
    public void Validation_Works(UpdatedByType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpdatedByType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpdatedByType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(UpdatedByType.UserActor, 339255143, "user_actor")]
    [InlineData(UpdatedByType.ApiActor, 42160694, "api_actor")]
    public void EnumMemberSerializationRoundtrip_Works(
        UpdatedByType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpdatedByType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpdatedByType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpdatedByType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpdatedByType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
