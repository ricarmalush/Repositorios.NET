using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Application.Dtos.SigningUp.Response
{
    public class SigningUpResponseDto
    {
        public int SigningUpId { get; set; }
        public int? UserId { get; set; }
        public int ProvinceId { get; set; }
        public string? Province { get; set; }
        public int CommunityId { get; set; }
        public string? Community { get; set; }
        public DateTime SigningDateTime { get; set; }
        public DateTime AuditCreateDate { get; set; }
        public string? ClockCreateBy { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Cause { get; set; }
        public string? Street { get; set; }
        public string? StateClock { get; set; }
        public string? Type { get; set; }
        public string? FullName { get; set; }
        public List<User> Users { get; set; } = new List<User>();

    }
}

