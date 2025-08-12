using Microsoft.EntityFrameworkCore;
using System.Reflection;
using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Infrastructure.Persistences.Contexts
{
    public partial class ApiScheduleControlContext : DbContext
    {
        public ApiScheduleControlContext(DbContextOptions<ApiScheduleControlContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AnnualLeaveBalance> AnnualLeaveBalances { get; set; } = null!;
        public virtual DbSet<Holiday> Holidays { get; set; } = null!;
        public virtual DbSet<Leaf> Leaves { get; set; } = null!;
        public virtual DbSet<Notification> Notifications { get; set; } = null!;
        public virtual DbSet<OverTime> Overtime { get; set; } = null!;
        public virtual DbSet<SendPush> SendPushes { get; set; } = null!;
        public virtual DbSet<Vacation> Vacations { get; set; } = null!;
        public virtual DbSet<SigningUp> SigningUps { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Modern_Spanish_CI_AS");

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            OnModelCreatingPartial(modelBuilder);
            // Ignora la clase User
            modelBuilder.Ignore<User>();
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
