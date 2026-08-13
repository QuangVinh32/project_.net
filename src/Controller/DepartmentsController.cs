using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Project3.Model.DTO;
using Project3.Model.Request;
using Project3.Service;
using Project3.Utils;

namespace Project3.Controller;

public class DepartmentsController(IDepartmentService departmentService, IValidator<DepartmentRequest> validator) : BaseApiController
{
    [HttpGet("all")]
    public async Task<ActionResult<ApiResponse<List<DepartmentDto>>>> GetAll()
    {
        var items = await departmentService.GetAllAsync();
        return Ok(ApiResponse<List<DepartmentDto>>.Ok(items));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<DepartmentDto>>>> Search([FromQuery] DepartmentQueryRequest request)
    {
        var result = await departmentService.SearchAsync(request);
        return Ok(ApiResponse<PagedResult<DepartmentDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<DepartmentDto>>> GetById(int id)
    {
        var department = await departmentService.GetByIdAsync(id);
        return Ok(ApiResponse<DepartmentDto>.Ok(department));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<DepartmentDto>>> Create(DepartmentRequest request)
    {
        await ValidateAsync(validator, request);
        var department = await departmentService.CreateAsync(request);
        return Ok(ApiResponse<DepartmentDto>.Ok(department, "Tạo phòng ban thành công."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<DepartmentDto>>> Update(int id, DepartmentRequest request)
    {
        await ValidateAsync(validator, request);
        var department = await departmentService.UpdateAsync(id, request);
        return Ok(ApiResponse<DepartmentDto>.Ok(department, "Cập nhật phòng ban thành công."));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
    {
        await departmentService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Ok("Xóa phòng ban thành công."));
    }
}