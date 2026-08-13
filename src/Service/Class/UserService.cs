using AutoMapper;
using Project3.Exceptions;
using Project3.Model.DTO;
using Project3.Model.Request;
using Project3.Repository;
using Project3.Specification;
using Project3.Utils;

namespace Project3.Service.Class;

public class UserService(IUserRepository userRepository, IMapper mapper) : IUserService
{
    public async Task<UserDto> GetByIdAsync(int id)
    {
        var user = await userRepository.GetByIdWithPositionsAsync(id)
            ?? throw new NotFoundException($"Không tìm thấy user với id={id}.");

        return mapper.Map<UserDto>(user);
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await userRepository.GetAllWithPositionsAsync();
        return mapper.Map<List<UserDto>>(users);
    }

    public async Task<PagedResult<UserDto>> SearchAsync(UserQueryRequest request)
    {
        var spec = new UsersWithSearchSpecification(request.Search, request.PageIndex, request.PageSize);

        var users = await userRepository.ListAsync(spec);
        var total = await userRepository.CountAsync(spec);

        return new PagedResult<UserDto>
        {
            Items = mapper.Map<List<UserDto>>(users),
            PageIndex = request.PageIndex,
            PageSize = request.PageSize,
            TotalCount = total
        };
    }
}
