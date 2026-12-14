using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// One of the Plugin's skills has the name of an organization skill that this API
/// does not list. `skill_name` is that name.
/// </summary>
public sealed class AnthropicSkillNameTakenException : AnthropicConflictException
{
    public AnthropicSkillNameTakenException(HttpRequestException? innerException = null)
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
    public new SkillNameTakenErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<SkillNameTakenErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
