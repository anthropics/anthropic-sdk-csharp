using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Workspaces;

/// <summary>
/// An earlier delete of a user profile removed it from the Workspace, and a user
/// profile can't be attached to that Workspace again. Create a new Workspace for
/// the user profile.
/// </summary>
public sealed class AnthropicUserProfileClearedException : AnthropicBadRequestException
{
    public AnthropicUserProfileClearedException(HttpRequestException? innerException = null)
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
    public new UserProfileClearedErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<UserProfileClearedErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
