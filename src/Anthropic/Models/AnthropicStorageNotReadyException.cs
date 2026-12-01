using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// This workspace isn't ready yet: it's still being connected to its storage. Try
/// again in a few minutes.
/// </summary>
public sealed class AnthropicStorageNotReadyException : AnthropicServiceUnavailableException
{
    public AnthropicStorageNotReadyException(HttpRequestException? innerException = null)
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
    public new StorageNotReadyErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<StorageNotReadyErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
