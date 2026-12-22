using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// With `resumption` enabled, only a token can continue this response. Send the
/// token from the paused response. If it has no token, start a new turn or disable `resumption`.
/// </summary>
public sealed class AnthropicBetaResumptionTokenRequiredException : AnthropicBadRequestException
{
    public AnthropicBetaResumptionTokenRequiredException(
        HttpRequestException? innerException = null
    )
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
    public new BetaResumptionTokenRequiredErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaResumptionTokenRequiredErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
