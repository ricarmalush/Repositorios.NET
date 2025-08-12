namespace WebApiScheduleControl.Application.Dtos.Holiday.Request
{
    public class HolidayRequestDto
    {
        public string HolidayName { get; set; } = string.Empty;
        public DateTime HolidayDate { get; set; }
        public int State { get; set; }
    }
}
