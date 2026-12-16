using cashback_domain.Entities;

namespace cashback_maui.Application_layer.Notifications;

public interface INotificationManager
{
    IReadOnlyList<int> GetNotificationIds(IBankCardEntity entity);

    IReadOnlyList<int> GetNotificationIds(IDiscountCardEntity entity);

    IReadOnlyList<int> GetNotificationIds(IPromotionEntity entity);

    Task ScheduleBankCardNotification(IBankCardEntity entity);

    Task ScheduleDiscountCardNotification(IDiscountCardEntity entity);

    Task SchedulePromotionNotifications(IPromotionEntity entity);

    Task CancelBankCardNotifications(IBankCardEntity entity);

    Task CancelDiscountCardNotifications(IDiscountCardEntity entity);

    Task CancelPromotionNotifications(IPromotionEntity entity);

    DateTime AddOneMonth(DateTime date);

    Task ScheduleNotificationForNextMonth(
        DateTime notificationDate,
        int notificationId,
        string title,
        string description);

    Task RescheduleAllNotificationsAsync();
    Task DoesPromotionHaveNotifications(IPromotionEntity entity);
}