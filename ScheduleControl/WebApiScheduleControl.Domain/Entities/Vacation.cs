namespace WebApiScheduleControl.Domain.Entities
{
    public partial class Vacation : BaseEntity
    {
        public int UserId { get; set; }
        public int DaysEnjoned { get; set; }
        public int PendingDays { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Status { get; set; } //Pendiente, Aprobado, Rechazado
        public string? FullName { get; set; }
        public List<User> Users { get; set; } = new List<User>();
    }
}
