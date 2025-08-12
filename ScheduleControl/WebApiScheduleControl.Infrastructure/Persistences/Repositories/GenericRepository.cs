using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApiScheduleControl.Utilities.Static;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Infrastructure.Persistences.Contexts;
using WebApiScheduleControl.Infrastructure.Persistences.Interfaces;
using WebApiScheduleControl.Infrastructure.Token;

namespace WebApiScheduleControl.Infrastructure.Persistences.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly ApiScheduleControlContext _context;
        private readonly DbSet<T> _entity;
        private readonly TokenService _tokenService;

        public GenericRepository(ApiScheduleControlContext context)
        {
            _context = context;
            _entity = _context.Set<T>();
            _tokenService = new TokenService(new HttpContextAccessor());
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var getAll = await _entity
                .Where(x => x.State.Equals((int)StateTypes.Active) && x.AuditDeleteUser == null && x.AuditDeleteDate == null).AsNoTracking().ToListAsync();

            return getAll;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            var getById = await _entity!.AsNoTracking().FirstOrDefaultAsync(x => x.Id.Equals(id) && x.State.Equals((int)StateTypes.Active));

            return getById!;
        }

        public async Task<bool> RegisterAsync(T entity)
        {
            GetIdUserToken.IdUserToken = _tokenService.GetIdToken();
            entity.AuditCreateUser = int.Parse(GetIdUserToken.IdUserToken);
            entity.AuditCreateDate = DateTime.Now;

            await _context.AddAsync(entity);

            var recordsAffected = await _context.SaveChangesAsync();
            return recordsAffected > 0;
        }

        public async Task<bool> EditAsync(T entity)
        {
            GetIdUserToken.IdUserToken = _tokenService.GetIdToken();
            entity.AuditUpdateUser = int.Parse(GetIdUserToken.IdUserToken);
            entity.AuditUpdateDate = DateTime.Now;

            _context.Update(entity);

            _context.Entry(entity).Property(x => x.AuditCreateUser).IsModified = false;
            _context.Entry(entity).Property(x => x.AuditCreateDate).IsModified = false;

            var recordsAffected = await _context.SaveChangesAsync();
            return recordsAffected > 0;
        }

        public async Task<bool> RemoveAsync(int id)
        {
            T entity = await GetByIdAsync(id);

            GetIdUserToken.IdUserToken = _tokenService.GetIdToken();
            entity.AuditDeleteUser = int.Parse(GetIdUserToken.IdUserToken);
            entity.AuditDeleteDate = DateTime.Now;
            entity!.AuditActivateUser = null;
            entity.AuditActivateDate = null;
            entity.State = 0;

            _context.Update(entity);

            var recordsAffected = await _context.SaveChangesAsync();
            return recordsAffected > 0;
        }

        public async Task<bool> RecoverDeleteAsync(int id)
        {
            T entity = await GetByIdAsync(id);

            GetIdUserToken.IdUserToken = _tokenService.GetIdToken();
            entity.AuditDeleteUser = int.Parse(GetIdUserToken.IdUserToken);
            entity.AuditDeleteDate = DateTime.Now;
            entity!.AuditActivateUser = null;
            entity.AuditActivateDate = null;
            entity.State = 1;

            _context.Update(entity);

            var recordsAffected = await _context.SaveChangesAsync();
            return recordsAffected > 0;
        }

        public IQueryable<T> GetEntityQuery(Expression<Func<T, bool>>? filter = null)
        {
            IQueryable<T> query = _entity;

            if (filter != null) query = query.Where(filter);

            return query;
        }

        public IQueryable<T> GetAllQueryable()
        {
            var getAllQuery = GetEntityQuery(x => x.AuditDeleteUser == null && x.AuditDeleteDate == null);
            return getAllQuery;
        }

        public async Task<IEnumerable<T>> GetSelectAsync()
        {
            var getAll = await _entity
                .Where(x => x.State
                    .Equals((int)StateTypes.Active) && x.AuditDeleteUser == null && x.AuditDeleteDate == null)
                .AsNoTracking()
                .ToListAsync();

            return getAll;

        }

        public async Task<IEnumerable<T>> GetByNameAsync(string name)
        {
            return await _context.Set<T>().Where(x => EF.Property<string>(x, "Name") == name && EF.Property<int>(x, "State") == 1).ToListAsync();
        }
    }
}