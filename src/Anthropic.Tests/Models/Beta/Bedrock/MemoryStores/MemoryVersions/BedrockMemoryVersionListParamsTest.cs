using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;
using Anthropic.Models.Beta.MemoryStores.Memories;
using Anthropic.Models.Beta.MemoryStores.MemoryVersions;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

public class BedrockMemoryVersionListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BedrockMemoryVersionListParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedByMe = true,
            Limit = 0,
            MemoryID = "memory_id",
            Operation = BetaManagedAgentsMemoryVersionOperation.Created,
            Page = "page",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            ToolUseID = "tool_use_id",
            View = BetaManagedAgentsMemoryView.Basic,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedMemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        DateTimeOffset expectedCreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedCreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedCreatedByMe = true;
        int expectedLimit = 0;
        string expectedMemoryID = "memory_id";
        ApiEnum<string, BetaManagedAgentsMemoryVersionOperation> expectedOperation =
            BetaManagedAgentsMemoryVersionOperation.Created;
        string expectedPage = "page";
        string expectedSessionID = "session_id";
        string expectedSessionThreadID = "session_thread_id";
        string expectedToolUseID = "tool_use_id";
        ApiEnum<string, BetaManagedAgentsMemoryView> expectedView =
            BetaManagedAgentsMemoryView.Basic;
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedMemoryStoreID, parameters.MemoryStoreID);
        Assert.Equal(expectedCreatedAtGte, parameters.CreatedAtGte);
        Assert.Equal(expectedCreatedAtLte, parameters.CreatedAtLte);
        Assert.Equal(expectedCreatedByMe, parameters.CreatedByMe);
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedMemoryID, parameters.MemoryID);
        Assert.Equal(expectedOperation, parameters.Operation);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.Equal(expectedSessionID, parameters.SessionID);
        Assert.Equal(expectedSessionThreadID, parameters.SessionThreadID);
        Assert.Equal(expectedToolUseID, parameters.ToolUseID);
        Assert.Equal(expectedView, parameters.View);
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
        var parameters = new BedrockMemoryVersionListParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
        };

        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at[gte]"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at[lte]"));
        Assert.Null(parameters.CreatedByMe);
        Assert.False(parameters.RawQueryData.ContainsKey("created_by_me"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.MemoryID);
        Assert.False(parameters.RawQueryData.ContainsKey("memory_id"));
        Assert.Null(parameters.Operation);
        Assert.False(parameters.RawQueryData.ContainsKey("operation"));
        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.SessionID);
        Assert.False(parameters.RawQueryData.ContainsKey("session_id"));
        Assert.Null(parameters.SessionThreadID);
        Assert.False(parameters.RawQueryData.ContainsKey("session_thread_id"));
        Assert.Null(parameters.ToolUseID);
        Assert.False(parameters.RawQueryData.ContainsKey("tool_use_id"));
        Assert.Null(parameters.View);
        Assert.False(parameters.RawQueryData.ContainsKey("view"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BedrockMemoryVersionListParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",

            // Null should be interpreted as omitted for these properties
            CreatedAtGte = null,
            CreatedAtLte = null,
            CreatedByMe = null,
            Limit = null,
            MemoryID = null,
            Operation = null,
            Page = null,
            SessionID = null,
            SessionThreadID = null,
            ToolUseID = null,
            View = null,
            Betas = null,
        };

        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at[gte]"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at[lte]"));
        Assert.Null(parameters.CreatedByMe);
        Assert.False(parameters.RawQueryData.ContainsKey("created_by_me"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.MemoryID);
        Assert.False(parameters.RawQueryData.ContainsKey("memory_id"));
        Assert.Null(parameters.Operation);
        Assert.False(parameters.RawQueryData.ContainsKey("operation"));
        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.SessionID);
        Assert.False(parameters.RawQueryData.ContainsKey("session_id"));
        Assert.Null(parameters.SessionThreadID);
        Assert.False(parameters.RawQueryData.ContainsKey("session_thread_id"));
        Assert.Null(parameters.ToolUseID);
        Assert.False(parameters.RawQueryData.ContainsKey("tool_use_id"));
        Assert.Null(parameters.View);
        Assert.False(parameters.RawQueryData.ContainsKey("view"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new BedrockMemoryVersionListParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedByMe = true,
            Limit = 0,
            MemoryID = "memory_id",
            Operation = BetaManagedAgentsMemoryVersionOperation.Created,
            Page = "page",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            ToolUseID = "tool_use_id",
            View = BetaManagedAgentsMemoryView.Basic,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            CreatedAtGte = null,
            CreatedAtLte = null,
            CreatedByMe = null,
            Limit = null,
            MemoryID = null,
            Operation = null,
            Page = null,
            SessionID = null,
            SessionThreadID = null,
            ToolUseID = null,
            View = null,
            Betas = null,
        };

        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at[gte]"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at[lte]"));
        Assert.Null(parameters.CreatedByMe);
        Assert.False(parameters.RawQueryData.ContainsKey("created_by_me"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.MemoryID);
        Assert.False(parameters.RawQueryData.ContainsKey("memory_id"));
        Assert.Null(parameters.Operation);
        Assert.False(parameters.RawQueryData.ContainsKey("operation"));
        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.SessionID);
        Assert.False(parameters.RawQueryData.ContainsKey("session_id"));
        Assert.Null(parameters.SessionThreadID);
        Assert.False(parameters.RawQueryData.ContainsKey("session_thread_id"));
        Assert.Null(parameters.ToolUseID);
        Assert.False(parameters.RawQueryData.ContainsKey("tool_use_id"));
        Assert.Null(parameters.View);
        Assert.False(parameters.RawQueryData.ContainsKey("view"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void Url_Works()
    {
        BedrockMemoryVersionListParams parameters = new()
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CreatedByMe = true,
            Limit = 0,
            MemoryID = "memory_id",
            Operation = BetaManagedAgentsMemoryVersionOperation.Created,
            Page = "page",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            ToolUseID = "tool_use_id",
            View = BetaManagedAgentsMemoryView.Basic,
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/memory_stores/memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd/memory_versions?created_at%5bgte%5d=2019-12-27T18%3a11%3a19.117%2b00%3a00&created_at%5blte%5d=2019-12-27T18%3a11%3a19.117%2b00%3a00&created_by_me=true&limit=0&memory_id=memory_id&operation=created&page=page&session_id=session_id&session_thread_id=session_thread_id&tool_use_id=tool_use_id&view=basic"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BedrockMemoryVersionListParams parameters = new()
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22,managed-agents-2026-04-01"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BedrockMemoryVersionListParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedByMe = true,
            Limit = 0,
            MemoryID = "memory_id",
            Operation = BetaManagedAgentsMemoryVersionOperation.Created,
            Page = "page",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            ToolUseID = "tool_use_id",
            View = BetaManagedAgentsMemoryView.Basic,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BedrockMemoryVersionListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
