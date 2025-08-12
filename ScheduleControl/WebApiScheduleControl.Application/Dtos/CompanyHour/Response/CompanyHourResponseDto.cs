using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Application.Dtos.CompanyHour.Response
{
    public class CompanyHourResponseDto
    {
        public int? UserId { get; set; }
        public byte? DayOfWeek { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<User> Users { get; set; } = new List<User>();
    }
}
