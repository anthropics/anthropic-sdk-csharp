using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The update lets the credential match a request that it did not match before,
/// or changes a setting in `auth`, and leaves the secret out.
/// </summary>
public sealed class AnthropicBetaCredentialAuthRequiredException : AnthropicBadRequestException
{
    public AnthropicBetaCredentialAuthRequiredException(HttpRequestException? innerException = null)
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
    public new BetaCredentialAuthRequiredErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaCredentialAuthRequiredErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
