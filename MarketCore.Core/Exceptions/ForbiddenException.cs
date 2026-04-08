using System.Net;

namespace MarketCore.Core.Exceptions;

public class ForbiddenException : ApiException
{
    public ForbiddenException(string message) 
        : base(message, HttpStatusCode.Forbidden)
    {
    }
}
