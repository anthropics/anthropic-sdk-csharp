using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The request could not continue from `resumption.token`. To start a new turn,
/// remove the token and the blocks you appended, or on a Thread, create a new Thread.
/// </summary>
public sealed class AnthropicBetaResumptionTokenUnusableException : AnthropicBadRequestException
{
    public AnthropicBetaResumptionTokenUnusableException(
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
    public new BetaResumptionTokenUnusableErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaResumptionTokenUnusableErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
