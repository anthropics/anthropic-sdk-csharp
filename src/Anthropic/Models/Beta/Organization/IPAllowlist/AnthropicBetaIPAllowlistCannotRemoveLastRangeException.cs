using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The list cannot be empty while it is enforced. Add a range, or turn enforcement
/// off first.
/// </summary>
public sealed class AnthropicBetaIPAllowlistCannotRemoveLastRangeException
    : AnthropicBadRequestException
{
    public AnthropicBetaIPAllowlistCannotRemoveLastRangeException(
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
    public new BetaIPAllowlistCannotRemoveLastRangeErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaIPAllowlistCannotRemoveLastRangeErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
