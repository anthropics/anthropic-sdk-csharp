using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// Anthropic has turned off URL image and document sources, the `web_fetch` tool
/// and `mcp_servers` for the organization, so the request cannot use them.
/// </summary>
public sealed class AnthropicOrganizationUrlFetchDisabledException : AnthropicBadRequestException
{
    public AnthropicOrganizationUrlFetchDisabledException(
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
    public new OrganizationUrlFetchDisabledErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<OrganizationUrlFetchDisabledErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
