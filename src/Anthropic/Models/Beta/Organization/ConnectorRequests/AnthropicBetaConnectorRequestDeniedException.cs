using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests;

/// <summary>
/// The Connector Request was denied and no member is waiting on it, so it cannot
/// be approved. Enable the connector in claude.ai's settings, or remove any Connector
/// Request Block and approve after a member asks again.
/// </summary>
public sealed class AnthropicBetaConnectorRequestDeniedException : AnthropicBadRequestException
{
    public AnthropicBetaConnectorRequestDeniedException(HttpRequestException? innerException = null)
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
    public new BetaConnectorRequestDeniedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaConnectorRequestDeniedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
