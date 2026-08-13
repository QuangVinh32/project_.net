using Microsoft.EntityFrameworkCore;
using Project3.Model.Entity;

namespace Project3.Specification;

public class UsersWithSearchSpecification : BaseSpecification<User>
{
    public UsersWithSearchSpecification(string? search, int pageIndex, int pageSize)
        : base(u => string.IsNullOrWhiteSpace(search)
            || u.FullName.Contains(search)
            || u.Email.Contains(search))
    {
        AddInclude(u => u.UserPositions!);
        AddInclude(u => u.UserPositions!.Select(up => up.Position));
        ApplyOrderByDescending(u => u.CreatedAt);
        ApplyPaging((pageIndex - 1) * pageSize, pageSize);
    }
}
