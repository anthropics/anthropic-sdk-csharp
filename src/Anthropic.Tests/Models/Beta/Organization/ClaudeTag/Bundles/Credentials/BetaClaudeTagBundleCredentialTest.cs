using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredential
        {
            ID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            AllowedHosts = ["api.example.com"],
            Auth = new BetaClaudeTagBundleCredentialBearerAuth([new("Authorization")]),
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CreatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z"),
            DisplayName = "Internal billing API",
            LastUsedAt = null,
            PathPrefixes = ["/api/v1/"],
            ReadOnly = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z"),
        };

        string expectedID = "apc_01SvpyRQK3nN6eH9uhRA7n1q";
        List<string> expectedAllowedHosts = ["api.example.com"];
        BetaClaudeTagBundleCredentialAuth expectedAuth =
            new BetaClaudeTagBundleCredentialBearerAuth([new("Authorization")]);
        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z");
        string expectedDisplayName = "Internal billing API";
        List<string> expectedPathPrefixes = ["/api/v1/"];
        bool expectedReadOnly = false;
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_credential");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAllowedHosts.Count, model.AllowedHosts.Count);
        for (int i = 0; i < expectedAllowedHosts.Count; i++)
        {
            Assert.Equal(expectedAllowedHosts[i], model.AllowedHosts[i]);
        }
        Assert.Equal(expectedAuth, model.Auth);
        Assert.Equal(expectedBundleID, model.BundleID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDisplayName, model.DisplayName);
        Assert.Null(model.LastUsedAt);
        Assert.NotNull(model.PathPrefixes);
        Assert.Equal(expectedPathPrefixes.Count, model.PathPrefixes.Count);
        for (int i = 0; i < expectedPathPrefixes.Count; i++)
        {
            Assert.Equal(expectedPathPrefixes[i], model.PathPrefixes[i]);
        }
        Assert.Equal(expectedReadOnly, model.ReadOnly);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredential
        {
            ID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            AllowedHosts = ["api.example.com"],
            Auth = new BetaClaudeTagBundleCredentialBearerAuth([new("Authorization")]),
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CreatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z"),
            DisplayName = "Internal billing API",
            LastUsedAt = null,
            PathPrefixes = ["/api/v1/"],
            ReadOnly = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredential>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredential
        {
            ID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            AllowedHosts = ["api.example.com"],
            Auth = new BetaClaudeTagBundleCredentialBearerAuth([new("Authorization")]),
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CreatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z"),
            DisplayName = "Internal billing API",
            LastUsedAt = null,
            PathPrefixes = ["/api/v1/"],
            ReadOnly = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredential>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "apc_01SvpyRQK3nN6eH9uhRA7n1q";
        List<string> expectedAllowedHosts = ["api.example.com"];
        BetaClaudeTagBundleCredentialAuth expectedAuth =
            new BetaClaudeTagBundleCredentialBearerAuth([new("Authorization")]);
        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z");
        string expectedDisplayName = "Internal billing API";
        List<string> expectedPathPrefixes = ["/api/v1/"];
        bool expectedReadOnly = false;
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_credential");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAllowedHosts.Count, deserialized.AllowedHosts.Count);
        for (int i = 0; i < expectedAllowedHosts.Count; i++)
        {
            Assert.Equal(expectedAllowedHosts[i], deserialized.AllowedHosts[i]);
        }
        Assert.Equal(expectedAuth, deserialized.Auth);
        Assert.Equal(expectedBundleID, deserialized.BundleID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDisplayName, deserialized.DisplayName);
        Assert.Null(deserialized.LastUsedAt);
        Assert.NotNull(deserialized.PathPrefixes);
        Assert.Equal(expectedPathPrefixes.Count, deserialized.PathPrefixes.Count);
        for (int i = 0; i < expectedPathPrefixes.Count; i++)
        {
            Assert.Equal(expectedPathPrefixes[i], deserialized.PathPrefixes[i]);
        }
        Assert.Equal(expectedReadOnly, deserialized.ReadOnly);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleCredential
        {
            ID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            AllowedHosts = ["api.example.com"],
            Auth = new BetaClaudeTagBundleCredentialBearerAuth([new("Authorization")]),
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CreatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z"),
            DisplayName = "Internal billing API",
            LastUsedAt = null,
            PathPrefixes = ["/api/v1/"],
            ReadOnly = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleCredential
        {
            ID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            AllowedHosts = ["api.example.com"],
            Auth = new BetaClaudeTagBundleCredentialBearerAuth([new("Authorization")]),
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CreatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z"),
            DisplayName = "Internal billing API",
            LastUsedAt = null,
            PathPrefixes = ["/api/v1/"],
            ReadOnly = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-09T18:00:00Z"),
        };

        BetaClaudeTagBundleCredential copied = new(model);

        Assert.Equal(model, copied);
    }
}
