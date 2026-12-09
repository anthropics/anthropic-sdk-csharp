using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Messages;

/// <summary>
/// The content of one or more images or documents in the request is corrupt, is not
/// the kind of file that the block takes, or cannot be rendered. Replace or remove
/// each block in `paths`, then retry. Token counting stops at the first PDF that
/// fails, and then lists only that block.
/// </summary>
public sealed class AnthropicMediaProcessingFailedException : AnthropicBadRequestException
{
    public AnthropicMediaProcessingFailedException(HttpRequestException? innerException = null)
        : base(innerException) { }

    /// <summary>
    /// <c>error.details.error_code</c> of <see cref="AnthropicServiceException.Body"/>.
    /// </summary>
    public new string ErrorCode
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<string>(
                this.ErrorDetailsJson,
                "error_code"
            );
        }
    }

    /// <summary>
    /// <c>error.details</c> of <see cref="AnthropicServiceException.Body"/>.
    /// </summary>
    public new MediaProcessingFailedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<MediaProcessingFailedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
