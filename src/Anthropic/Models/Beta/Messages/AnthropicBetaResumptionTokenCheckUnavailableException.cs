using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The server cannot check `resumption.token`, for a temporary reason. The token
/// stays usable. Send the same request again.
/// </summary>
public sealed class AnthropicBetaResumptionTokenCheckUnavailableException
    : AnthropicOverloadedException
{
    public AnthropicBetaResumptionTokenCheckUnavailableException(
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
    public new BetaResumptionTokenCheckUnavailableErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaResumptionTokenCheckUnavailableErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
