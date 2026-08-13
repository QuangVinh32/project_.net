using Microsoft.AspNetCore.Mvc;
using Project3.Model.DTO;
using Project3.Model.Request;
using Project3.Service;
using Project3.Utils;

namespace Project3.Controller;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet("all")]
    public async Task<ActionResult<ApiResponse<List<UserDto>>>> GetAll()
    {
        var users = await userService.GetAllAsync();
        return Ok(ApiResponse<List<UserDto>>.Ok(users));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById(int id)
    {
        var user = await userService.GetByIdAsync(id);
        return Ok(ApiResponse<UserDto>.Ok(user));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<UserDto>>>> Search([FromQuery] UserQueryRequest request)
    {
        var result = await userService.SearchAsync(request);
        return Ok(ApiResponse<PagedResult<UserDto>>.Ok(result));
    }
}
