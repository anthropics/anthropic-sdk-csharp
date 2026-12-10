using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// Other changes to the organization were in progress, so nothing was saved. Repeat
/// the request.
/// </summary>
public sealed class AnthropicBetaIPAllowlistBusyException : AnthropicConflictException
{
    public AnthropicBetaIPAllowlistBusyException(HttpRequestException? innerException = null)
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
    public new BetaIPAllowlistBusyErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaIPAllowlistBusyErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
