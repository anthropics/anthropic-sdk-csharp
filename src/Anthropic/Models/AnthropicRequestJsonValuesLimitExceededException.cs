using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// The request body holds more JSON values than the limit. Each string, number, boolean,
/// null, array and object counts, at any depth; object keys do not. Send a request
/// with fewer values.
/// </summary>
public sealed class AnthropicRequestJsonValuesLimitExceededException : AnthropicBadRequestException
{
    public AnthropicRequestJsonValuesLimitExceededException(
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
    public new RequestJsonValuesLimitExceededErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<RequestJsonValuesLimitExceededErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
