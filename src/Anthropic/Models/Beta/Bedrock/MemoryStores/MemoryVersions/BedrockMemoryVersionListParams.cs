using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.MemoryStores.Memories;
using Anthropic.Models.Beta.MemoryStores.MemoryVersions;
using Anthropic.Services.Beta.Bedrock.MemoryStores;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

/// <summary>
/// List Memory Versions
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class BedrockMemoryVersionListParams : ParamsBase
{
    public string? MemoryStoreID { get; init; }

    /// <summary>
    /// Return versions created at or after this time (inclusive).
    /// </summary>
    public DateTimeOffset? CreatedAtGte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("created_at[gte]");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("created_at[gte]");
                return;
            }

            this._rawQueryData.Set("created_at[gte]", value);
        }
    }

    /// <summary>
    /// Return versions created at or before this time (inclusive).
    /// </summary>
    public DateTimeOffset? CreatedAtLte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("created_at[lte]");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("created_at[lte]");
                return;
            }

            this._rawQueryData.Set("created_at[lte]", value);
        }
    }

    /// <summary>
    /// When true, returns only versions that the caller wrote through the API. Default: false.
    /// </summary>
    public bool? CreatedByMe
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<bool>("created_by_me");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("created_by_me");
                return;
            }

            this._rawQueryData.Set("created_by_me", value);
        }
    }

    /// <summary>
    /// The maximum number of versions to return per page, from 1 to 100. Defaults
    /// to 20. With `view=full`, a page holds at most 20 versions.
    /// </summary>
    public int? Limit
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<int>("limit");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("limit");
                return;
            }

            this._rawQueryData.Set("limit", value);
        }
    }

    /// <summary>
    /// Return only versions of the memory with this ID (`mem_...`). The filter follows
    /// renames and still works after the memory is deleted.
    /// </summary>
    public string? MemoryID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("memory_id");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("memory_id");
                return;
            }

            this._rawQueryData.Set("memory_id", value);
        }
    }

    /// <summary>
    /// Return only versions that record this kind of change.
    /// </summary>
    public ApiEnum<string, BetaManagedAgentsMemoryVersionOperation>? Operation
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<
                ApiEnum<string, BetaManagedAgentsMemoryVersionOperation>
            >("operation");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("operation");
                return;
            }

            this._rawQueryData.Set("operation", value);
        }
    }

    /// <summary>
    /// Opaque pagination cursor from a previous response.
    /// </summary>
    public string? Page
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("page");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("page");
                return;
            }

            this._rawQueryData.Set("page", value);
        }
    }

    /// <summary>
    /// Return only versions that an agent of the session with this ID wrote.
    /// </summary>
    public string? SessionID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("session_id");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("session_id");
                return;
            }

            this._rawQueryData.Set("session_id", value);
        }
    }

    /// <summary>
    /// Return only versions that the agent of the thread with this ID wrote.
    /// </summary>
    public string? SessionThreadID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("session_thread_id");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("session_thread_id");
                return;
            }

            this._rawQueryData.Set("session_thread_id", value);
        }
    }

    /// <summary>
    /// Return only the version that the tool call with this `agent.tool_use` event
    /// ID appended, if it appended one.
    /// </summary>
    public string? ToolUseID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("tool_use_id");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("tool_use_id");
                return;
            }

            this._rawQueryData.Set("tool_use_id", value);
        }
    }

    /// <summary>
    /// Whether a `memory` or `memory_version` in the response includes its `content`.
    /// Defaults to `full` on retrieve operations and to `basic` on list, create,
    /// and update operations.
    ///
    /// <para>With `full`, list operations return at most 20 items per page.</para>
    /// </summary>
    public ApiEnum<string, BetaManagedAgentsMemoryView>? View
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<
                ApiEnum<string, BetaManagedAgentsMemoryView>
            >("view");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("view");
                return;
            }

            this._rawQueryData.Set("view", value);
        }
    }

    /// <summary>
    /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in
    /// this header.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, AnthropicBeta>>? Betas
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, AnthropicBeta>>
            >("anthropic-beta");
        }
        init
        {
            if (value == null)
            {
                this._rawHeaderData.Remove("anthropic-beta");
                return;
            }

            this._rawHeaderData.Set<ImmutableArray<ApiEnum<string, AnthropicBeta>>?>(
                "anthropic-beta",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public BedrockMemoryVersionListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockMemoryVersionListParams(
        BedrockMemoryVersionListParams bedrockMemoryVersionListParams
    )
        : base(bedrockMemoryVersionListParams)
    {
        this.MemoryStoreID = bedrockMemoryVersionListParams.MemoryStoreID;
    }
#pragma warning restore CS8618

    public BedrockMemoryVersionListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BedrockMemoryVersionListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string memoryStoreID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.MemoryStoreID = memoryStoreID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static BedrockMemoryVersionListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string memoryStoreID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            memoryStoreID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["MemoryStoreID"] = JsonSerializer.SerializeToElement(this.MemoryStoreID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(BedrockMemoryVersionListParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.MemoryStoreID?.Equals(other.MemoryStoreID) ?? other.MemoryStoreID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/v1/memory_stores/{0}/memory_versions",
                    ParamsBase.EncodePathSegment(this.MemoryStoreID, nameof(this.MemoryStoreID))
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/memory_stores/{memory_store_id}/memory_versions";

    internal override IReadOnlyList<string> QueryParams =>
        [
            "created_at[gte]",
            "created_at[lte]",
            "created_by_me",
            "limit",
            "memory_id",
            "operation",
            "page",
            "session_id",
            "session_thread_id",
            "tool_use_id",
            "view",
        ];

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        BedrockMemoryVersionService.AddDefaultHeaders(request);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
