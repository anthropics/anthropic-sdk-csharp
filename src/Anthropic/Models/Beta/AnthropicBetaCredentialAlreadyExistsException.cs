using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// Another credential of the Bundle has the same `allowed_hosts` and `path_prefixes`.
/// </summary>
public sealed class AnthropicBetaCredentialAlreadyExistsException : AnthropicConflictException
{
    public AnthropicBetaCredentialAlreadyExistsException(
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
    public new BetaCredentialAlreadyExistsErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaCredentialAlreadyExistsErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
