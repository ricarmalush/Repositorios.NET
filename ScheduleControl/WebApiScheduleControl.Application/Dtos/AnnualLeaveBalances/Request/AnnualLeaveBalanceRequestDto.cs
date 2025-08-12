namespace WebApiScheduleControl.Application.Dtos.AnnualLeaveBalances.Request
{
    public class AnnualLeaveBalanceRequestDto
    {
        public int? UserId { get; set; }
        public int Anyo { get; set; }
        public int DaysAvailable { get; set; }
        public int State { get; set; }
    }
}
