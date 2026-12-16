namespace cashback_domain.Entities
{
    public interface IPromotionEntity : IEntity<int?>
    {
        public int ShopID { get; }
        public DateTime? ValidUntil { get; }
        public bool IsUsed { get; }
        public string Name { get; }
        public string Code { get; }
        public string? Description { get; }
        public bool AreNotificationsEnabled { get; }
    }
}
