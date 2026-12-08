using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The request is not supported for an organization that may use customer-managed
/// encryption keys.
/// </summary>
public sealed class AnthropicBetaCmekNotRuledOutException : AnthropicBadRequestException
{
    public AnthropicBetaCmekNotRuledOutException(HttpRequestException? innerException = null)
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
    public new BetaCmekNotRuledOutErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaCmekNotRuledOutErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
