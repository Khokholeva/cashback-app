using cashback_domain.Entities;

namespace cashback_maui.Application_layer.Notifications;

public interface INotificationManager
{
    Task ScheduleBankCardNotification(IBankCardEntity entity);

    Task ScheduleDiscountCardNotification(IDiscountCardEntity entity);

    Task SchedulePromotionNotifications(IPromotionEntity entity);

    Task CancelBankCardNotifications(int? entityId);

    Task CancelDiscountCardNotifications(int? entityId);

    Task CancelPromotionNotifications(int? entityId);

    DateTime AddOneMonth(DateTime date);

    Task ScheduleNotificationForNextMonth(
        int notificationId,
        string title,
        string description);
}