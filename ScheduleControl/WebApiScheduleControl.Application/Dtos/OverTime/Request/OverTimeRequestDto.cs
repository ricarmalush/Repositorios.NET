namespace WebApiScheduleControl.Application.Dtos.OverTime.Request
{
    public class OverTimeRequestDto
    {
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public double Hours { get; set; }
        public string? Reason { get; set; } 
    }
}