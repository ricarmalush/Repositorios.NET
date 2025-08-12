namespace WebApiScheduleControl.Domain.Entities
{
    public partial class AnnualLeaveBalance : BaseEntity
    {
        public int UserId { get; set; }
        public int Anyo { get; set; }
        public int DaysAvailable { get; set; }
        public string? FullName { get; set; }
        public List<User> Users { get; set; } = new List<User>();
    }
}
