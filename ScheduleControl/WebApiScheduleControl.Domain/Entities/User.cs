namespace WebApiScheduleControl.Domain.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public int Id { get; set; }
        public int HoursWorked { get; set; }
        public string? Name { get; set; }
        public string? LastName1 { get; set; }
        public string? LastName2 { get; set; }
        public string? Province { get; set; }
        public string? Community { get; set; }
    }
}
