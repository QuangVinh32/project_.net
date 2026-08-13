using AutoMapper;
using Project3.Exceptions;
using Project3.Model.DTO;
using Project3.Model.Entity;
using Project3.Model.Request;
using Project3.Repository;
using Project3.Specification;
using Project3.Utils;

namespace Project3.Service.Class;

public class DepartmentService(IDepartmentRepository repo, IMapper mapper) : IDepartmentService
{
    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        var departments = await repo.GetAllAsync();
        return mapper.Map<List<DepartmentDto>>(departments);
    }

    public async Task<PagedResult<DepartmentDto>> SearchAsync(DepartmentQueryRequest request)
    {
        var spec = new DepartmentsWithSearchSpecification(request.Search, request.PageIndex, request.PageSize);

        var departments = await repo.ListAsync(spec);
        var total = await repo.CountAsync(spec);

        return new PagedResult<DepartmentDto>
        {
            Items = mapper.Map<List<DepartmentDto>>(departments),
            PageIndex = request.PageIndex,
            PageSize = request.PageSize,
            TotalCount = total
        };
    }

    public async Task<DepartmentDto> GetByIdAsync(int id)
    {
        var department = await repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Không tìm thấy phòng ban với id={id}.");

        return mapper.Map<DepartmentDto>(department);
    }

    public async Task<DepartmentDto> CreateAsync(DepartmentRequest request)
    {
        var department = new Department { Name = request.Name };
        await repo.AddAsync(department);
        await repo.SaveChangesAsync();
        return mapper.Map<DepartmentDto>(department);
    }

    public async Task<DepartmentDto> UpdateAsync(int id, DepartmentRequest request)
    {
        var department = await repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Không tìm thấy phòng ban với id={id}.");

        department.Name = request.Name;
        repo.Update(department);
        await repo.SaveChangesAsync();

        return mapper.Map<DepartmentDto>(department);
    }

    public async Task DeleteAsync(int id)
    {
        var department = await repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Không tìm thấy phòng ban với id={id}.");

        repo.Delete(department);
        await repo.SaveChangesAsync();
    }
}