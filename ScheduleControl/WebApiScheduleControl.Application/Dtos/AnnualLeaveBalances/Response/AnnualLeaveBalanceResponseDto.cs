using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Application.Dtos.AnnualLeaveBalances.Response
{
    public class AnnualLeaveBalanceResponseDto
    {
        public int AnnualLeaveId { get; set; }
        public int UserId { get; set; }
        public int Anyo { get; set; }
        public int DaysAvailable { get; set; }
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string StateAnnualLeaveBalance { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public List<User> Users { get; set; } = new List<User>();
    }
}
