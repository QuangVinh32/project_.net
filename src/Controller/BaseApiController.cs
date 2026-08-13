using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Project3.Exceptions;

namespace Project3.Controller;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    protected static async Task ValidateAsync<T>(IValidator<T> validator, T request)
    {
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            var message = string.Join(" | ", result.Errors.Select(e => e.ErrorMessage));
            throw new BadRequestException(message);
        }
    }
}
