using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// An added entry of `read_only_repositories` names a repository that the Bundle
/// grants write access to, and the request leaves `repositories` out.
/// </summary>
public sealed class AnthropicBetaRepositoryWritableException : AnthropicBadRequestException
{
    public AnthropicBetaRepositoryWritableException(HttpRequestException? innerException = null)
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
    public new BetaRepositoryWritableErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaRepositoryWritableErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
