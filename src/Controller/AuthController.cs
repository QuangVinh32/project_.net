using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Project3.Model.Request;
using Project3.Service;
using Project3.Utils;

namespace Project3.Controller;

public class AuthController(
    IAuthService authService,
    IValidator<RegisterRequest> registerValidator,
    IValidator<LoginRequest> loginValidator) : BaseApiController
{
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<string>>> Register(RegisterRequest request)
    {
        await ValidateAsync(registerValidator, request);
        var token = await authService.RegisterAsync(request);
        return Ok(ApiResponse<string>.Ok(token, "Đăng ký thành công."));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<string>>> Login(LoginRequest request)
    {
        await ValidateAsync(loginValidator, request);
        var token = await authService.LoginAsync(request);
        return Ok(ApiResponse<string>.Ok(token, "Đăng nhập thành công."));
    }
}
