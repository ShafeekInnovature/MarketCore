using System.Net;

namespace MarketCore.Core.Exceptions;

public class UnauthorizedException : ApiException
{
    public UnauthorizedException(string message) 
        : base(message, HttpStatusCode.Unauthorized)
    {
    }
}
