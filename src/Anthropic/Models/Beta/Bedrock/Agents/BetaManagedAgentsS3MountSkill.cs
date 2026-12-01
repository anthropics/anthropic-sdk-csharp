using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// An S3 folder that contains skills, as returned in API responses.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaManagedAgentsS3MountSkill, BetaManagedAgentsS3MountSkillFromRaw>)
)]
public sealed record class BetaManagedAgentsS3MountSkill : JsonModel
{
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
    /// The S3 folder, with exactly one trailing `/`. `{session_id}` is returned as written.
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

    public BetaManagedAgentsS3MountSkill()
    {
        this.Type = JsonSerializer.SerializeToElement("s3_mount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsS3MountSkill(
        BetaManagedAgentsS3MountSkill betaManagedAgentsS3MountSkill
    )
        : base(betaManagedAgentsS3MountSkill) { }
#pragma warning restore CS8618

    public BetaManagedAgentsS3MountSkill(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("s3_mount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsS3MountSkill(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsS3MountSkillFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsS3MountSkill FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsS3MountSkillFromRaw : IFromRawJson<BetaManagedAgentsS3MountSkill>
{
    /// <inheritdoc/>
    public BetaManagedAgentsS3MountSkill FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsS3MountSkill.FromRawUnchecked(rawData);
}
