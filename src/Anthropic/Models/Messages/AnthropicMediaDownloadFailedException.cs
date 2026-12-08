using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Messages;

/// <summary>
/// One or more images or documents in the request could not be downloaded from their
/// URLs, and trying again is not expected to help. Fix the URL of each block in `paths`,
/// send its content another way, or remove it, then retry.
/// </summary>
public sealed class AnthropicMediaDownloadFailedException : AnthropicBadRequestException
{
    public AnthropicMediaDownloadFailedException(HttpRequestException? innerException = null)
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
    public new MediaDownloadFailedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<MediaDownloadFailedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
