using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class CredentialListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CredentialListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        List<BetaClaudeTagBundleCredential> expectedData =
        [
            new()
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
        var model = new CredentialListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CredentialListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CredentialListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CredentialListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaClaudeTagBundleCredential> expectedData =
        [
            new()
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
        var model = new CredentialListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CredentialListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        CredentialListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
