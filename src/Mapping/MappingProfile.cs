using AutoMapper;
using Project3.Model.DTO;
using Project3.Model.Entity;

namespace Project3.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Positions, opt => opt.MapFrom(src => src.UserPositions.Select(up => up.Position.Name)));
        // B6
        CreateMap<Department, DepartmentDto>();
    }
}
