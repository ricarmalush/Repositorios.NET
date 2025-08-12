using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using System.Data;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;

namespace WebApiCredentials.Infrastructure.Persistences.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApiCredentialsContext _context;

        public IGenericRepository<Community> _community = null!;
        public IGenericRepository<Company> _company = null!;
        public IGenericRepository<Country> _country = null!;
        public IGenericRepository<Department> _department = null!;
        public IGenericRepository<DocumentType> _documentType = null!;
        public IGenericRepository<Province> _province = null!;
        public IGenericRepository<Role> _role = null!;
        public IGenericRepository<UserRole> _userRole = null!;
        public IGenericRepository<UserCompany> _userCompany = null!;
        public IGenericRepository<Menu> _menu = null!;
        public IGenericRepository<MenuRole> _menuRole = null!;
        public IUserRepository _user = null!;

        public UnitOfWork(ApiCredentialsContext context, IConfiguration configuration)
        {
            _context = context;
        }

        public IGenericRepository<Community> Community => _community ?? new GenericRepository<Community>(_context);
        public IGenericRepository<Company> Company => _company ?? new GenericRepository<Company>(_context);
        public IGenericRepository<Country> Country => _country ?? new GenericRepository<Country>(_context);
        public IGenericRepository<Department> Department => _department ?? new GenericRepository<Department>(_context);
        public IGenericRepository<DocumentType> DocumentType => _documentType ?? new GenericRepository<DocumentType>(_context);
        public IGenericRepository<Province> Province => _province ?? new GenericRepository<Province>(_context);
        public IGenericRepository<Role> Role => _role ?? new GenericRepository<Role>(_context);
        public IGenericRepository<UserRole> UserRole => _userRole ?? new GenericRepository<UserRole>(_context);
        public IGenericRepository<Menu> Menu => _menu ?? new GenericRepository<Menu>(_context);
        public IGenericRepository<MenuRole> MenuRole => _menuRole ?? new GenericRepository<MenuRole>(_context);
        public IUserRepository User => _user ?? new UserRepository(_context);
        public IGenericRepository<UserCompany> UserCompany => _userCompany ?? new GenericRepository<UserCompany>(_context);

        public IDbTransaction BeginTransaction()
        {
            var transaction = _context.Database.BeginTransaction();
            return transaction.GetDbTransaction();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }


    }
}
