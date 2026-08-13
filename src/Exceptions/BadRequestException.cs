using System.Net;

namespace Project3.Exceptions;

public class BadRequestException : AppException
{
    public BadRequestException(string message) : base(message, HttpStatusCode.BadRequest) { }
}
