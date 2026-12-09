using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// A range the request adds is broader than the API accepts.
/// </summary>
public sealed class AnthropicBetaIPAllowlistRangeTooBroadException : AnthropicBadRequestException
{
    public AnthropicBetaIPAllowlistRangeTooBroadException(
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
    public new BetaIPAllowlistRangeTooBroadErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaIPAllowlistRangeTooBroadErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
