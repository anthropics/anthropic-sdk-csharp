using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key accepts any value, so this API does not list its values or add values
/// to it. An owner can switch it to a list in claude.ai's settings.
/// </summary>
public sealed class AnthropicBetaTagKeyNotListException : AnthropicBadRequestException
{
    public AnthropicBetaTagKeyNotListException(HttpRequestException? innerException = null)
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
    public new BetaTagKeyNotListErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaTagKeyNotListErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
