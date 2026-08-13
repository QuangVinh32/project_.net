using Microsoft.EntityFrameworkCore;
using Project3.Model.Entity;
using Project3.Persistence;

namespace Project3.Repository.Class;

public class UserRepository(AppDbContext context) : GenericRepository<User>(context), IUserRepository
{
    public Task<User?> GetByEmailAsync(string email) =>
        DbSet.FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> ExistsByEmailAsync(string email) =>
        DbSet.AnyAsync(u => u.Email == email);

    public Task<User?> GetByIdWithPositionsAsync(int id) =>
        DbSet
            .AsNoTracking()
            .Include(u => u.UserPositions)
            .ThenInclude(up => up.Position)
            .FirstOrDefaultAsync(u => u.Id == id);

    public Task<List<User>> GetAllWithPositionsAsync() =>
        DbSet
            .AsNoTracking()
            .Include(u => u.UserPositions)
            .ThenInclude(up => up.Position)
            .OrderBy(u => u.Id)
            .ToListAsync();
}
