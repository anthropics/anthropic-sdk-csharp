using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key accepts any value except the archived values on its list, and this
/// is one of them, so only a project that already has it can keep it. Use another value.
/// </summary>
public sealed class AnthropicBetaTagValueArchivedException : AnthropicBadRequestException
{
    public AnthropicBetaTagValueArchivedException(HttpRequestException? innerException = null)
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
    public new BetaTagValueArchivedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaTagValueArchivedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
