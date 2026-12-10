using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// The organization has more connectors than this endpoint can list or, with the
/// `enabled` filter, more connector tool restrictions than it can filter by, and
/// retrying will not help. The message says whether listing without `enabled` will.
/// </summary>
public sealed class AnthropicBetaTooManyConnectorsException : AnthropicBadRequestException
{
    public AnthropicBetaTooManyConnectorsException(HttpRequestException? innerException = null)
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
    public new BetaTooManyConnectorsErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaTooManyConnectorsErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
