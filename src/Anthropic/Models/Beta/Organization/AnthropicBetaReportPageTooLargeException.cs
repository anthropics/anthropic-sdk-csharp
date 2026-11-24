using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization;

/// <summary>
/// The requested page of the report has more usage than one page can hold. Send a
/// lower `limit` and page through the rest.
/// </summary>
public sealed class AnthropicBetaReportPageTooLargeException : AnthropicBadRequestException
{
    public AnthropicBetaReportPageTooLargeException(HttpRequestException? innerException = null)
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
    public new BetaReportPageTooLargeErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaReportPageTooLargeErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
