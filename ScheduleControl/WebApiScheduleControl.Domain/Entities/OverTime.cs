namespace WebApiScheduleControl.Domain.Entities
{
    public class OverTime : BaseEntity
    {
        public int? UserId { get; set; }
        public int? SigningUpId { get; set; }
        public DateTime Date { get; set; }
        public double? Hours { get; set; }
        public string? Reason { get; set; }
        public List<User> Users { get; set; } = new List<User>();
    }
}
