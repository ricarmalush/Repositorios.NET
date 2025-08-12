namespace WebApiScheduleControl.Application.Dtos.SigningUp.Request
{
    public class AccessPointSelectRequestDto
    {
        public int UserId { get; set; }
        public DateTime? StartDate { get; set; } 
        public DateTime? EndDate { get; set; }  
    }
}