using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

/// <summary>
/// The members waiting on the connector were denied, but the Connector Request Block
/// could not be recorded. Repeat the request to finish.
/// </summary>
public sealed class AnthropicBetaBlockNotRecordedException : AnthropicServiceUnavailableException
{
    public AnthropicBetaBlockNotRecordedException(HttpRequestException? innerException = null)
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
    public new BetaBlockNotRecordedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaBlockNotRecordedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
