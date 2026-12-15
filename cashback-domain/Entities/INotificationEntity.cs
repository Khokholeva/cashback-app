namespace cashback_domain.Entities
{
    public interface INotificationEntity<T> : IEntity<T>
    {
        public TimeSpan? NotificationTime { get; set; }

        public int? NotificationDay { get; set; }
    }
}
