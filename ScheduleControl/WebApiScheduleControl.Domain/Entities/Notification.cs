namespace WebApiScheduleControl.Domain.Entities
{
    public partial class Notification : BaseEntity
    {
        public Notification()
        {
            SendPushes = new HashSet<SendPush>();
        }

        public int? UserId { get; set; }
        public TimeSpan? Hour1 { get; set; }
        public TimeSpan? Hour2 { get; set; }
        public TimeSpan? Hour3 { get; set; }
        public TimeSpan? Hour4 { get; set; }
        public bool? Notify { get; set; }
        public string? Message { get; set; }
        public DateTime? SendDate { get; set; }

        public virtual ICollection<SendPush> SendPushes { get; set; }
    }
}
