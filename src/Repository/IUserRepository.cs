using Project3.Model.Entity;

namespace Project3.Repository;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> ExistsByEmailAsync(string email);
    Task<User?> GetByIdWithPositionsAsync(int id);
    Task<List<User>> GetAllWithPositionsAsync();
}
