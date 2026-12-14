using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.PluginMarketplaces;
using Anthropic.Models.Beta.Organization.Plugins;

namespace Anthropic.Tests.Models.Beta.Organization.PluginMarketplaces;

public class BetaPluginMarketplaceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaPluginMarketplace
        {
            ID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            DefaultInstallationPreference = BetaPluginInstallationPreference.AutoInstall,
            LastSyncEndedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            LastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8",
            Name = "engineering-tools",
            Owner = new BetaPluginOwnerOrganization(),
            Source = BetaPluginMarketplaceSource.Directory,
            SyncStatus = SyncStatus.Success,
        };

        string expectedID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        ApiEnum<string, BetaPluginInstallationPreference> expectedDefaultInstallationPreference =
            BetaPluginInstallationPreference.AutoInstall;
        DateTimeOffset expectedLastSyncEndedAt = DateTimeOffset.Parse(
            "2026-03-14T09:26:53.589793Z"
        );
        string expectedLastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8";
        string expectedName = "engineering-tools";
        BetaPluginOwner expectedOwner = new BetaPluginOwnerOrganization();
        ApiEnum<string, BetaPluginMarketplaceSource> expectedSource =
            BetaPluginMarketplaceSource.Directory;
        ApiEnum<string, SyncStatus> expectedSyncStatus = SyncStatus.Success;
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
        var model = new BetaPluginMarketplace
        {
            ID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            DefaultInstallationPreference = BetaPluginInstallationPreference.AutoInstall,
            LastSyncEndedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            LastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8",
            Name = "engineering-tools",
            Owner = new BetaPluginOwnerOrganization(),
            Source = BetaPluginMarketplaceSource.Directory,
            SyncStatus = SyncStatus.Success,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginMarketplace>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaPluginMarketplace
        {
            ID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            DefaultInstallationPreference = BetaPluginInstallationPreference.AutoInstall,
            LastSyncEndedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            LastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8",
            Name = "engineering-tools",
            Owner = new BetaPluginOwnerOrganization(),
            Source = BetaPluginMarketplaceSource.Directory,
            SyncStatus = SyncStatus.Success,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginMarketplace>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        ApiEnum<string, BetaPluginInstallationPreference> expectedDefaultInstallationPreference =
            BetaPluginInstallationPreference.AutoInstall;
        DateTimeOffset expectedLastSyncEndedAt = DateTimeOffset.Parse(
            "2026-03-14T09:26:53.589793Z"
        );
        string expectedLastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8";
        string expectedName = "engineering-tools";
        BetaPluginOwner expectedOwner = new BetaPluginOwnerOrganization();
        ApiEnum<string, BetaPluginMarketplaceSource> expectedSource =
            BetaPluginMarketplaceSource.Directory;
        ApiEnum<string, SyncStatus> expectedSyncStatus = SyncStatus.Success;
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
        var model = new BetaPluginMarketplace
        {
            ID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            DefaultInstallationPreference = BetaPluginInstallationPreference.AutoInstall,
            LastSyncEndedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            LastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8",
            Name = "engineering-tools",
            Owner = new BetaPluginOwnerOrganization(),
            Source = BetaPluginMarketplaceSource.Directory,
            SyncStatus = SyncStatus.Success,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaPluginMarketplace
        {
            ID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            DefaultInstallationPreference = BetaPluginInstallationPreference.AutoInstall,
            LastSyncEndedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            LastSyncReadSha = "9fceb02d0ae598e95dc970b74767f19372d61af8",
            Name = "engineering-tools",
            Owner = new BetaPluginOwnerOrganization(),
            Source = BetaPluginMarketplaceSource.Directory,
            SyncStatus = SyncStatus.Success,
        };

        BetaPluginMarketplace copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SyncStatusTest : TestBase
{
    [Theory]
    [InlineData(SyncStatus.FailedAuth)]
    [InlineData(SyncStatus.FailedContent)]
    [InlineData(SyncStatus.FailedLimits)]
    [InlineData(SyncStatus.FailedTransient)]
    [InlineData(SyncStatus.InProgress)]
    [InlineData(SyncStatus.Success)]
    public void Validation_Works(SyncStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SyncStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SyncStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SyncStatus.FailedAuth, 0, "failed_auth")]
    [InlineData(SyncStatus.FailedContent, 1, "failed_content")]
    [InlineData(SyncStatus.FailedLimits, 2, "failed_limits")]
    [InlineData(SyncStatus.FailedTransient, 3, "failed_transient")]
    [InlineData(SyncStatus.InProgress, 4, "in_progress")]
    [InlineData(SyncStatus.Success, 5, "success")]
    public void EnumMemberSerializationRoundtrip_Works(
        SyncStatus rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SyncStatus> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SyncStatus>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, SyncStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SyncStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
