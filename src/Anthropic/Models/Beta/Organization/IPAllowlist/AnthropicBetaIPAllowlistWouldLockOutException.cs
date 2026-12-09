using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The list is enforced, and the new list leaves out the address the request came from.
/// </summary>
public sealed class AnthropicBetaIPAllowlistWouldLockOutException : AnthropicBadRequestException
{
    public AnthropicBetaIPAllowlistWouldLockOutException(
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
    public new BetaIPAllowlistWouldLockOutErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaIPAllowlistWouldLockOutErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
