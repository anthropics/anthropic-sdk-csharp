using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles.EligibilityLists;

/// <summary>
/// No version of an eligibility list that the organization can read has this ID.
/// </summary>
public sealed class AnthropicBetaEligibilityListNotFoundException : AnthropicNotFoundException
{
    public AnthropicBetaEligibilityListNotFoundException(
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
    public new BetaEligibilityListNotFoundErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaEligibilityListNotFoundErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
