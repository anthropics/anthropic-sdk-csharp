using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// One S3 object to copy into the session's sandbox. It is copied when the sandbox
/// first starts, and again at a later start only if the copy is gone. To keep a
/// changed file, have the agent save it in an `s3_mount` folder mounted `read_write`.
/// An object can be up to 100 MB, and the objects of one session up to 250 MB in
/// all, where 1 MB is 1,000,000 bytes. S3 folders and files must be turned on for
/// your account (ask your AWS contact), or the create-session request fails with
/// a 400 error. The session's `environment_id` must name an AgentCore Runtime on
/// platform version V2, or an endpoint of one, and that runtime's image must be
/// able to mount S3 folders (the Claude Managed Agents for Amazon Bedrock guide shows
/// how to build one). Otherwise the create-session request fails with a 400 error,
/// or every start of the sandbox fails with `s3_copy_error`. The session's agent
/// must have the `read` tool enabled. The runtime's execution role must be able
/// to read the object. That role is not the one in `execution_identity`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsS3ObjectResourceParams,
        BetaManagedAgentsS3ObjectResourceParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsS3ObjectResourceParams : JsonModel
{
    /// <summary>
    /// Full path of the copied file, its name included: a path under `/mnt/` of
    /// letters, digits, `.`, `_`, `-` and `/`, with no empty, "." or ".." segment
    /// and no trailing `/`. Up to 1024 characters, and up to 255 characters in each
    /// segment. A segment is the text between two `/`, or the text after the last
    /// `/`. Not `/mnt/workspace` itself; a path under it is accepted. The copy fails
    /// with `s3_copy_error` if the session's tools cannot write there, so use a path
    /// they can write to, such as one under `/mnt/workspace`. It fails with `mount_path_conflict_error`
    /// if the path is on storage shared between sessions.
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
    /// The S3 object, as `s3://bucket/name` or `s3://bucket/folder/name`, with no
    /// trailing `/`. Up to 1024 bytes in total, with any `{session_id}` filled in,
    /// and up to 255 bytes in each name after the bucket. The bucket must be a general
    /// purpose bucket. Use the bucket's name, not an access point alias.
    ///
    /// <para>Each folder name must begin with an ASCII letter or digit and hold only
    /// ASCII letters, digits, `.`, `_` and `-`.</para>
    ///
    /// <para>The object's own name can hold spaces and letters of any script, as
    /// in `Q3 report.xlsx`. It cannot hold a control character, a double quote, a
    /// backtick, a backslash, braces, square or angle brackets, or any of `#`, `$`,
    /// `%`, `*`, `?`, `^`, `|` and `~`. It cannot begin with `-`, begin or end with
    /// a space, or be `.` or `..`. Some invisible or unassigned characters also
    /// fail with a 400 error. Write the name as S3 stores it: a space stays a space,
    /// not `%20`.</para>
    ///
    /// <para>If the service does not support spaces or other such characters in
    /// the object's name, the request fails with a 400 error, and a retry does not
    /// help. Copy the object to a name that begins with an ASCII letter or digit
    /// and holds only ASCII letters, digits, `.`, `_` and `-`, and send that name.</para>
    ///
    /// <para>Any name after the bucket can be exactly the template variable `{session_id}`,
    /// with no other text in that name. Send those characters as written: the service
    /// replaces them with the session's ID when the session is created.</para>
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
    /// What the file holds. Given to the model as context. Up to 1024 characters.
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
    /// How the agent should use the file. Given to the model as context. Up to 4096 characters.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.MountPath;
        _ = this.Region;
        _ = this.S3Uri;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("s3_object")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Description;
        _ = this.Instructions;
    }

    public BetaManagedAgentsS3ObjectResourceParams()
    {
        this.Type = JsonSerializer.SerializeToElement("s3_object");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsS3ObjectResourceParams(
        BetaManagedAgentsS3ObjectResourceParams betaManagedAgentsS3ObjectResourceParams
    )
        : base(betaManagedAgentsS3ObjectResourceParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsS3ObjectResourceParams(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("s3_object");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsS3ObjectResourceParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsS3ObjectResourceParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsS3ObjectResourceParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsS3ObjectResourceParamsFromRaw
    : IFromRawJson<BetaManagedAgentsS3ObjectResourceParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsS3ObjectResourceParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsS3ObjectResourceParams.FromRawUnchecked(rawData);
}
