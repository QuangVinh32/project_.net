using Project3.Model.DTO;
using Project3.Model.Request;
using Project3.Utils;

namespace Project3.Service;

public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();
    Task<PagedResult<DepartmentDto>> SearchAsync(DepartmentQueryRequest request);
    Task<DepartmentDto> GetByIdAsync(int id);
    Task<DepartmentDto> CreateAsync(DepartmentRequest request);
    Task<DepartmentDto> UpdateAsync(int id, DepartmentRequest request);
    Task DeleteAsync(int id);
}