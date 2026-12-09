using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// Remote sessions are not enabled for the organization.
/// </summary>
public sealed class AnthropicBetaRemoteSessionsNotEnabledException : AnthropicForbiddenException
{
    public AnthropicBetaRemoteSessionsNotEnabledException(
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
    public new BetaRemoteSessionsNotEnabledErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaRemoteSessionsNotEnabledErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
