using Project3.Model.Entity;

namespace Project3.Specification;

public class DepartmentsWithSearchSpecification : BaseSpecification<Department>
{
    public DepartmentsWithSearchSpecification(string? search, int pageIndex, int pageSize)
        : base(d => string.IsNullOrWhiteSpace(search)
            || d.Name.Contains(search))
    {
        ApplyOrderByDescending(d => d.CreatedAt);
        ApplyPaging((pageIndex - 1) * pageSize, pageSize);
    }
}
