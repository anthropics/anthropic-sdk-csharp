using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The request adds and removes more ranges than one request can. Make the change
/// over several requests.
/// </summary>
public sealed class AnthropicBetaIPAllowlistTooManyChangesException : AnthropicBadRequestException
{
    public AnthropicBetaIPAllowlistTooManyChangesException(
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
    public new BetaIPAllowlistTooManyChangesErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaIPAllowlistTooManyChangesErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
