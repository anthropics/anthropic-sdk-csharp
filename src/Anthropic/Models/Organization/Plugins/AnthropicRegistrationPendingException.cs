using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

/// <summary>
/// The Plugin version was stored but is not yet usable in claude.ai. `plugin_id`
/// and `plugin_version_id` identify what was stored.
/// </summary>
public sealed class AnthropicRegistrationPendingException : AnthropicServiceUnavailableException
{
    public AnthropicRegistrationPendingException(HttpRequestException? innerException = null)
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
    public new RegistrationPendingErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<RegistrationPendingErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
