using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The list has changed since `ip_ranges_version` was read, so nothing was saved.
/// Read the list again.
/// </summary>
public sealed class AnthropicBetaIPAllowlistVersionMismatchException : AnthropicConflictException
{
    public AnthropicBetaIPAllowlistVersionMismatchException(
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
    public new BetaIPAllowlistVersionMismatchErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaIPAllowlistVersionMismatchErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
