using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

/// <summary>
/// The connector was enabled and the Connector Request approved, but its Connector
/// Request Block could not be removed. Repeat the request, or delete the block, to finish.
/// </summary>
public sealed class AnthropicBetaBlockNotRemovedException : AnthropicServiceUnavailableException
{
    public AnthropicBetaBlockNotRemovedException(HttpRequestException? innerException = null)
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
    public new BetaBlockNotRemovedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaBlockNotRemovedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
