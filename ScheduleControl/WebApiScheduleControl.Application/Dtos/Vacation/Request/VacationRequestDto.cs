namespace WebApiScheduleControl.Application.Dtos.Vacation.Request
{
    public class VacationRequestDto
    {
        public int UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int State { get; set; }
        public string? Status { get; set; } 
    }
}
