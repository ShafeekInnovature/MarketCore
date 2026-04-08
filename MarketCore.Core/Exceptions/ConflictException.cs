using System.Net;

namespace MarketCore.Core.Exceptions;

public class ConflictException : ApiException
{
    public ConflictException(string message) 
        : base(message, HttpStatusCode.Conflict)
    {
    }
}
