using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Messages;

/// <summary>
/// The request's PDFs hold too much text, or its cited documents and web search
/// results could be split into too many sentences. Send less text.
/// </summary>
public sealed class AnthropicDocumentTextLimitExceededException : AnthropicBadRequestException
{
    public AnthropicDocumentTextLimitExceededException(HttpRequestException? innerException = null)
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
    public new DocumentTextLimitExceededErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<DocumentTextLimitExceededErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
