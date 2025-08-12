using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> UserByEmail(string email);
    }
}
