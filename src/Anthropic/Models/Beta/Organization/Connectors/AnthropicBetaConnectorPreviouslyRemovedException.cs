using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// The organization enabled this connector earlier and has since removed it, and
/// only an owner in claude.ai can enable it again, which approves the Connector Request.
/// </summary>
public sealed class AnthropicBetaConnectorPreviouslyRemovedException : AnthropicBadRequestException
{
    public AnthropicBetaConnectorPreviouslyRemovedException(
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
    public new BetaConnectorPreviouslyRemovedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaConnectorPreviouslyRemovedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
