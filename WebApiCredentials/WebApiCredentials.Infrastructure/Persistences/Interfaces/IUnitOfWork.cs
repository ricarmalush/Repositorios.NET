using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        //Declaración o matricula de nuestra interfaces a nivel de repository
        IGenericRepository<Country> Country { get; }
        IGenericRepository<Province> Province { get; }
        IGenericRepository<Community> Community { get; }
        IGenericRepository<Department> Department { get; }
        IGenericRepository<DocumentType> DocumentType { get; }
        IGenericRepository<Company> Company { get; }
        IGenericRepository<Role> Role { get; }
        IGenericRepository<UserRole> UserRole { get; }
        IGenericRepository<Menu> Menu { get; }
        IGenericRepository<MenuRole> MenuRole { get; }
        IUserRepository User { get; }
        IGenericRepository<UserCompany> UserCompany { get; }

    }
}
