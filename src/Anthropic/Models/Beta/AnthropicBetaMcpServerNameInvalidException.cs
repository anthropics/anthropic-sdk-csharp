using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The model does not accept the name of an MCP server that the request names, in
/// `mcp_servers` or in an `mcp_tool_use` block. Rename the server everywhere the
/// request names it, then retry.
/// </summary>
public sealed class AnthropicBetaMcpServerNameInvalidException : AnthropicBadRequestException
{
    public AnthropicBetaMcpServerNameInvalidException(HttpRequestException? innerException = null)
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
    public new BetaMcpServerNameInvalidErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaMcpServerNameInvalidErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
