using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests;

/// <summary>
/// There are more connector requests than this endpoint can read in one call, and
/// retrying will not help. The message says which filter, if any, narrows the call.
/// </summary>
public sealed class AnthropicBetaTooManyConnectorRequestsException : AnthropicBadRequestException
{
    public AnthropicBetaTooManyConnectorRequestsException(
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
    public new BetaTooManyConnectorRequestsErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaTooManyConnectorRequestsErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
