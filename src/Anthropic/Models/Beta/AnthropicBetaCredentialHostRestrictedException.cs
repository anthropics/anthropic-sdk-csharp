using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The organization has a network rule that blocks requests to a host in the request
/// or requires approval for them.
/// </summary>
public sealed class AnthropicBetaCredentialHostRestrictedException : AnthropicBadRequestException
{
    public AnthropicBetaCredentialHostRestrictedException(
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
    public new BetaCredentialHostRestrictedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaCredentialHostRestrictedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
