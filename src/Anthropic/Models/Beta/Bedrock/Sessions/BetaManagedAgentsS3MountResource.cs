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
/// An S3 folder mounted into the session's sandbox.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsS3MountResource,
        BetaManagedAgentsS3MountResourceFromRaw
    >)
)]
public sealed record class BetaManagedAgentsS3MountResource : JsonModel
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
    /// What the folder holds. Null if unset.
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
    /// How the agent should use the folder. Null if unset.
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
    /// Whether the agent writes finished work here.
    /// </summary>
    public required bool IsOutput
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_output");
        }
        init { this._rawData.Set("is_output", value); }
    }

    /// <summary>
    /// The mode the folder is mounted in each time the sandbox starts, as set when
    /// the session was created. It does not report the folder's current mode.
    /// </summary>
    public required ApiEnum<string, MountAs> MountAs
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, MountAs>>("mount_as");
        }
        init { this._rawData.Set("mount_as", value); }
    }

    /// <summary>
    /// Where the folder is mounted in the sandbox.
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
    /// The S3 folder, with `{session_id}` filled in and exactly one trailing `/`.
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
        _ = this.IsOutput;
        this.MountAs.Validate();
        _ = this.MountPath;
        _ = this.Region;
        _ = this.S3Uri;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("s3_mount")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
    }

    public BetaManagedAgentsS3MountResource()
    {
        this.Type = JsonSerializer.SerializeToElement("s3_mount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsS3MountResource(
        BetaManagedAgentsS3MountResource betaManagedAgentsS3MountResource
    )
        : base(betaManagedAgentsS3MountResource) { }
#pragma warning restore CS8618

    public BetaManagedAgentsS3MountResource(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("s3_mount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsS3MountResource(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsS3MountResourceFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsS3MountResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsS3MountResourceFromRaw : IFromRawJson<BetaManagedAgentsS3MountResource>
{
    /// <inheritdoc/>
    public BetaManagedAgentsS3MountResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsS3MountResource.FromRawUnchecked(rawData);
}

/// <summary>
/// The mode the folder is mounted in each time the sandbox starts, as set when the
/// session was created. It does not report the folder's current mode.
/// </summary>
[JsonConverter(typeof(MountAsConverter))]
public enum MountAs
{
    ReadWrite = 1111148852,
    ReadOnly = 1290307723,
}

sealed class MountAsConverter : JsonConverter<MountAs>
{
    public override MountAs Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "read_write" => MountAs.ReadWrite,
            "read_only" => MountAs.ReadOnly,
            _ => (MountAs)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, MountAs value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MountAs.ReadWrite => "read_write",
                MountAs.ReadOnly => "read_only",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
