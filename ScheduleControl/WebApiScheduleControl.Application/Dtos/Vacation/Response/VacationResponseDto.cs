using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Application.Dtos.Vacation.Response
{
    public class VacationResponseDto
    {
        public int? VacationId { get; set; }
        public int? UserId { get; set; }
        public int? DaysEnjoned { get; set; }
        public int? PendingDays { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? Status { get; set; }
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string? FullName { get; set; }
        public string StateVacation { get; set; } = string.Empty;
        public List<User> Users { get; set; } = new List<User>();
    }
}
