using System.Net;
using System.Net.Http;
using Anthropic.Core;

namespace Anthropic.Exceptions;

public class AnthropicApiException : AnthropicServiceException
{
    public new HttpRequestException? InnerException
    {
        get { return (HttpRequestException?)base.InnerException; }
    }

    public AnthropicApiException(string message, HttpRequestException? innerException = null)
        : base(message, innerException) { }

    protected AnthropicApiException(HttpRequestException? innerException)
        : base(innerException) { }

    public required HttpStatusCode StatusCode { get; init; }

    public required string ResponseBody
    {
        get { return _responseBody; }
        init
        {
            _responseBody = value;
            Body = WrappedJsonSerializer.ParseOrDefault(value);
        }
    }

    readonly string _responseBody = "";

    /// <summary>
    /// Returns the value of the <c>request-id</c> header,
    /// or null if there's no such header in the response.
    /// </summary>
    public string? RequestID { get; init; }

    /// <summary>
    /// Returns the value of the <c>anthropic-workspace-id</c> header,
    /// or null if there's no such header in the response.
    /// </summary>
    public string? WorkspaceID { get; init; }

    internal string? RequestPath { get; init; }

    public override string Message
    {
        get { return FormatMessage((int)StatusCode, Body, ResponseBody, RequestID, RequestPath); }
    }
}
