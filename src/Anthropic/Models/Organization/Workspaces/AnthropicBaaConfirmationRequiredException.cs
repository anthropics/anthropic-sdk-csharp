using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Workspaces;

/// <summary>
/// The organization has a Business Associate Agreement (BAA), which does not cover
/// Enterprise Frontier Safeguards, so the request changed nothing. Make the change
/// in the Claude Console and confirm that no protected health information (PHI) will
/// be sent to the Workspace.
/// </summary>
public sealed class AnthropicBaaConfirmationRequiredException : AnthropicBadRequestException
{
    public AnthropicBaaConfirmationRequiredException(HttpRequestException? innerException = null)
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
    public new BaaConfirmationRequiredErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<BaaConfirmationRequiredErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
