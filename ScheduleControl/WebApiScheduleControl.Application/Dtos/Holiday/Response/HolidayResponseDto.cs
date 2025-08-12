namespace WebApiScheduleControl.Application.Dtos.Holiday.Response
{
    public class HolidayResponseDto
    {
        public int HolidayId { get; set; }
        public string HolidayName { get; set; } = string.Empty;
        public string? HolidayDate { get; set; }
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string StateHoliday { get; set; } = string.Empty;
    }
}
