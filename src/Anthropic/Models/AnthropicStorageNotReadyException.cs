using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// This workspace's storage isn't ready. Try again in a minute. If it still isn't
/// ready after 10 minutes, check its status under Storage destinations in the Claude
/// Console, then contact your Anthropic account team.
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
