using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Messages;

/// <summary>
/// One or more images or documents in the request could not be downloaded from their
/// URLs, and trying again is not expected to help. Fix the URL of each block in `paths`,
/// send its content another way, or remove it, then retry.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        MediaDownloadFailedErrorDetails,
        MediaDownloadFailedErrorDetailsFromRaw
    >)
)]
public sealed record class MediaDownloadFailedErrorDetails : JsonModel
{
    public JsonElement ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("error_code");
        }
        init { this._rawData.Set("error_code", value); }
    }

    /// <summary>
    /// The position of every image or document block you sent that failed with this
    /// code, in the order you sent them, nested blocks included, such as `messages.0.content.1`,
    /// or `messages.0.content.1.content.0` for a block in a `tool_result` block.
    /// </summary>
    public required IReadOnlyList<string> Paths
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("paths");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "paths",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("media_download_failed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Paths;
    }

    public MediaDownloadFailedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("media_download_failed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MediaDownloadFailedErrorDetails(
        MediaDownloadFailedErrorDetails mediaDownloadFailedErrorDetails
    )
        : base(mediaDownloadFailedErrorDetails) { }
#pragma warning restore CS8618

    public MediaDownloadFailedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("media_download_failed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MediaDownloadFailedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MediaDownloadFailedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static MediaDownloadFailedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public MediaDownloadFailedErrorDetails(IReadOnlyList<string> paths)
        : this()
    {
        this.Paths = paths;
    }
}

class MediaDownloadFailedErrorDetailsFromRaw : IFromRawJson<MediaDownloadFailedErrorDetails>
{
    /// <inheritdoc/>
    public MediaDownloadFailedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MediaDownloadFailedErrorDetails.FromRawUnchecked(rawData);
}
