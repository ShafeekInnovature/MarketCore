using System.Net;

namespace MarketCore.Core.Exceptions;

public abstract class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public string? ErrorCode { get; }
    public object? Errors { get; }

    protected ApiException(
        string message, 
        HttpStatusCode statusCode = HttpStatusCode.InternalServerError, 
        string? errorCode = null, 
        object? errors = null) 
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
        Errors = errors;
    }
}
