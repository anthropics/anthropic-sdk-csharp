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
/// The content of one or more images or documents in the request is corrupt, is not
/// the kind of file that the block takes, or cannot be rendered. Replace or remove
/// each block in `paths`, then retry. Token counting stops at the first PDF that
/// fails, and then lists only that block.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        MediaProcessingFailedErrorDetails,
        MediaProcessingFailedErrorDetailsFromRaw
    >)
)]
public sealed record class MediaProcessingFailedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("media_processing_failed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Paths;
    }

    public MediaProcessingFailedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("media_processing_failed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MediaProcessingFailedErrorDetails(
        MediaProcessingFailedErrorDetails mediaProcessingFailedErrorDetails
    )
        : base(mediaProcessingFailedErrorDetails) { }
#pragma warning restore CS8618

    public MediaProcessingFailedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("media_processing_failed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MediaProcessingFailedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MediaProcessingFailedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static MediaProcessingFailedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public MediaProcessingFailedErrorDetails(IReadOnlyList<string> paths)
        : this()
    {
        this.Paths = paths;
    }
}

class MediaProcessingFailedErrorDetailsFromRaw : IFromRawJson<MediaProcessingFailedErrorDetails>
{
    /// <inheritdoc/>
    public MediaProcessingFailedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MediaProcessingFailedErrorDetails.FromRawUnchecked(rawData);
}
