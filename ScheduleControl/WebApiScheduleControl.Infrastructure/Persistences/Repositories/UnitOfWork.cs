using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using System.Data;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Infrastructure.Persistences.Contexts;
using WebApiScheduleControl.Infrastructure.Persistences.Interfaces;

namespace WebApiScheduleControl.Infrastructure.Persistences.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApiScheduleControlContext _context;

        public IGenericRepository<Holiday> _holiday = null!;
        public IGenericRepository<AnnualLeaveBalance> _annualLeaveBalance = null!;
        public IGenericRepository<SigningUp> _signingUp = null!;
        public IGenericRepository<Leaf> _leaf = null!;
        public IGenericRepository<Notification> _notification = null!;
        public IGenericRepository<OverTime> _overtime = null!;
        public IGenericRepository<SendPush> _sendPush = null!;
        public IGenericRepository<Vacation> _vacation = null!;

        public UnitOfWork(ApiScheduleControlContext context, IConfiguration configuration)
        {
            _context = context;
        }

        public IGenericRepository<Holiday> Holiday => _holiday ?? new GenericRepository<Holiday>(_context);

        public IGenericRepository<AnnualLeaveBalance> AnnualLeaveBalance => _annualLeaveBalance ?? new GenericRepository<AnnualLeaveBalance>(_context);

        public IGenericRepository<SigningUp> SigningUp => _signingUp ?? new GenericRepository<SigningUp>(_context);

        public IGenericRepository<Leaf> Leaf => _leaf ?? new GenericRepository<Leaf>(_context);

        public IGenericRepository<Notification> Notification => _notification ?? new GenericRepository<Notification>(_context);

        public IGenericRepository<OverTime> Overtime => _overtime ?? new GenericRepository<OverTime>(_context);

        public IGenericRepository<SendPush> SendPush => _sendPush ?? new GenericRepository<SendPush>(_context);

        public IGenericRepository<Vacation> Vacation => _vacation ?? new GenericRepository<Vacation>(_context);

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
