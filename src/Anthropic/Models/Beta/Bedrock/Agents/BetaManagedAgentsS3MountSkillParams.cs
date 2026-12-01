using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// An S3 folder that contains skills. It is mounted read-only at `mount_path` each
/// time the session's sandbox starts. S3 folders and files must be turned on for
/// your account (ask your AWS contact), or any request that names this entry fails
/// with a 400 error. The session's `environment_id` must name an AgentCore Runtime
/// on platform version V2, or an endpoint of one, and that runtime's image must be
/// able to mount S3 folders (the Claude Managed Agents for Amazon Bedrock guide shows
/// how to build one). Otherwise the create-session request fails with a 400 error,
/// or every start of the sandbox fails with `s3_mount_error`. The session's agent
/// must have the `read` tool enabled. The runtime's execution role must be able
/// to list and read the folder. That role is not the one in `execution_identity`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsS3MountSkillParams,
        BetaManagedAgentsS3MountSkillParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsS3MountSkillParams : JsonModel
{
    /// <summary>
    /// Where the folder is mounted in the sandbox: a path under `/mnt/` of letters,
    /// digits, `.`, `_`, `-` and `/`, with no empty, "." or ".." segment and no trailing
    /// `/`. Up to 1024 characters, and up to 255 characters in each segment. A segment
    /// is the text between two `/`, or the text after the last `/`. Not `/mnt/workspace`,
    /// `/mnt/memory`, or anything under either.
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
    /// AWS Region of the bucket, such as `us-east-1`.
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
    /// The S3 folder, as `s3://bucket/folder/` with one or more folder names. Up
    /// to 1024 characters, with any `{session_id}` filled in. The bucket must be
    /// a general purpose bucket. Use the bucket's name, not an access point alias.
    /// A folder name can be the template variable `{session_id}`. Send those characters
    /// as written: the service replaces them with each session's own ID when that
    /// session is created.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.MountPath;
        _ = this.Region;
        _ = this.S3Uri;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("s3_mount")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsS3MountSkillParams()
    {
        this.Type = JsonSerializer.SerializeToElement("s3_mount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsS3MountSkillParams(
        BetaManagedAgentsS3MountSkillParams betaManagedAgentsS3MountSkillParams
    )
        : base(betaManagedAgentsS3MountSkillParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsS3MountSkillParams(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("s3_mount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsS3MountSkillParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsS3MountSkillParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsS3MountSkillParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsS3MountSkillParamsFromRaw : IFromRawJson<BetaManagedAgentsS3MountSkillParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsS3MountSkillParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsS3MountSkillParams.FromRawUnchecked(rawData);
}
