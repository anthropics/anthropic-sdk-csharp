using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// `resumption.token` is malformed or was not issued by Anthropic. Send the token
/// from the paused response, unchanged.
/// </summary>
public sealed class AnthropicBetaResumptionTokenInvalidException : AnthropicBadRequestException
{
    public AnthropicBetaResumptionTokenInvalidException(HttpRequestException? innerException = null)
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
    public new BetaResumptionTokenInvalidErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaResumptionTokenInvalidErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
