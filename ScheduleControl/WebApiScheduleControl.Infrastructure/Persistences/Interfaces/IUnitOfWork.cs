using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Infrastructure.Persistences.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        //Declaración o matricula de nuestra interfaces a nivel de repository
        IGenericRepository<AnnualLeaveBalance> AnnualLeaveBalance { get; }
        IGenericRepository<SigningUp> SigningUp { get; }
        IGenericRepository<Holiday> Holiday { get; }
        IGenericRepository<Leaf> Leaf { get; }
        IGenericRepository<Notification> Notification { get; }
        IGenericRepository<OverTime> Overtime { get; }
        IGenericRepository<SendPush> SendPush { get; }
        IGenericRepository<Vacation> Vacation { get; }

    }
}
