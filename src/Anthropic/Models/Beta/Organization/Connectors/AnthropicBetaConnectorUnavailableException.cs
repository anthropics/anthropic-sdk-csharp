using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// The connector cannot be enabled for the organization, through this API or in claude.ai:
/// for example, the connector directory no longer lists it or does not offer it
/// to the organization. Deny the Connector Request so that the members waiting on
/// it are answered.
/// </summary>
public sealed class AnthropicBetaConnectorUnavailableException : AnthropicBadRequestException
{
    public AnthropicBetaConnectorUnavailableException(HttpRequestException? innerException = null)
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
    public new BetaConnectorUnavailableErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaConnectorUnavailableErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
