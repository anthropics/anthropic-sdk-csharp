using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.MemoryStores.MemoryVersions;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

/// <summary>
/// One entry in a memory's history on Amazon Bedrock, recording a single change and
/// who made it.
///
/// <para>Every change to a memory adds one version, whether it came through the API
/// or through a memory tool. Retrieving a redacted version succeeds, with `content`,
/// `path`, `content_size_bytes`, and `content_sha256` set to `null`. Check `redacted_at`
/// to find out whether a version was redacted.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockMemoryVersion,
        BetaManagedAgentsBedrockMemoryVersionFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockMemoryVersion : JsonModel
{
    /// <summary>
    /// Unique identifier for this version (a `memver_...` value).
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The memory's UTF-8 text content as of this version. `null` when `view=basic`,
    /// when `operation` is `deleted`, or when redacted.
    /// </summary>
    public required string? Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("content");
        }
        init { this._rawData.Set("content", value); }
    }

    /// <summary>
    /// Lowercase hex SHA-256 digest of `content` as of this version (64 characters).
    /// `null` when `operation` is `deleted` or when redacted.
    /// </summary>
    public required string? ContentSha256
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("content_sha256");
        }
        init { this._rawData.Set("content_sha256", value); }
    }

    /// <summary>
    /// Size of `content` in bytes as of this version. `null` when `operation` is
    /// `deleted` or when redacted.
    /// </summary>
    public required int? ContentSizeBytes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("content_size_bytes");
        }
        init { this._rawData.Set("content_size_bytes", value); }
    }

    /// <summary>
    /// When this version was written.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// Who made this change to the memory. Redacting the version doesn't change
    /// this field.
    /// </summary>
    public required BetaManagedAgentsBedrockMemoryActor CreatedBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsBedrockMemoryActor>("created_by");
        }
        init { this._rawData.Set("created_by", value); }
    }

    /// <summary>
    /// The ID of the memory that this version belongs to (`mem_...`). It stays valid
    /// as a filter after the memory is deleted.
    /// </summary>
    public required string MemoryID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("memory_id");
        }
        init { this._rawData.Set("memory_id", value); }
    }

    /// <summary>
    /// ID of the memory store this version belongs to (a `memstore_...` value).
    /// </summary>
    public required string MemoryStoreID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("memory_store_id");
        }
        init { this._rawData.Set("memory_store_id", value); }
    }

    /// <summary>
    /// The kind of change this version records: `created`, `modified`, or `deleted`.
    /// </summary>
    public required ApiEnum<string, BetaManagedAgentsMemoryVersionOperation> Operation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, BetaManagedAgentsMemoryVersionOperation>
            >("operation");
        }
        init { this._rawData.Set("operation", value); }
    }

    /// <summary>
    /// The memory's path at the time of this write. `null` when redacted.
    /// </summary>
    public required string? Path
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("path");
        }
        init { this._rawData.Set("path", value); }
    }

    /// <summary>
    /// When the version was redacted, or `null` if it hasn't been.
    /// </summary>
    public required DateTimeOffset? RedactedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("redacted_at");
        }
        init { this._rawData.Set("redacted_at", value); }
    }

    /// <summary>
    /// The caller that redacted this version, or `null` if it has not been redacted.
    /// Never a session: no memory tool redacts.
    /// </summary>
    public required BetaManagedAgentsCallerIdentity? RedactedBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsCallerIdentity>("redacted_by");
        }
        init { this._rawData.Set("redacted_by", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Content;
        _ = this.ContentSha256;
        _ = this.ContentSizeBytes;
        _ = this.CreatedAt;
        this.CreatedBy.Validate();
        _ = this.MemoryID;
        _ = this.MemoryStoreID;
        this.Operation.Validate();
        _ = this.Path;
        _ = this.RedactedAt;
        this.RedactedBy?.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("memory_version")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockMemoryVersion()
    {
        this.Type = JsonSerializer.SerializeToElement("memory_version");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMemoryVersion(
        BetaManagedAgentsBedrockMemoryVersion betaManagedAgentsBedrockMemoryVersion
    )
        : base(betaManagedAgentsBedrockMemoryVersion) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockMemoryVersion(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("memory_version");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockMemoryVersion(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockMemoryVersionFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockMemoryVersion FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockMemoryVersionFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockMemoryVersion>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockMemoryVersion FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockMemoryVersion.FromRawUnchecked(rawData);
}
