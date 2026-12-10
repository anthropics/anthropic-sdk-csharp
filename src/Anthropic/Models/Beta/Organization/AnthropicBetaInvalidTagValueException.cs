using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization;

/// <summary>
/// A tag value is not a string of 1 to 256 characters with no leading or trailing
/// whitespace, no `anthropic:` prefix in any letter case, and no control, line-break,
/// invisible or blank-looking characters. A project's tags also take `null`, which
/// removes a key's value.
/// </summary>
public sealed class AnthropicBetaInvalidTagValueException : AnthropicBadRequestException
{
    public AnthropicBetaInvalidTagValueException(HttpRequestException? innerException = null)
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
    public new BetaInvalidTagValueErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaInvalidTagValueErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
