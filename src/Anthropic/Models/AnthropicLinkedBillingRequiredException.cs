using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// The organization can only send requests that are billed to a customer through
/// Linked billing. This request doesn't bill a user profile, or it bills one that's
/// linked to the organization itself. Set `billing_policy.bill_to` to `"user_profile"`
/// and name the customer's user profile in the `anthropic-user-profile-id` header.
/// </summary>
public sealed class AnthropicLinkedBillingRequiredException : AnthropicForbiddenException
{
    public AnthropicLinkedBillingRequiredException(HttpRequestException? innerException = null)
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
    public new LinkedBillingRequiredErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<LinkedBillingRequiredErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
