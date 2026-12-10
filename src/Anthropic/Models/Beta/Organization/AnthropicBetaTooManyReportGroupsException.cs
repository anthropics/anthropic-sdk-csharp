using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization;

/// <summary>
/// A day in the report has usage in more groups than the report can return. The
/// error message names the endpoint to use instead.
/// </summary>
public sealed class AnthropicBetaTooManyReportGroupsException : AnthropicBadRequestException
{
    public AnthropicBetaTooManyReportGroupsException(HttpRequestException? innerException = null)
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
    public new BetaTooManyReportGroupsErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaTooManyReportGroupsErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
