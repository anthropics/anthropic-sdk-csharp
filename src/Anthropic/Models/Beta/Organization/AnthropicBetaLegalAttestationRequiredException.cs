using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization;

/// <summary>
/// The organization must accept legal terms each time it enables a connector, which
/// only a signed-in owner can do, so the connector cannot be enabled through this
/// API. An owner who enables it in claude.ai approves the Connector Request.
/// </summary>
public sealed class AnthropicBetaLegalAttestationRequiredException : AnthropicBadRequestException
{
    public AnthropicBetaLegalAttestationRequiredException(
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
    public new BetaLegalAttestationRequiredErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaLegalAttestationRequiredErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
