using System.Net;

namespace Project3.Exceptions;

public class UnauthorizedAppException : AppException
{
    public UnauthorizedAppException(string message) : base(message, HttpStatusCode.Unauthorized) { }
}
