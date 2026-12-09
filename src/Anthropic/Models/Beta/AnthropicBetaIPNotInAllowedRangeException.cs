using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The organization's IP allowlist is enforced, and the request came from an address
/// outside it or from an unknown address.
/// </summary>
public sealed class AnthropicBetaIPNotInAllowedRangeException : AnthropicForbiddenException
{
    public AnthropicBetaIPNotInAllowedRangeException(HttpRequestException? innerException = null)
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
    public new BetaIPNotInAllowedRangeErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaIPNotInAllowedRangeErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
