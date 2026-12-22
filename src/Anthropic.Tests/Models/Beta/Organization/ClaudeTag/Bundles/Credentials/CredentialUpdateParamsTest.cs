using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class CredentialUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CredentialUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CredentialID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            AllowedHosts = ["string"],
            Auth = new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            ),
            DisplayName = "Internal billing API",
            PathPrefixes = ["string"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        string expectedCredentialID = "apc_01SvpyRQK3nN6eH9uhRA7n1q";
        List<string> expectedAllowedHosts = ["string"];
        BetaClaudeTagBundleCredentialAuthUpdate expectedAuth =
            new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            );
        string expectedDisplayName = "Internal billing API";
        List<string> expectedPathPrefixes = ["string"];
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedBundleID, parameters.BundleID);
        Assert.Equal(expectedCredentialID, parameters.CredentialID);
        Assert.NotNull(parameters.AllowedHosts);
        Assert.Equal(expectedAllowedHosts.Count, parameters.AllowedHosts.Count);
        for (int i = 0; i < expectedAllowedHosts.Count; i++)
        {
            Assert.Equal(expectedAllowedHosts[i], parameters.AllowedHosts[i]);
        }
        Assert.Equal(expectedAuth, parameters.Auth);
        Assert.Equal(expectedDisplayName, parameters.DisplayName);
        Assert.NotNull(parameters.PathPrefixes);
        Assert.Equal(expectedPathPrefixes.Count, parameters.PathPrefixes.Count);
        for (int i = 0; i < expectedPathPrefixes.Count; i++)
        {
            Assert.Equal(expectedPathPrefixes[i], parameters.PathPrefixes[i]);
        }
        Assert.NotNull(parameters.Betas);
        Assert.Equal(expectedBetas.Count, parameters.Betas.Count);
        for (int i = 0; i < expectedBetas.Count; i++)
        {
            Assert.Equal(expectedBetas[i], parameters.Betas[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new CredentialUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CredentialID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            PathPrefixes = ["string"],
        };

        Assert.Null(parameters.AllowedHosts);
        Assert.False(parameters.RawBodyData.ContainsKey("allowed_hosts"));
        Assert.Null(parameters.Auth);
        Assert.False(parameters.RawBodyData.ContainsKey("auth"));
        Assert.Null(parameters.DisplayName);
        Assert.False(parameters.RawBodyData.ContainsKey("display_name"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new CredentialUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CredentialID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            PathPrefixes = ["string"],

            // Null should be interpreted as omitted for these properties
            AllowedHosts = null,
            Auth = null,
            DisplayName = null,
            Betas = null,
        };

        Assert.Null(parameters.AllowedHosts);
        Assert.False(parameters.RawBodyData.ContainsKey("allowed_hosts"));
        Assert.Null(parameters.Auth);
        Assert.False(parameters.RawBodyData.ContainsKey("auth"));
        Assert.Null(parameters.DisplayName);
        Assert.False(parameters.RawBodyData.ContainsKey("display_name"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new CredentialUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CredentialID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            AllowedHosts = ["string"],
            Auth = new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            ),
            DisplayName = "Internal billing API",
            PathPrefixes = ["string"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            AllowedHosts = null,
            Auth = null,
            DisplayName = null,
            Betas = null,
        };

        Assert.Null(parameters.AllowedHosts);
        Assert.False(parameters.RawBodyData.ContainsKey("allowed_hosts"));
        Assert.Null(parameters.Auth);
        Assert.False(parameters.RawBodyData.ContainsKey("auth"));
        Assert.Null(parameters.DisplayName);
        Assert.False(parameters.RawBodyData.ContainsKey("display_name"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new CredentialUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CredentialID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            AllowedHosts = ["string"],
            Auth = new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            ),
            DisplayName = "Internal billing API",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.PathPrefixes);
        Assert.False(parameters.RawBodyData.ContainsKey("path_prefixes"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new CredentialUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CredentialID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            AllowedHosts = ["string"],
            Auth = new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            ),
            DisplayName = "Internal billing API",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            PathPrefixes = null,
        };

        Assert.Null(parameters.PathPrefixes);
        Assert.True(parameters.RawBodyData.ContainsKey("path_prefixes"));
    }

    [Fact]
    public void Url_Works()
    {
        CredentialUpdateParams parameters = new()
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CredentialID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/claude_tag/bundles/capp_011CZkZjLP1cWxj5EtMmdgbq/credentials/apc_01SvpyRQK3nN6eH9uhRA7n1q"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        CredentialUpdateParams parameters = new()
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CredentialID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22,experimental-claude-tag-2026-10-21"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CredentialUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            CredentialID = "apc_01SvpyRQK3nN6eH9uhRA7n1q",
            AllowedHosts = ["string"],
            Auth = new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            ),
            DisplayName = "Internal billing API",
            PathPrefixes = ["string"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        CredentialUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
