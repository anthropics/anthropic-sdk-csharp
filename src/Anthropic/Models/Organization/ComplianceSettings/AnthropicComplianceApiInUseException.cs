using System.Net.Http;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.ComplianceSettings;

/// <summary>
/// The Compliance API can't be disabled because the organization has a feature that
/// requires it. The error message says which feature. For help, contact Anthropic support.
/// </summary>
public sealed class AnthropicComplianceApiInUseException : AnthropicBadRequestException
{
    public AnthropicComplianceApiInUseException(HttpRequestException? innerException = null)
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
    public new ComplianceApiInUseErrorDetails Details
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClassProperty<ComplianceApiInUseErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }
}
