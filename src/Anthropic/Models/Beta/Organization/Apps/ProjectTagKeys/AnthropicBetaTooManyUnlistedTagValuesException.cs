using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// The tag key accepts any value and has reached its limit of different values that
/// are not on its list. Use a value it has had before, use another tag key, or have
/// an owner switch it to a list in claude.ai's settings and add the value to the list.
/// </summary>
public sealed class AnthropicBetaTooManyUnlistedTagValuesException : AnthropicBadRequestException
{
    public AnthropicBetaTooManyUnlistedTagValuesException(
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
    public new BetaTooManyUnlistedTagValuesErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BetaTooManyUnlistedTagValuesErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
