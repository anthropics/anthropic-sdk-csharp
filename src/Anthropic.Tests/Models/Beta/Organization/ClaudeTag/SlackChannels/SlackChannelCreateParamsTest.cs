using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ClaudeTag;
using Anthropic.Models.Beta.Organization.ClaudeTag.SlackChannels;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.SlackChannels;

public class SlackChannelCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new SlackChannelCreateParams
        {
            Slack = new() { ChannelID = "C0456EFGH", WorkspaceID = "T0123ABCD" },
            Settings = new()
            {
                Enabled = true,
                EnvironmentID = "x",
                GuestPolicy = new BetaClaudeTagGuestPolicyAllow(),
                Instructions = "Keep replies short.",
                Model = "x",
                ReplyMode = new BetaClaudeTagReplyModeAutomatic(),
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BetaClaudeTagSlackChannelIdentifiers expectedSlack = new()
        {
            ChannelID = "C0456EFGH",
            WorkspaceID = "T0123ABCD",
        };
        BetaClaudeTagSettingsCreate expectedSettings = new()
        {
            Enabled = true,
            EnvironmentID = "x",
            GuestPolicy = new BetaClaudeTagGuestPolicyAllow(),
            Instructions = "Keep replies short.",
            Model = "x",
            ReplyMode = new BetaClaudeTagReplyModeAutomatic(),
        };
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedSlack, parameters.Slack);
        Assert.Equal(expectedSettings, parameters.Settings);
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
        var parameters = new SlackChannelCreateParams
        {
            Slack = new() { ChannelID = "C0456EFGH", WorkspaceID = "T0123ABCD" },
        };

        Assert.Null(parameters.Settings);
        Assert.False(parameters.RawBodyData.ContainsKey("settings"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new SlackChannelCreateParams
        {
            Slack = new() { ChannelID = "C0456EFGH", WorkspaceID = "T0123ABCD" },

            // Null should be interpreted as omitted for these properties
            Settings = null,
            Betas = null,
        };

        Assert.Null(parameters.Settings);
        Assert.False(parameters.RawBodyData.ContainsKey("settings"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new SlackChannelCreateParams
        {
            Slack = new() { ChannelID = "C0456EFGH", WorkspaceID = "T0123ABCD" },
            Settings = new()
            {
                Enabled = true,
                EnvironmentID = "x",
                GuestPolicy = new BetaClaudeTagGuestPolicyAllow(),
                Instructions = "Keep replies short.",
                Model = "x",
                ReplyMode = new BetaClaudeTagReplyModeAutomatic(),
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Settings = null,
            Betas = null,
        };

        Assert.Null(parameters.Settings);
        Assert.False(parameters.RawBodyData.ContainsKey("settings"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void Url_Works()
    {
        SlackChannelCreateParams parameters = new()
        {
            Slack = new() { ChannelID = "C0456EFGH", WorkspaceID = "T0123ABCD" },
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.anthropic.com/v1/organizations/claude_tag/slack_channels"),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        SlackChannelCreateParams parameters = new()
        {
            Slack = new() { ChannelID = "C0456EFGH", WorkspaceID = "T0123ABCD" },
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
        var parameters = new SlackChannelCreateParams
        {
            Slack = new() { ChannelID = "C0456EFGH", WorkspaceID = "T0123ABCD" },
            Settings = new()
            {
                Enabled = true,
                EnvironmentID = "x",
                GuestPolicy = new BetaClaudeTagGuestPolicyAllow(),
                Instructions = "Keep replies short.",
                Model = "x",
                ReplyMode = new BetaClaudeTagReplyModeAutomatic(),
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        SlackChannelCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
