using cashback_domain.Entities;
using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;
using Plugin.LocalNotification.Core.Models.AndroidOption;

namespace cashback_maui.Application_layer.Notifications;

public class NotificationManager : INotificationManager
{
    private const string BankCardType = "BankCard";
    private const string DiscountCardType = "DiscountCard";
    private const string PromotionType = "Promotion";

    private const string NextNotificationType = "NextNotification";
    private const string ThreeDaysBeforeType = "ThreeDaysBefore";
    private const string OneDayBeforeType = "OneDayBefore";

    public async Task ScheduleBankCardNotification(IBankCardEntity entity)
    {
        await CancelBankCardNotifications(entity.Id);

        await ScheduleEntityNotification(
            BankCardType,
            entity.Id,
            NextNotificationType,
            entity.NextNotification,
            "Напоминание выбрать категории в банке",
            $"Не забудьте проверить карту «{entity.Name}».");
    }

    public async Task ScheduleDiscountCardNotification(IDiscountCardEntity entity)
    {
        await CancelDiscountCardNotifications(entity.Id);

        await ScheduleEntityNotification(
            DiscountCardType,
            entity.Id,
            NextNotificationType,
            entity.NextNotification,
            "Напоминание выбрать категории в магазине",
            $"Не забудьте проверить карту «{entity.Name}».");
    }

    public async Task SchedulePromotionNotifications(IPromotionEntity entity)
    {
        await CancelPromotionNotifications(entity.Id);

        if (entity.Id is null || entity.ValidUntil is null || entity.IsUsed)
            return;

        var expirationDate = entity.ValidUntil.Value.Date;

        var threeDaysDate = expirationDate.AddDays(-3).AddHours(10);
        var oneDayDate = expirationDate.AddDays(-1).AddHours(10);

        await ScheduleEntityNotification(
            PromotionType,
            entity.Id,
            ThreeDaysBeforeType,
            threeDaysDate,
            "Скоро закончится промокод",
            $"Промокод «{entity.Name}» закончится через 3 дня.");

        await ScheduleEntityNotification(
            PromotionType,
            entity.Id,
            OneDayBeforeType,
            oneDayDate,
            "Промокод заканчивается завтра",
            $"Промокод «{entity.Name}» закончится завтра.");
    }

    public Task CancelBankCardNotifications(int? entityId)
    {
        return CancelEntityNotifications(
            BankCardType,
            entityId,
            NextNotificationType);
    }

    public Task CancelDiscountCardNotifications(int? entityId)
    {
        return CancelEntityNotifications(
            DiscountCardType,
            entityId,
            NextNotificationType);
    }

    public async Task CancelPromotionNotifications(int? entityId)
    {
        await CancelEntityNotifications(
            PromotionType,
            entityId,
            ThreeDaysBeforeType);

        await CancelEntityNotifications(
            PromotionType,
            entityId,
            OneDayBeforeType);
    }

    private async Task ScheduleEntityNotification(
        string entityType,
        int? entityId,
        string notificationType,
        DateTime? notificationDate,
        string title,
        string description)
    {
        if (entityId is null || notificationDate is null)
            return;

        var date = notificationDate.Value;

        if (date <= DateTime.Now)
            return;

        var notification = new NotificationRequest
        {
            NotificationId = NotificationIdGenerator.Generate(
                entityType,
                entityId.Value,
                notificationType),

            Title = title,
            Description = description,

            Android =
            {
                ChannelId = "cashback_reminders",
                IconSmallName =
                {
                    ResourceName = "notification_icon"
                },
                
                Color = new AndroidColor(unchecked((int)0xFFEDDFDC)),
                Colorized = true
            },

            Schedule =
            {
                NotifyTime = new DateTimeOffset(date)
            }
        };

        await LocalNotificationCenter.Current.Show(notification);
    }

    private Task CancelEntityNotifications(
        string entityType,
        int? entityId,
        string notificationType)
    {
        if (entityId is null)
            return Task.CompletedTask;

        var notificationId = NotificationIdGenerator.Generate(
            entityType,
            entityId.Value,
            notificationType);

        LocalNotificationCenter.Current.Cancel(notificationId);

        return Task.CompletedTask;
    }

    public DateTime AddOneMonth(DateTime date)
    {
        return date.AddMonths(1);
    }

    public async Task ScheduleNotificationForNextMonth(
        int notificationId,
        string title,
        string description)
    {
        var notificationDate = AddOneMonth(DateTime.Now);

        var notification = new NotificationRequest
        {
            NotificationId = notificationId,
            Title = title,
            Description = description,

            Android =
            {
                ChannelId = "cashback_reminders",
                IconSmallName =
                {
                    ResourceName = "notification_icon"
                },

                Color = new AndroidColor(unchecked((int)0xFFEDDFDC)),
                Colorized = true
            },

            Schedule =
            {
                NotifyTime = new DateTimeOffset(notificationDate)
            }
        };

        await LocalNotificationCenter.Current.Show(notification);
    }
}