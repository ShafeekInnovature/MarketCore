using System.Net;

namespace MarketCore.Core.Exceptions;

public class ValidationException : ApiException
{
    public ValidationException(string message) 
        : base(message, HttpStatusCode.BadRequest)
    {
    }

    public ValidationException(string message, object errors) 
        : base(message, HttpStatusCode.BadRequest, "VALIDATION_ERROR", errors)
    {
    }
}
