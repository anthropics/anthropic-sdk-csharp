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
/// An S3 folder to mount into the session's sandbox. It is mounted each time the
/// sandbox starts. S3 folders and files must be turned on for your account (ask your
/// AWS contact), or the create-session request fails with a 400 error. The session's
/// `environment_id` must name an AgentCore Runtime on platform version V2, or an
/// endpoint of one, and that runtime's image must be able to mount S3 folders (the
/// Claude Managed Agents for Amazon Bedrock guide shows how to build one). Otherwise
/// the create-session request fails with a 400 error, or every start of the sandbox
/// fails with `s3_mount_error`. The session's agent must have the `read` tool enabled.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsS3MountResourceParams,
        BetaManagedAgentsS3MountResourceParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsS3MountResourceParams : JsonModel
{
    /// <summary>
    /// The mode the folder is mounted in each time the sandbox starts. Required,
    /// so no folder starts writable unless you ask for it. In a `read_write` folder
    /// a tool can create, replace and delete files, but cannot append to or rename
    /// them. A save that appends, renames or changes a file in place fails and can
    /// leave the file empty, so a tool should build the file elsewhere and copy
    /// it in.
    ///
    /// <para>This is only the starting mode. Code in the sandbox may be able to
    /// mount the folder again in the other mode, and can call S3 directly as the
    /// execution role of the sandbox that `environment_id` names. That role is not
    /// the one in `execution_identity`. To keep a folder read-only, give the sandbox's
    /// execution role no write access to it.</para>
    ///
    /// <para>In either mode, the sandbox's execution role must be able to list and
    /// read the folder. A folder that it can write but not read can mount while
    /// it is empty, and then fail at every start with `s3_access_denied_error` once
    /// it holds a file.</para>
    /// </summary>
    public required ApiEnum<string, BetaManagedAgentsS3MountResourceParamsMountAs> MountAs
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, BetaManagedAgentsS3MountResourceParamsMountAs>
            >("mount_as");
        }
        init { this._rawData.Set("mount_as", value); }
    }

    /// <summary>
    /// Where the folder is mounted in the sandbox: a path under `/mnt/` of letters,
    /// digits, `.`, `_`, `-` and `/`, with no empty, "." or ".." segment and no trailing
    /// `/`. Up to 1024 characters, and up to 255 characters in each segment. A segment
    /// is the text between two `/`, or the text after the last `/`. Not `/mnt/workspace`
    /// or anything under it.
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
    /// as written: the service replaces them with the session's ID when the session
    /// is created.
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
    /// What the folder holds. Given to the model as context. Up to 1024 characters.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// How the agent should use the folder. Given to the model as context. Up to
    /// 4096 characters.
    /// </summary>
    public string? Instructions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("instructions");
        }
        init { this._rawData.Set("instructions", value); }
    }

    /// <summary>
    /// Whether the agent writes finished work here. If true, the model is told to
    /// put finished work there. Defaults to false, which null also selects. Needs
    /// `mount_as` to be `read_write`.
    /// </summary>
    public bool? IsOutput
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("is_output");
        }
        init { this._rawData.Set("is_output", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.MountAs.Validate();
        _ = this.MountPath;
        _ = this.Region;
        _ = this.S3Uri;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("s3_mount")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Description;
        _ = this.Instructions;
        _ = this.IsOutput;
    }

    public BetaManagedAgentsS3MountResourceParams()
    {
        this.Type = JsonSerializer.SerializeToElement("s3_mount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsS3MountResourceParams(
        BetaManagedAgentsS3MountResourceParams betaManagedAgentsS3MountResourceParams
    )
        : base(betaManagedAgentsS3MountResourceParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsS3MountResourceParams(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("s3_mount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsS3MountResourceParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsS3MountResourceParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsS3MountResourceParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsS3MountResourceParamsFromRaw
    : IFromRawJson<BetaManagedAgentsS3MountResourceParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsS3MountResourceParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsS3MountResourceParams.FromRawUnchecked(rawData);
}

/// <summary>
/// The mode the folder is mounted in each time the sandbox starts. Required, so
/// no folder starts writable unless you ask for it. In a `read_write` folder a tool
/// can create, replace and delete files, but cannot append to or rename them. A save
/// that appends, renames or changes a file in place fails and can leave the file
/// empty, so a tool should build the file elsewhere and copy it in.
///
/// <para>This is only the starting mode. Code in the sandbox may be able to mount
/// the folder again in the other mode, and can call S3 directly as the execution
/// role of the sandbox that `environment_id` names. That role is not the one in
/// `execution_identity`. To keep a folder read-only, give the sandbox's execution
/// role no write access to it.</para>
///
/// <para>In either mode, the sandbox's execution role must be able to list and read
/// the folder. A folder that it can write but not read can mount while it is empty,
/// and then fail at every start with `s3_access_denied_error` once it holds a file.</para>
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsS3MountResourceParamsMountAsConverter))]
public enum BetaManagedAgentsS3MountResourceParamsMountAs
{
    ReadWrite = 1111148852,
    ReadOnly = 1290307723,
}

sealed class BetaManagedAgentsS3MountResourceParamsMountAsConverter
    : JsonConverter<BetaManagedAgentsS3MountResourceParamsMountAs>
{
    public override BetaManagedAgentsS3MountResourceParamsMountAs Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "read_write" => BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite,
            "read_only" => BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
            _ => (BetaManagedAgentsS3MountResourceParamsMountAs)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsS3MountResourceParamsMountAs value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite => "read_write",
                BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly => "read_only",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
