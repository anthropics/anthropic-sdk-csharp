using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// `allowed_hosts` covers a host that a read-only credential of the Bundle also covers.
/// </summary>
public sealed class AnthropicBetaCredentialHostInUseException : AnthropicConflictException
{
    public AnthropicBetaCredentialHostInUseException(HttpRequestException? innerException = null)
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
    public new BetaCredentialHostInUseErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaCredentialHostInUseErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
