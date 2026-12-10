using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key already has the maximum number of active values on its list. Archive
/// values in claude.ai's settings first.
/// </summary>
public sealed class AnthropicBetaTooManyListedTagValuesException : AnthropicBadRequestException
{
    public AnthropicBetaTooManyListedTagValuesException(HttpRequestException? innerException = null)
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
    public new BetaTooManyListedTagValuesErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaTooManyListedTagValuesErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
