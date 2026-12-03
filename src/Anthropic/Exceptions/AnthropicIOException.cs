using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text.RegularExpressions;

namespace Anthropic.Exceptions;

public class AnthropicIOException : AnthropicException
{
    public new HttpRequestException InnerException
    {
        get
        {
            if (base.InnerException == null)
            {
                throw new ArgumentNullException();
            }
            return (HttpRequestException)base.InnerException;
        }
    }

    public AnthropicIOException(string message, HttpRequestException? innerException = null)
        : base(message, innerException) { }

    internal AnthropicIOException(Uri? requestUri, HttpRequestException innerException)
        : base(
            requestUri is { IsAbsoluteUri: true }
                ? string.Format(
                    "Connection to {0} failed: {1}",
                    requestUri.Authority,
                    NetworkCause(innerException)
                )
                : string.Format("Connection failed: {0}", NetworkCause(innerException)),
            innerException
        ) { }

    /// <summary>
    /// Prints only a network failure's text, because any other exception's text can
    /// quote the request, credentials included. A proxy failure's text quotes the
    /// proxy's URL, so the user and password of a URL are left out.
    /// </summary>
    static string NetworkCause(Exception exception)
    {
        return
            exception.InnerException
                is HttpRequestException
                    or IOException
                    or SocketException
                    or WebException
                    or AuthenticationException
            ? NetworkCause(exception.InnerException)
            : Regex.Replace(exception.Message, "(?<=://)[^/@]*@", "");
    }
}
