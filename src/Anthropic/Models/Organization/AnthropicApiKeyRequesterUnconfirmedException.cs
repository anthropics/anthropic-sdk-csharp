using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization;

/// <summary>
/// The API could not confirm that this request came from your organization, so it
/// refused a change to an API key. If you were updating an API key, the key did not
/// change. If you were archiving a service account, it is archived, but some of
/// its API keys are not. If you were removing a user, they are still a member, but
/// they may be signed out and some of their API keys may be turned off. It is safe
/// to send the same request again. If the error continues, contact Anthropic support
/// and give them the `request_id` from this response.
/// </summary>
public sealed class AnthropicApiKeyRequesterUnconfirmedException : AnthropicForbiddenException
{
    public AnthropicApiKeyRequesterUnconfirmedException(HttpRequestException? innerException = null)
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
    public new ApiKeyRequesterUnconfirmedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<ApiKeyRequesterUnconfirmedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
