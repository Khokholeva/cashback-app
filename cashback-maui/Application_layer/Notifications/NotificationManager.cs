using cashback_domain.Entities;
using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;
using Plugin.LocalNotification.Core.Models.AndroidOption;

namespace cashback_maui.Application_layer.Notifications;

public class NotificationManager : INotificationManager
{
    private const int BankCardType = 1;
    private const int DiscountCardType = 2;
    private const int PromotionType = 3;

    private const int ThreeDaysBeforeType = 1;
    private const int OneDayBeforeType = 2;

    public IReadOnlyList<int> GetNotificationIds(IBankCardEntity entity)
    {
        if (entity.Id is null)
            return Array.Empty<int>();

        return new[]
        {
            NotificationIdGenerator.Generate(BankCardType, entity.Id.Value)
        };
    }

    public IReadOnlyList<int> GetNotificationIds(IDiscountCardEntity entity)
    {
        if (entity.Id is null)
            return Array.Empty<int>();

        return new[]
        {
            NotificationIdGenerator.Generate(DiscountCardType, entity.Id.Value)
        };
    }

    public IReadOnlyList<int> GetNotificationIds(IPromotionEntity entity)
    {
        if (entity.Id is null)
            return Array.Empty<int>();

        return new[]
        {
            NotificationIdGenerator.Generate(
                PromotionType,
                entity.Id.Value,
                ThreeDaysBeforeType),

            NotificationIdGenerator.Generate(
                PromotionType,
                entity.Id.Value,
                OneDayBeforeType)
        };
    }

    public async Task ScheduleBankCardNotification(IBankCardEntity entity)
    {
        await CancelBankCardNotifications(entity);

        await ScheduleEntityNotification(
            GetNotificationIds(entity)[0],
            entity.NextNotification,
            "Напоминание выбрать категории в банке",
            $"Не забудьте выбрать категории у карты «{entity.Name}».\nБанка «{entity.Bank.Name}»");
    }

    public async Task ScheduleDiscountCardNotification(IDiscountCardEntity entity)
    {
        await CancelDiscountCardNotifications(entity);

        await ScheduleEntityNotification(
            GetNotificationIds(entity)[0],
            entity.NextNotification,
            "Напоминание выбрать категории в магазине",
            $"Не забудьте выбрать категории у дисконтной карты карты «{entity.Name}».");
    }

    public async Task SchedulePromotionNotifications(IPromotionEntity entity)
    {
        await CancelPromotionNotifications(entity);

        if (entity.Id is null || entity.ValidUntil is null || entity.IsUsed)
            return;

        var expirationDate = entity.ValidUntil.Value.Date;

        var threeDaysDate = expirationDate.AddDays(-3).AddHours(10);
        var oneDayDate = expirationDate.AddDays(-1).AddHours(10);

        var notificationIds = GetNotificationIds(entity);

        await ScheduleEntityNotification(
            notificationIds[0],
            threeDaysDate,
            "Скоро закончится промокод",
            $"Промокод «{entity.Name}» закончится через 3 дня.");

        await ScheduleEntityNotification(
            notificationIds[1],
            oneDayDate,
            "Промокод заканчивается завтра",
            $"Промокод «{entity.Name}» закончится завтра.");
    }

    public Task CancelBankCardNotifications(IBankCardEntity entity)
    {
        return CancelEntityNotifications(GetNotificationIds(entity));
    }

    public Task CancelDiscountCardNotifications(IDiscountCardEntity entity)
    {
        return CancelEntityNotifications(GetNotificationIds(entity));
    }

    public Task CancelPromotionNotifications(IPromotionEntity entity)
    {
        return CancelEntityNotifications(GetNotificationIds(entity));
    }

    private async Task ScheduleEntityNotification(
        int notificationId,
        DateTime? notificationDate,
        string title,
        string description)
    {
        if (notificationDate is null)
            return;

        var date = notificationDate.Value;

        if (date <= DateTime.Now)
            return;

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
                Color = new AndroidColor("notification_color"),
                Colorized = true
            },

            Schedule =
            {
                NotifyTime = new DateTimeOffset(date)
            }
        };

        await LocalNotificationCenter.Current.Show(notification);
    }

    private Task CancelEntityNotifications(IReadOnlyList<int> notificationIds)
    {
        foreach (var notificationId in notificationIds)
            LocalNotificationCenter.Current.Cancel(notificationId);

        return Task.CompletedTask;
    }

    public DateTime AddOneMonth(DateTime date)
    {
        return date.AddMonths(1);
    }

    public async Task ScheduleNotificationForNextMonth(
        DateTime notificationDate,
        int notificationId,
        string title,
        string description)
    {
        var nextDate = AddOneMonth(notificationDate);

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
                Color = new AndroidColor("notification_color"),
                Colorized = true
            },

            Schedule =
            {
                NotifyTime = new DateTimeOffset(nextDate)
            }
        };

        await LocalNotificationCenter.Current.Show(notification);
    }
}