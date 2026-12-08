using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests;

/// <summary>
/// The Connector Request is already approved and no member is waiting on it, so
/// it cannot be denied. Set a Connector Request Block if members should not be able
/// to ask for the connector again.
/// </summary>
public sealed class AnthropicBetaConnectorRequestApprovedException : AnthropicBadRequestException
{
    public AnthropicBetaConnectorRequestApprovedException(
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
    public new BetaConnectorRequestApprovedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaConnectorRequestApprovedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
