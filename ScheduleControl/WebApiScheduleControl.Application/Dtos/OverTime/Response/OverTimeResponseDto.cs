using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Application.Dtos.OverTime.Response
{
    public class OverTimeResponseDto
    {
        public int UserId { get; set; }
        public string? document { get; set; }
        public DateTime AuditCreateDate { get; set; }
        public double Hours { get; set; }
        public string? Reason { get; set; }
        public string? FullName { get; set; }
        public List<User> Users { get; set; } = new List<User>();
    }
}
