using Project3.Model.DTO;
using Project3.Model.Request;
using Project3.Utils;

namespace Project3.Service;

public interface IUserService
{
    Task<UserDto> GetByIdAsync(int id);
    Task<List<UserDto>> GetAllAsync();
    Task<PagedResult<UserDto>> SearchAsync(UserQueryRequest request);
}
