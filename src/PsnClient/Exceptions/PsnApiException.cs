using System.Net;

namespace PsnClient.Exceptions;

/// <summary>
/// Represents an error returned by the PlayStation Network (PSN) API or client pipeline.
/// </summary>
public class PsnApiException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PsnApiException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public PsnApiException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PsnApiException"/> class with a specified error message and inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public PsnApiException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PsnApiException"/> class with HTTP and PSN error details.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="statusCode">The HTTP status code returned by Sony's endpoint, if available.</param>
    /// <param name="responseBody">The raw response body returned by Sony's endpoint, if available.</param>
    /// <param name="errorCode">The PSN or OAuth error code parsed from the response, if available.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, if any.</param>
    public PsnApiException(
        string message,
        HttpStatusCode? statusCode,
        string? responseBody = null,
        string? errorCode = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
        ErrorCode = errorCode;
    }

    /// <summary>
    /// Gets the HTTP status code returned by the PSN API, if available.
    /// </summary>
    public HttpStatusCode? StatusCode { get; }

    /// <summary>
    /// Gets the raw response body returned by the PSN API, if available.
    /// </summary>
    public string? ResponseBody { get; }

    /// <summary>
    /// Gets the parsed PSN or OAuth error code, if available.
    /// </summary>
    public string? ErrorCode { get; }
}
