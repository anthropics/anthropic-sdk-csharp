using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

public class BetaClaudeTagBundleDomainTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleDomain
        {
            ID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",
            Action = new BetaClaudeTagBundleDomainAllow(),
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CreatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z"),
            Match = new()
            {
                Condition = null,
                Hosts = ["example.com"],
                Methods =
                [
                    BetaClaudeTagBundleDomainMethod.Get,
                    BetaClaudeTagBundleDomainMethod.Head,
                    BetaClaudeTagBundleDomainMethod.Options,
                ],
                PathPatterns = ["^/docs(/|$)"],
                Ports = [443],
            },
            ReadOnly = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z"),
        };

        string expectedID = "apr_01SvpyRQK3nN6eH9uhRA7n1q";
        BetaClaudeTagBundleDomainAction expectedAction = new BetaClaudeTagBundleDomainAllow();
        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z");
        BetaClaudeTagBundleDomainMatch expectedMatch = new()
        {
            Condition = null,
            Hosts = ["example.com"],
            Methods =
            [
                BetaClaudeTagBundleDomainMethod.Get,
                BetaClaudeTagBundleDomainMethod.Head,
                BetaClaudeTagBundleDomainMethod.Options,
            ],
            PathPatterns = ["^/docs(/|$)"],
            Ports = [443],
        };
        bool expectedReadOnly = false;
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_domain");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAction, model.Action);
        Assert.Equal(expectedBundleID, model.BundleID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedMatch, model.Match);
        Assert.Equal(expectedReadOnly, model.ReadOnly);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleDomain
        {
            ID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",
            Action = new BetaClaudeTagBundleDomainAllow(),
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CreatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z"),
            Match = new()
            {
                Condition = null,
                Hosts = ["example.com"],
                Methods =
                [
                    BetaClaudeTagBundleDomainMethod.Get,
                    BetaClaudeTagBundleDomainMethod.Head,
                    BetaClaudeTagBundleDomainMethod.Options,
                ],
                PathPatterns = ["^/docs(/|$)"],
                Ports = [443],
            },
            ReadOnly = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleDomain>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleDomain
        {
            ID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",
            Action = new BetaClaudeTagBundleDomainAllow(),
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CreatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z"),
            Match = new()
            {
                Condition = null,
                Hosts = ["example.com"],
                Methods =
                [
                    BetaClaudeTagBundleDomainMethod.Get,
                    BetaClaudeTagBundleDomainMethod.Head,
                    BetaClaudeTagBundleDomainMethod.Options,
                ],
                PathPatterns = ["^/docs(/|$)"],
                Ports = [443],
            },
            ReadOnly = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleDomain>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "apr_01SvpyRQK3nN6eH9uhRA7n1q";
        BetaClaudeTagBundleDomainAction expectedAction = new BetaClaudeTagBundleDomainAllow();
        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z");
        BetaClaudeTagBundleDomainMatch expectedMatch = new()
        {
            Condition = null,
            Hosts = ["example.com"],
            Methods =
            [
                BetaClaudeTagBundleDomainMethod.Get,
                BetaClaudeTagBundleDomainMethod.Head,
                BetaClaudeTagBundleDomainMethod.Options,
            ],
            PathPatterns = ["^/docs(/|$)"],
            Ports = [443],
        };
        bool expectedReadOnly = false;
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_domain");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAction, deserialized.Action);
        Assert.Equal(expectedBundleID, deserialized.BundleID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedMatch, deserialized.Match);
        Assert.Equal(expectedReadOnly, deserialized.ReadOnly);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleDomain
        {
            ID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",
            Action = new BetaClaudeTagBundleDomainAllow(),
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CreatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z"),
            Match = new()
            {
                Condition = null,
                Hosts = ["example.com"],
                Methods =
                [
                    BetaClaudeTagBundleDomainMethod.Get,
                    BetaClaudeTagBundleDomainMethod.Head,
                    BetaClaudeTagBundleDomainMethod.Options,
                ],
                PathPatterns = ["^/docs(/|$)"],
                Ports = [443],
            },
            ReadOnly = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleDomain
        {
            ID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",
            Action = new BetaClaudeTagBundleDomainAllow(),
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CreatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z"),
            Match = new()
            {
                Condition = null,
                Hosts = ["example.com"],
                Methods =
                [
                    BetaClaudeTagBundleDomainMethod.Get,
                    BetaClaudeTagBundleDomainMethod.Head,
                    BetaClaudeTagBundleDomainMethod.Options,
                ],
                PathPatterns = ["^/docs(/|$)"],
                Ports = [443],
            },
            ReadOnly = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-01T17:00:00Z"),
        };

        BetaClaudeTagBundleDomain copied = new(model);

        Assert.Equal(model, copied);
    }
}
