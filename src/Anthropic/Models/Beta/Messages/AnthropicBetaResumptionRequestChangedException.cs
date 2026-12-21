using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The request differs from the paused request in a field that it must keep, or the
/// blocks you appended are not the complete blocks returned before the pause. The
/// message names the first field that differs. Send the same value, or the complete blocks.
/// </summary>
public sealed class AnthropicBetaResumptionRequestChangedException : AnthropicBadRequestException
{
    public AnthropicBetaResumptionRequestChangedException(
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
    public new BetaResumptionRequestChangedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaResumptionRequestChangedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
