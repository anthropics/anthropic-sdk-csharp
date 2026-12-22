using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// Bundle Credentials are not enabled for the organization. An organization owner
/// can delete the credential in claude.ai.
/// </summary>
public sealed class AnthropicBetaClaudeTagCredentialsNotEnabledException
    : AnthropicForbiddenException
{
    public AnthropicBetaClaudeTagCredentialsNotEnabledException(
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
    public new BetaClaudeTagCredentialsNotEnabledErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaClaudeTagCredentialsNotEnabledErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
