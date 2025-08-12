namespace WebApiScheduleControl.Application.Dtos.SigningUp.Request
{
    public class SigningRecord
    {
        public int SigningUpId { get; set; }
        public int UserId { get; set; }
        public DateTime SigningDateTime { get; set; }
        public string? Type { get; set; }
    }

}
