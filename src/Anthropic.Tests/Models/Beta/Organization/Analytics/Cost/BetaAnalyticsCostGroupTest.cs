using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Analytics;
using Anthropic.Models.Beta.Organization.Analytics.Cost;

namespace Anthropic.Tests.Models.Beta.Organization.Analytics.Cost;

public class BetaAnalyticsCostGroupTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaAnalyticsCostGroup
        {
            Actor = new BetaAnalyticsReportUserActor()
            {
                Deleted = false,
                EmailAddress = "user@example.com",
                Name = "Jane Doe",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            ActorType = BetaAnalyticsActorType.UserActor,
            AgentID = "agent_01VHd3EAGJ6PLkP9LM7DDu3f",
            ApiKeyID = "apikey_01BcDeFgHjKmNpQrStUvWxYz",
            ClaudeProjectID = "claude_proj_01Nm7PqRsTuVwXyZaBcDeFgH",
            ClaudeTagCategory = BetaAnalyticsClaudeTagCategory.Dm,
            ClaudeTagUserID = "U0123ABCDEF",
            ContextWindow = BetaAnalyticsContextWindow.From0To200k,
            CostType = BetaAnalyticsGroupedCostType.Tokens,
            DeploymentID = "depl_01JFC6ihzZHtAuyHsaENdJhY",
            EnvironmentID = "env_017oTjuGedHtjhJauVC5xGJD",
            InferenceGeo = BetaAnalyticsUsageCostInferenceGeo.Global,
            Model = "claude-opus-5-5",
            OrganizationID = "12345678-1234-5678-1234-567812345678",
            Product = "chat",
            RbacGroupID = "rbac_group_012rppKaSVsmTo6NqRDXQXNF",
            ServiceTier = BetaAnalyticsServiceTier.Standard,
            SessionID = "sesn_0187kPDyNCwibNNvfaPEApCJ",
            SlackChannelID = "C0123ABCDEF",
            Speed = BetaAnalyticsSpeed.Fast,
            Tags = new Dictionary<string, IReadOnlyDictionary<string, string?>>()
            {
                {
                    "foo",
                    new Dictionary<string, string?>() { { "foo", "string" } }
                },
            },
            TokenType = BetaAnalyticsTokenType.CacheCreationEphemeral1hInputTokens,
            UserProfileID = "uprof_01M33NeYUQK2WV9PpYcsPHLi",
            WorkspaceID = "wrkspc_01AbCdEfGhJkLmNpQrStUvWx",
        };

        BetaAnalyticsActor expectedActor = new BetaAnalyticsReportUserActor()
        {
            Deleted = false,
            EmailAddress = "user@example.com",
            Name = "Jane Doe",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        ApiEnum<string, BetaAnalyticsActorType> expectedActorType =
            BetaAnalyticsActorType.UserActor;
        string expectedAgentID = "agent_01VHd3EAGJ6PLkP9LM7DDu3f";
        string expectedApiKeyID = "apikey_01BcDeFgHjKmNpQrStUvWxYz";
        string expectedClaudeProjectID = "claude_proj_01Nm7PqRsTuVwXyZaBcDeFgH";
        ApiEnum<string, BetaAnalyticsClaudeTagCategory> expectedClaudeTagCategory =
            BetaAnalyticsClaudeTagCategory.Dm;
        string expectedClaudeTagUserID = "U0123ABCDEF";
        ApiEnum<string, BetaAnalyticsContextWindow> expectedContextWindow =
            BetaAnalyticsContextWindow.From0To200k;
        ApiEnum<string, BetaAnalyticsGroupedCostType> expectedCostType =
            BetaAnalyticsGroupedCostType.Tokens;
        string expectedDeploymentID = "depl_01JFC6ihzZHtAuyHsaENdJhY";
        string expectedEnvironmentID = "env_017oTjuGedHtjhJauVC5xGJD";
        ApiEnum<string, BetaAnalyticsUsageCostInferenceGeo> expectedInferenceGeo =
            BetaAnalyticsUsageCostInferenceGeo.Global;
        string expectedModel = "claude-opus-5-5";
        string expectedOrganizationID = "12345678-1234-5678-1234-567812345678";
        string expectedProduct = "chat";
        string expectedRbacGroupID = "rbac_group_012rppKaSVsmTo6NqRDXQXNF";
        ApiEnum<string, BetaAnalyticsServiceTier> expectedServiceTier =
            BetaAnalyticsServiceTier.Standard;
        string expectedSessionID = "sesn_0187kPDyNCwibNNvfaPEApCJ";
        string expectedSlackChannelID = "C0123ABCDEF";
        ApiEnum<string, BetaAnalyticsSpeed> expectedSpeed = BetaAnalyticsSpeed.Fast;
        Dictionary<string, Dictionary<string, string?>> expectedTags = new()
        {
            {
                "foo",
                new Dictionary<string, string?>() { { "foo", "string" } }
            },
        };
        ApiEnum<string, BetaAnalyticsTokenType> expectedTokenType =
            BetaAnalyticsTokenType.CacheCreationEphemeral1hInputTokens;
        string expectedUserProfileID = "uprof_01M33NeYUQK2WV9PpYcsPHLi";
        string expectedWorkspaceID = "wrkspc_01AbCdEfGhJkLmNpQrStUvWx";

        Assert.Equal(expectedActor, model.Actor);
        Assert.Equal(expectedActorType, model.ActorType);
        Assert.Equal(expectedAgentID, model.AgentID);
        Assert.Equal(expectedApiKeyID, model.ApiKeyID);
        Assert.Equal(expectedClaudeProjectID, model.ClaudeProjectID);
        Assert.Equal(expectedClaudeTagCategory, model.ClaudeTagCategory);
        Assert.Equal(expectedClaudeTagUserID, model.ClaudeTagUserID);
        Assert.Equal(expectedContextWindow, model.ContextWindow);
        Assert.Equal(expectedCostType, model.CostType);
        Assert.Equal(expectedDeploymentID, model.DeploymentID);
        Assert.Equal(expectedEnvironmentID, model.EnvironmentID);
        Assert.Equal(expectedInferenceGeo, model.InferenceGeo);
        Assert.Equal(expectedModel, model.Model);
        Assert.Equal(expectedOrganizationID, model.OrganizationID);
        Assert.Equal(expectedProduct, model.Product);
        Assert.Equal(expectedRbacGroupID, model.RbacGroupID);
        Assert.Equal(expectedServiceTier, model.ServiceTier);
        Assert.Equal(expectedSessionID, model.SessionID);
        Assert.Equal(expectedSlackChannelID, model.SlackChannelID);
        Assert.Equal(expectedSpeed, model.Speed);
        Assert.NotNull(model.Tags);
        Assert.Equal(expectedTags.Count, model.Tags.Count);
        foreach (var item in expectedTags)
        {
            Assert.True(model.Tags.TryGetValue(item.Key, out var value));

            Assert.Equal(value.Count, model.Tags[item.Key].Count);
            foreach (var item1 in value)
            {
                Assert.True(model.Tags[item.Key].TryGetValue(item1.Key, out var value1));

                Assert.Equal(value1, model.Tags[item.Key][item1.Key]);
            }
        }
        Assert.Equal(expectedTokenType, model.TokenType);
        Assert.Equal(expectedUserProfileID, model.UserProfileID);
        Assert.Equal(expectedWorkspaceID, model.WorkspaceID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaAnalyticsCostGroup
        {
            Actor = new BetaAnalyticsReportUserActor()
            {
                Deleted = false,
                EmailAddress = "user@example.com",
                Name = "Jane Doe",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            ActorType = BetaAnalyticsActorType.UserActor,
            AgentID = "agent_01VHd3EAGJ6PLkP9LM7DDu3f",
            ApiKeyID = "apikey_01BcDeFgHjKmNpQrStUvWxYz",
            ClaudeProjectID = "claude_proj_01Nm7PqRsTuVwXyZaBcDeFgH",
            ClaudeTagCategory = BetaAnalyticsClaudeTagCategory.Dm,
            ClaudeTagUserID = "U0123ABCDEF",
            ContextWindow = BetaAnalyticsContextWindow.From0To200k,
            CostType = BetaAnalyticsGroupedCostType.Tokens,
            DeploymentID = "depl_01JFC6ihzZHtAuyHsaENdJhY",
            EnvironmentID = "env_017oTjuGedHtjhJauVC5xGJD",
            InferenceGeo = BetaAnalyticsUsageCostInferenceGeo.Global,
            Model = "claude-opus-5-5",
            OrganizationID = "12345678-1234-5678-1234-567812345678",
            Product = "chat",
            RbacGroupID = "rbac_group_012rppKaSVsmTo6NqRDXQXNF",
            ServiceTier = BetaAnalyticsServiceTier.Standard,
            SessionID = "sesn_0187kPDyNCwibNNvfaPEApCJ",
            SlackChannelID = "C0123ABCDEF",
            Speed = BetaAnalyticsSpeed.Fast,
            Tags = new Dictionary<string, IReadOnlyDictionary<string, string?>>()
            {
                {
                    "foo",
                    new Dictionary<string, string?>() { { "foo", "string" } }
                },
            },
            TokenType = BetaAnalyticsTokenType.CacheCreationEphemeral1hInputTokens,
            UserProfileID = "uprof_01M33NeYUQK2WV9PpYcsPHLi",
            WorkspaceID = "wrkspc_01AbCdEfGhJkLmNpQrStUvWx",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAnalyticsCostGroup>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaAnalyticsCostGroup
        {
            Actor = new BetaAnalyticsReportUserActor()
            {
                Deleted = false,
                EmailAddress = "user@example.com",
                Name = "Jane Doe",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            ActorType = BetaAnalyticsActorType.UserActor,
            AgentID = "agent_01VHd3EAGJ6PLkP9LM7DDu3f",
            ApiKeyID = "apikey_01BcDeFgHjKmNpQrStUvWxYz",
            ClaudeProjectID = "claude_proj_01Nm7PqRsTuVwXyZaBcDeFgH",
            ClaudeTagCategory = BetaAnalyticsClaudeTagCategory.Dm,
            ClaudeTagUserID = "U0123ABCDEF",
            ContextWindow = BetaAnalyticsContextWindow.From0To200k,
            CostType = BetaAnalyticsGroupedCostType.Tokens,
            DeploymentID = "depl_01JFC6ihzZHtAuyHsaENdJhY",
            EnvironmentID = "env_017oTjuGedHtjhJauVC5xGJD",
            InferenceGeo = BetaAnalyticsUsageCostInferenceGeo.Global,
            Model = "claude-opus-5-5",
            OrganizationID = "12345678-1234-5678-1234-567812345678",
            Product = "chat",
            RbacGroupID = "rbac_group_012rppKaSVsmTo6NqRDXQXNF",
            ServiceTier = BetaAnalyticsServiceTier.Standard,
            SessionID = "sesn_0187kPDyNCwibNNvfaPEApCJ",
            SlackChannelID = "C0123ABCDEF",
            Speed = BetaAnalyticsSpeed.Fast,
            Tags = new Dictionary<string, IReadOnlyDictionary<string, string?>>()
            {
                {
                    "foo",
                    new Dictionary<string, string?>() { { "foo", "string" } }
                },
            },
            TokenType = BetaAnalyticsTokenType.CacheCreationEphemeral1hInputTokens,
            UserProfileID = "uprof_01M33NeYUQK2WV9PpYcsPHLi",
            WorkspaceID = "wrkspc_01AbCdEfGhJkLmNpQrStUvWx",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAnalyticsCostGroup>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaAnalyticsActor expectedActor = new BetaAnalyticsReportUserActor()
        {
            Deleted = false,
            EmailAddress = "user@example.com",
            Name = "Jane Doe",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        ApiEnum<string, BetaAnalyticsActorType> expectedActorType =
            BetaAnalyticsActorType.UserActor;
        string expectedAgentID = "agent_01VHd3EAGJ6PLkP9LM7DDu3f";
        string expectedApiKeyID = "apikey_01BcDeFgHjKmNpQrStUvWxYz";
        string expectedClaudeProjectID = "claude_proj_01Nm7PqRsTuVwXyZaBcDeFgH";
        ApiEnum<string, BetaAnalyticsClaudeTagCategory> expectedClaudeTagCategory =
            BetaAnalyticsClaudeTagCategory.Dm;
        string expectedClaudeTagUserID = "U0123ABCDEF";
        ApiEnum<string, BetaAnalyticsContextWindow> expectedContextWindow =
            BetaAnalyticsContextWindow.From0To200k;
        ApiEnum<string, BetaAnalyticsGroupedCostType> expectedCostType =
            BetaAnalyticsGroupedCostType.Tokens;
        string expectedDeploymentID = "depl_01JFC6ihzZHtAuyHsaENdJhY";
        string expectedEnvironmentID = "env_017oTjuGedHtjhJauVC5xGJD";
        ApiEnum<string, BetaAnalyticsUsageCostInferenceGeo> expectedInferenceGeo =
            BetaAnalyticsUsageCostInferenceGeo.Global;
        string expectedModel = "claude-opus-5-5";
        string expectedOrganizationID = "12345678-1234-5678-1234-567812345678";
        string expectedProduct = "chat";
        string expectedRbacGroupID = "rbac_group_012rppKaSVsmTo6NqRDXQXNF";
        ApiEnum<string, BetaAnalyticsServiceTier> expectedServiceTier =
            BetaAnalyticsServiceTier.Standard;
        string expectedSessionID = "sesn_0187kPDyNCwibNNvfaPEApCJ";
        string expectedSlackChannelID = "C0123ABCDEF";
        ApiEnum<string, BetaAnalyticsSpeed> expectedSpeed = BetaAnalyticsSpeed.Fast;
        Dictionary<string, Dictionary<string, string?>> expectedTags = new()
        {
            {
                "foo",
                new Dictionary<string, string?>() { { "foo", "string" } }
            },
        };
        ApiEnum<string, BetaAnalyticsTokenType> expectedTokenType =
            BetaAnalyticsTokenType.CacheCreationEphemeral1hInputTokens;
        string expectedUserProfileID = "uprof_01M33NeYUQK2WV9PpYcsPHLi";
        string expectedWorkspaceID = "wrkspc_01AbCdEfGhJkLmNpQrStUvWx";

        Assert.Equal(expectedActor, deserialized.Actor);
        Assert.Equal(expectedActorType, deserialized.ActorType);
        Assert.Equal(expectedAgentID, deserialized.AgentID);
        Assert.Equal(expectedApiKeyID, deserialized.ApiKeyID);
        Assert.Equal(expectedClaudeProjectID, deserialized.ClaudeProjectID);
        Assert.Equal(expectedClaudeTagCategory, deserialized.ClaudeTagCategory);
        Assert.Equal(expectedClaudeTagUserID, deserialized.ClaudeTagUserID);
        Assert.Equal(expectedContextWindow, deserialized.ContextWindow);
        Assert.Equal(expectedCostType, deserialized.CostType);
        Assert.Equal(expectedDeploymentID, deserialized.DeploymentID);
        Assert.Equal(expectedEnvironmentID, deserialized.EnvironmentID);
        Assert.Equal(expectedInferenceGeo, deserialized.InferenceGeo);
        Assert.Equal(expectedModel, deserialized.Model);
        Assert.Equal(expectedOrganizationID, deserialized.OrganizationID);
        Assert.Equal(expectedProduct, deserialized.Product);
        Assert.Equal(expectedRbacGroupID, deserialized.RbacGroupID);
        Assert.Equal(expectedServiceTier, deserialized.ServiceTier);
        Assert.Equal(expectedSessionID, deserialized.SessionID);
        Assert.Equal(expectedSlackChannelID, deserialized.SlackChannelID);
        Assert.Equal(expectedSpeed, deserialized.Speed);
        Assert.NotNull(deserialized.Tags);
        Assert.Equal(expectedTags.Count, deserialized.Tags.Count);
        foreach (var item in expectedTags)
        {
            Assert.True(deserialized.Tags.TryGetValue(item.Key, out var value));

            Assert.Equal(value.Count, deserialized.Tags[item.Key].Count);
            foreach (var item1 in value)
            {
                Assert.True(deserialized.Tags[item.Key].TryGetValue(item1.Key, out var value1));

                Assert.Equal(value1, deserialized.Tags[item.Key][item1.Key]);
            }
        }
        Assert.Equal(expectedTokenType, deserialized.TokenType);
        Assert.Equal(expectedUserProfileID, deserialized.UserProfileID);
        Assert.Equal(expectedWorkspaceID, deserialized.WorkspaceID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaAnalyticsCostGroup
        {
            Actor = new BetaAnalyticsReportUserActor()
            {
                Deleted = false,
                EmailAddress = "user@example.com",
                Name = "Jane Doe",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            ActorType = BetaAnalyticsActorType.UserActor,
            AgentID = "agent_01VHd3EAGJ6PLkP9LM7DDu3f",
            ApiKeyID = "apikey_01BcDeFgHjKmNpQrStUvWxYz",
            ClaudeProjectID = "claude_proj_01Nm7PqRsTuVwXyZaBcDeFgH",
            ClaudeTagCategory = BetaAnalyticsClaudeTagCategory.Dm,
            ClaudeTagUserID = "U0123ABCDEF",
            ContextWindow = BetaAnalyticsContextWindow.From0To200k,
            CostType = BetaAnalyticsGroupedCostType.Tokens,
            DeploymentID = "depl_01JFC6ihzZHtAuyHsaENdJhY",
            EnvironmentID = "env_017oTjuGedHtjhJauVC5xGJD",
            InferenceGeo = BetaAnalyticsUsageCostInferenceGeo.Global,
            Model = "claude-opus-5-5",
            OrganizationID = "12345678-1234-5678-1234-567812345678",
            Product = "chat",
            RbacGroupID = "rbac_group_012rppKaSVsmTo6NqRDXQXNF",
            ServiceTier = BetaAnalyticsServiceTier.Standard,
            SessionID = "sesn_0187kPDyNCwibNNvfaPEApCJ",
            SlackChannelID = "C0123ABCDEF",
            Speed = BetaAnalyticsSpeed.Fast,
            Tags = new Dictionary<string, IReadOnlyDictionary<string, string?>>()
            {
                {
                    "foo",
                    new Dictionary<string, string?>() { { "foo", "string" } }
                },
            },
            TokenType = BetaAnalyticsTokenType.CacheCreationEphemeral1hInputTokens,
            UserProfileID = "uprof_01M33NeYUQK2WV9PpYcsPHLi",
            WorkspaceID = "wrkspc_01AbCdEfGhJkLmNpQrStUvWx",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaAnalyticsCostGroup
        {
            Actor = new BetaAnalyticsReportUserActor()
            {
                Deleted = false,
                EmailAddress = "user@example.com",
                Name = "Jane Doe",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            ActorType = BetaAnalyticsActorType.UserActor,
            AgentID = "agent_01VHd3EAGJ6PLkP9LM7DDu3f",
            ApiKeyID = "apikey_01BcDeFgHjKmNpQrStUvWxYz",
            ClaudeProjectID = "claude_proj_01Nm7PqRsTuVwXyZaBcDeFgH",
            ClaudeTagCategory = BetaAnalyticsClaudeTagCategory.Dm,
            ClaudeTagUserID = "U0123ABCDEF",
            ContextWindow = BetaAnalyticsContextWindow.From0To200k,
            CostType = BetaAnalyticsGroupedCostType.Tokens,
            DeploymentID = "depl_01JFC6ihzZHtAuyHsaENdJhY",
            EnvironmentID = "env_017oTjuGedHtjhJauVC5xGJD",
            InferenceGeo = BetaAnalyticsUsageCostInferenceGeo.Global,
            Model = "claude-opus-5-5",
            OrganizationID = "12345678-1234-5678-1234-567812345678",
            Product = "chat",
            RbacGroupID = "rbac_group_012rppKaSVsmTo6NqRDXQXNF",
            ServiceTier = BetaAnalyticsServiceTier.Standard,
            SessionID = "sesn_0187kPDyNCwibNNvfaPEApCJ",
            SlackChannelID = "C0123ABCDEF",
            Speed = BetaAnalyticsSpeed.Fast,
            Tags = new Dictionary<string, IReadOnlyDictionary<string, string?>>()
            {
                {
                    "foo",
                    new Dictionary<string, string?>() { { "foo", "string" } }
                },
            },
            TokenType = BetaAnalyticsTokenType.CacheCreationEphemeral1hInputTokens,
            UserProfileID = "uprof_01M33NeYUQK2WV9PpYcsPHLi",
            WorkspaceID = "wrkspc_01AbCdEfGhJkLmNpQrStUvWx",
        };

        BetaAnalyticsCostGroup copied = new(model);

        Assert.Equal(model, copied);
    }
}
