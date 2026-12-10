using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// Enabling the connector needs input that only claude.ai's settings can take, so
/// it cannot be enabled through this API. An owner who enables it in claude.ai approves
/// the Connector Request.
/// </summary>
public sealed class AnthropicBetaConnectorRequiresSetupException : AnthropicBadRequestException
{
    public AnthropicBetaConnectorRequiresSetupException(HttpRequestException? innerException = null)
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
    public new BetaConnectorRequiresSetupErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaConnectorRequiresSetupErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
