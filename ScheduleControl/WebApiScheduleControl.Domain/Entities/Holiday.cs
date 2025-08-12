namespace WebApiScheduleControl.Domain.Entities
{
    public partial class Holiday : BaseEntity
    {
        public DateTime HolidayDate { get; set; }
        public string? HolidayName { get; set; }
    }
}
