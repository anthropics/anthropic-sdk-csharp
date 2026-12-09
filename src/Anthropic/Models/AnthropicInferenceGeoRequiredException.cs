using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// The request sets no `inference_geo`, and its workspace has no default inference
/// geo that the request can use. Set `inference_geo` on the request, or set the
/// workspace's default.
/// </summary>
public sealed class AnthropicInferenceGeoRequiredException : AnthropicBadRequestException
{
    public AnthropicInferenceGeoRequiredException(HttpRequestException? innerException = null)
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
    public new InferenceGeoRequiredErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<InferenceGeoRequiredErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
