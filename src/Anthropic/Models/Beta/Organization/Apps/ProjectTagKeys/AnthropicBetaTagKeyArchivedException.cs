using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key is archived. Values cannot be added to it, and a project's value for
/// it can only be removed or sent back unchanged.
/// </summary>
public sealed class AnthropicBetaTagKeyArchivedException : AnthropicBadRequestException
{
    public AnthropicBetaTagKeyArchivedException(HttpRequestException? innerException = null)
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
    public new BetaTagKeyArchivedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaTagKeyArchivedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
