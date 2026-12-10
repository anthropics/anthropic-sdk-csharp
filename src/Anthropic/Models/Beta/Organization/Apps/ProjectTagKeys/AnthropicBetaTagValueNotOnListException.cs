using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key accepts only its active listed values, or the value the project already
/// has. Add the value to the list first; an archived value must be made active again
/// in claude.ai's settings.
/// </summary>
public sealed class AnthropicBetaTagValueNotOnListException : AnthropicBadRequestException
{
    public AnthropicBetaTagValueNotOnListException(HttpRequestException? innerException = null)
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
    public new BetaTagValueNotOnListErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaTagValueNotOnListErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
