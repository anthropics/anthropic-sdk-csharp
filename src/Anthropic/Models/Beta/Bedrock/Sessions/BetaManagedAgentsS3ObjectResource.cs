using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// One S3 object copied into the session's sandbox.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsS3ObjectResource,
        BetaManagedAgentsS3ObjectResourceFromRaw
    >)
)]
public sealed record class BetaManagedAgentsS3ObjectResource : JsonModel
{
    /// <summary>
    /// Unique identifier of the resource.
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
    /// When the resource was created.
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
    /// What the file holds. Null if unset.
    /// </summary>
    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// How the agent should use the file. Null if unset.
    /// </summary>
    public required string? Instructions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("instructions");
        }
        init { this._rawData.Set("instructions", value); }
    }

    /// <summary>
    /// Full path of the copied file in the sandbox.
    /// </summary>
    public required string MountPath
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("mount_path");
        }
        init { this._rawData.Set("mount_path", value); }
    }

    /// <summary>
    /// AWS Region of the bucket.
    /// </summary>
    public required string Region
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("region");
        }
        init { this._rawData.Set("region", value); }
    }

    /// <summary>
    /// The S3 object, with `{session_id}` filled in.
    /// </summary>
    public required string S3Uri
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("s3_uri");
        }
        init { this._rawData.Set("s3_uri", value); }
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

    /// <summary>
    /// When the resource was last updated.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.Description;
        _ = this.Instructions;
        _ = this.MountPath;
        _ = this.Region;
        _ = this.S3Uri;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("s3_object")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
    }

    public BetaManagedAgentsS3ObjectResource()
    {
        this.Type = JsonSerializer.SerializeToElement("s3_object");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsS3ObjectResource(
        BetaManagedAgentsS3ObjectResource betaManagedAgentsS3ObjectResource
    )
        : base(betaManagedAgentsS3ObjectResource) { }
#pragma warning restore CS8618

    public BetaManagedAgentsS3ObjectResource(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("s3_object");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsS3ObjectResource(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsS3ObjectResourceFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsS3ObjectResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsS3ObjectResourceFromRaw : IFromRawJson<BetaManagedAgentsS3ObjectResource>
{
    /// <inheritdoc/>
    public BetaManagedAgentsS3ObjectResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsS3ObjectResource.FromRawUnchecked(rawData);
}
