using Project3.Persistence;

namespace Project3.Repository.Class;
// B8
public class DepartmentRepository(AppDbContext context) : GenericRepository<Project3.Model.Entity.Department>(context), IDepartmentRepository
{
}
