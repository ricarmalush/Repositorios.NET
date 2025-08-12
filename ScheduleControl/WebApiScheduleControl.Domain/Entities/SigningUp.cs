namespace WebApiScheduleControl.Domain.Entities
{
    public class SigningUp : BaseEntity
    {
        public int? UserId { get; set; }
        public DateTime SigningDateTime { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? ClockCreateBy { get; set; }
        public string? Type { get; set; }
        public int ProvinceId { get; set; }
        public int CommunityId { get; set; }
        public string? Street { get; set; }
        public string? Cause { get; set; }
        public List<User> Users { get; set; } = new List<User>();
    }
}
