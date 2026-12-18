using System.Net;

namespace PsnClient.Exceptions;

/// <summary>
/// Represents an authentication or authorization failure with PlayStation Network (such as an expired NPSSO cookie,
/// failed OAuth exchange, or invalid bearer token).
/// </summary>
public class PsnAuthenticationException : PsnApiException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PsnAuthenticationException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the authentication error.</param>
    public PsnAuthenticationException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PsnAuthenticationException"/> class with a specified error message and inner exception.
    /// </summary>
    /// <param name="message">The message that describes the authentication error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public PsnAuthenticationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PsnAuthenticationException"/> class with HTTP and OAuth error details.
    /// </summary>
    /// <param name="message">The message that describes the authentication error.</param>
    /// <param name="statusCode">The HTTP status code returned by Sony's endpoint, if available.</param>
    /// <param name="responseBody">The raw response body returned by Sony's endpoint, if available.</param>
    /// <param name="errorCode">The OAuth or PSN error code parsed from the response, if available.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, if any.</param>
    public PsnAuthenticationException(
        string message,
        HttpStatusCode? statusCode,
        string? responseBody = null,
        string? errorCode = null,
        Exception? innerException = null)
        : base(message, statusCode, responseBody, errorCode, innerException)
    {
    }
}
