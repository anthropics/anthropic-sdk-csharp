using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.PluginMarketplaces;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.PluginMarketplaces;

public class PluginMarketplaceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PluginMarketplace
        {
            ID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            DefaultInstallationPreference = PluginInstallationPreference.AutoInstall,
            LastSyncEndedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            LastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8",
            Name = "engineering-tools",
            Owner = new PluginOwnerOrganization(),
            Source = PluginMarketplaceSource.Directory,
            SyncStatus = PluginMarketplaceSyncStatus.Success,
        };

        string expectedID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        ApiEnum<string, PluginInstallationPreference> expectedDefaultInstallationPreference =
            PluginInstallationPreference.AutoInstall;
        DateTimeOffset expectedLastSyncEndedAt = DateTimeOffset.Parse(
            "2026-03-14T09:26:53.589793Z"
        );
        string expectedLastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8";
        string expectedName = "engineering-tools";
        PluginOwner expectedOwner = new PluginOwnerOrganization();
        ApiEnum<string, PluginMarketplaceSource> expectedSource = PluginMarketplaceSource.Directory;
        ApiEnum<string, PluginMarketplaceSyncStatus> expectedSyncStatus =
            PluginMarketplaceSyncStatus.Success;
        JsonElement expectedType = JsonSerializer.SerializeToElement("plugin_marketplace");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDefaultInstallationPreference, model.DefaultInstallationPreference);
        Assert.Equal(expectedLastSyncEndedAt, model.LastSyncEndedAt);
        Assert.Equal(expectedLastSyncReadSha, model.LastSyncReadSha);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedOwner, model.Owner);
        Assert.Equal(expectedSource, model.Source);
        Assert.Equal(expectedSyncStatus, model.SyncStatus);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PluginMarketplace
        {
            ID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            DefaultInstallationPreference = PluginInstallationPreference.AutoInstall,
            LastSyncEndedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            LastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8",
            Name = "engineering-tools",
            Owner = new PluginOwnerOrganization(),
            Source = PluginMarketplaceSource.Directory,
            SyncStatus = PluginMarketplaceSyncStatus.Success,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginMarketplace>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PluginMarketplace
        {
            ID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            DefaultInstallationPreference = PluginInstallationPreference.AutoInstall,
            LastSyncEndedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            LastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8",
            Name = "engineering-tools",
            Owner = new PluginOwnerOrganization(),
            Source = PluginMarketplaceSource.Directory,
            SyncStatus = PluginMarketplaceSyncStatus.Success,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginMarketplace>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        ApiEnum<string, PluginInstallationPreference> expectedDefaultInstallationPreference =
            PluginInstallationPreference.AutoInstall;
        DateTimeOffset expectedLastSyncEndedAt = DateTimeOffset.Parse(
            "2026-03-14T09:26:53.589793Z"
        );
        string expectedLastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8";
        string expectedName = "engineering-tools";
        PluginOwner expectedOwner = new PluginOwnerOrganization();
        ApiEnum<string, PluginMarketplaceSource> expectedSource = PluginMarketplaceSource.Directory;
        ApiEnum<string, PluginMarketplaceSyncStatus> expectedSyncStatus =
            PluginMarketplaceSyncStatus.Success;
        JsonElement expectedType = JsonSerializer.SerializeToElement("plugin_marketplace");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(
            expectedDefaultInstallationPreference,
            deserialized.DefaultInstallationPreference
        );
        Assert.Equal(expectedLastSyncEndedAt, deserialized.LastSyncEndedAt);
        Assert.Equal(expectedLastSyncReadSha, deserialized.LastSyncReadSha);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedOwner, deserialized.Owner);
        Assert.Equal(expectedSource, deserialized.Source);
        Assert.Equal(expectedSyncStatus, deserialized.SyncStatus);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PluginMarketplace
        {
            ID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            DefaultInstallationPreference = PluginInstallationPreference.AutoInstall,
            LastSyncEndedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            LastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8",
            Name = "engineering-tools",
            Owner = new PluginOwnerOrganization(),
            Source = PluginMarketplaceSource.Directory,
            SyncStatus = PluginMarketplaceSyncStatus.Success,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PluginMarketplace
        {
            ID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            DefaultInstallationPreference = PluginInstallationPreference.AutoInstall,
            LastSyncEndedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            LastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8",
            Name = "engineering-tools",
            Owner = new PluginOwnerOrganization(),
            Source = PluginMarketplaceSource.Directory,
            SyncStatus = PluginMarketplaceSyncStatus.Success,
        };

        PluginMarketplace copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PluginMarketplaceSyncStatusTest : TestBase
{
    [Theory]
    [InlineData(PluginMarketplaceSyncStatus.FailedAuth)]
    [InlineData(PluginMarketplaceSyncStatus.FailedContent)]
    [InlineData(PluginMarketplaceSyncStatus.FailedLimits)]
    [InlineData(PluginMarketplaceSyncStatus.FailedTransient)]
    [InlineData(PluginMarketplaceSyncStatus.InProgress)]
    [InlineData(PluginMarketplaceSyncStatus.Success)]
    public void Validation_Works(PluginMarketplaceSyncStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginMarketplaceSyncStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginMarketplaceSyncStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PluginMarketplaceSyncStatus.FailedAuth, 483212893, "failed_auth")]
    [InlineData(PluginMarketplaceSyncStatus.FailedContent, 612653865, "failed_content")]
    [InlineData(PluginMarketplaceSyncStatus.FailedLimits, 1747423647, "failed_limits")]
    [InlineData(PluginMarketplaceSyncStatus.FailedTransient, 309990091, "failed_transient")]
    [InlineData(PluginMarketplaceSyncStatus.InProgress, 1863705547, "in_progress")]
    [InlineData(PluginMarketplaceSyncStatus.Success, 880005964, "success")]
    public void EnumMemberSerializationRoundtrip_Works(
        PluginMarketplaceSyncStatus rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginMarketplaceSyncStatus> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginMarketplaceSyncStatus>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginMarketplaceSyncStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginMarketplaceSyncStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
