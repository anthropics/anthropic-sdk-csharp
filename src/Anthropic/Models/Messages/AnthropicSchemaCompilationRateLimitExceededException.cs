using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Messages;

/// <summary>
/// The request's JSON schemas can't be compiled now, usually because the organization
/// reached its schema compilation limit. Retry after the time in the `retry-after` header.
/// </summary>
public sealed class AnthropicSchemaCompilationRateLimitExceededException
    : AnthropicRateLimitException
{
    public AnthropicSchemaCompilationRateLimitExceededException(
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
    public new SchemaCompilationRateLimitExceededErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<SchemaCompilationRateLimitExceededErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
