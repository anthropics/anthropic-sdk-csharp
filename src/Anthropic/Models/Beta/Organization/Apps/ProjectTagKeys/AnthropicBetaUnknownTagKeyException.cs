using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// A key in `tags` does not exactly match the name of one of the organization's tag
/// keys (case-sensitive).
/// </summary>
public sealed class AnthropicBetaUnknownTagKeyException : AnthropicBadRequestException
{
    public AnthropicBetaUnknownTagKeyException(HttpRequestException? innerException = null)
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
    public new BetaUnknownTagKeyErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaUnknownTagKeyErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
