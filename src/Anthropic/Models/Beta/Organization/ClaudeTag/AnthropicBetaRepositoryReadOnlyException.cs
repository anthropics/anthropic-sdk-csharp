using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// An added entry of `repositories` would raise read-only access that the Bundle
/// grants, and the request leaves `read_only_repositories` out.
/// </summary>
public sealed class AnthropicBetaRepositoryReadOnlyException : AnthropicBadRequestException
{
    public AnthropicBetaRepositoryReadOnlyException(HttpRequestException? innerException = null)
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
    public new BetaRepositoryReadOnlyErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaRepositoryReadOnlyErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
