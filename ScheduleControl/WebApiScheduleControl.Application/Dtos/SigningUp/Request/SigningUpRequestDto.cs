namespace WebApiScheduleControl.Application.Dtos.SigningUp.Request
{
    public class SigningUpRequestDto
    {
        public int SigningId { get; set; }
        public int UserId { get; set; }
        public string? Type { get; set; }
        public DateTime SigningDateTime { get; set; }
        public string? ClockCreateBy { get; set; }
        public int ProvinceId { get; set; }
        public string? Province { get; set; }
        public int CommunityId { get; set; }
        public string? Community { get; set; }
        public string? Street { get; set; }
        public string? Cause { get; set; }
    }
}
