using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// An admin of the organization has turned off MCP servers in the Console, so the
/// request cannot use `mcp_servers`.
/// </summary>
public sealed class AnthropicBetaOrganizationMcpServersDisabledException
    : AnthropicBadRequestException
{
    public AnthropicBetaOrganizationMcpServersDisabledException(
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
    public new BetaOrganizationMcpServersDisabledErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaOrganizationMcpServersDisabledErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
