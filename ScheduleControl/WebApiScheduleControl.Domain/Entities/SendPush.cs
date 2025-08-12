namespace WebApiScheduleControl.Domain.Entities
{
    public partial class SendPush : BaseEntity
    {
        public int? UserId { get; set; }
        public int? NotificationId { get; set; }
        public string? Device { get; set; }
        public DateTime? SendDate { get; set; }
        public string? SendMessage { get; set; }

        public virtual Notification? Notification { get; set; }
    }
}
