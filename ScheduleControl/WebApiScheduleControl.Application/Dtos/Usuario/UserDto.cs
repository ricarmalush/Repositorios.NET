using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Application.Dtos.Usuario
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public List<User> Users { get; set; } = new List<User>();
    }
}
