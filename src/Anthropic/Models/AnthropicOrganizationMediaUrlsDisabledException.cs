using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// An admin of the organization has turned off URL sources in the Console, so the
/// request cannot give an image or document by URL.
/// </summary>
public sealed class AnthropicOrganizationMediaUrlsDisabledException : AnthropicBadRequestException
{
    public AnthropicOrganizationMediaUrlsDisabledException(
        HttpRequestException? innerException = null
    )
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
    public new OrganizationMediaUrlsDisabledErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<OrganizationMediaUrlsDisabledErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
