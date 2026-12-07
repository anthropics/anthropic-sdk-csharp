using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles.EligibilityLists;

/// <summary>
/// The version's file has been retired. List the versions again and download the newest.
/// </summary>
public sealed class AnthropicBetaEligibilityListFileRetiredException : AnthropicNotFoundException
{
    public AnthropicBetaEligibilityListFileRetiredException(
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
    public new BetaEligibilityListFileRetiredErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaEligibilityListFileRetiredErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
