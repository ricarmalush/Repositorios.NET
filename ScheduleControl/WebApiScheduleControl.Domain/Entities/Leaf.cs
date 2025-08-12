namespace WebApiScheduleControl.Domain.Entities
{
    public partial class Leaf : BaseEntity
    {
        public int? UserId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Status { get; set; }
    }
}
