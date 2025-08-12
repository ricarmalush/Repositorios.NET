using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Application.Dtos.SigningUp.Response
{
    public class AccessPointResponseDto
    {
        public int UserId { get; set; }
        public int SigningUpId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Type { get; set; }
        public string? Hour { get; set; }
        public string? Place { get; set; }
        public string? SigningDateTime { get; set; }
        public string? StreetAccessPoint { get; set; }

        public List<User> Users { get; set; } = new List<User>();
    }
}
