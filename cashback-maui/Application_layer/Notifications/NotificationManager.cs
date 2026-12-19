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

    private readonly IBankCardLocalRepository _bankCardRepo;
    private readonly IDiscountCardLocalRepository _discountCardRepo;
    private readonly IPromotionLocalRepository _promotionRepo;

    public NotificationManager(IBankCardLocalRepository bankCardRepo, IDiscountCardLocalRepository discountCardRepo, IPromotionLocalRepository promotionRepo)
    {
        _bankCardRepo = bankCardRepo;
        _discountCardRepo = discountCardRepo;
        _promotionRepo = promotionRepo;
    }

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

    private DateTime CalculateNextCardNotificationDate(int selectedDay, TimeSpan selectedTime)
    {
        var now = DateTime.Now;

        var year = now.Year;
        var month = now.Month;

        var daysInMonth = DateTime.DaysInMonth(year, month);
        var day = Math.Min(selectedDay, daysInMonth);

        var targetDate = new DateTime(
            year,
            month,
            day,
            selectedTime.Hours,
            selectedTime.Minutes,
            0
        );

        if (targetDate <= now)
        {
            var nextMonth = now.AddMonths(1);

            year = nextMonth.Year;
            month = nextMonth.Month;

            daysInMonth = DateTime.DaysInMonth(year, month);
            day = Math.Min(selectedDay, daysInMonth);

            targetDate = new DateTime(
                year,
                month,
                day,
                selectedTime.Hours,
                selectedTime.Minutes,
                0
            );
        }

        return targetDate;
    }

    public async Task ScheduleBankCardNotification(IBankCardEntity entity)
    {
        await CancelBankCardNotifications(entity);
        var ids = GetNotificationIds(entity);
        if (ids.Count == 0) return;

        if (entity.NotificationDay is not int day || entity.NotificationTime is not TimeSpan time)
            return;

        await ScheduleEntityNotification(
            ids[0],
            CalculateNextCardNotificationDate(day, time),
            "Напоминание выбрать категории в банке",
            $"Не забудьте выбрать категории у карты «{entity.Name}» банка «{entity.Bank.Name}»",
            $"bankcard;{entity.Id.Value}");
    }

    public async Task ScheduleDiscountCardNotification(IDiscountCardEntity entity)
    {
        await CancelDiscountCardNotifications(entity);

        var ids = GetNotificationIds(entity);
        if (ids.Count == 0) return;

        if (entity.NotificationDay is not int day || entity.NotificationTime is not TimeSpan time)
            return;

        await ScheduleEntityNotification(
            ids[0],
            CalculateNextCardNotificationDate(day, time),
            "Напоминание выбрать категории в магазине",
            $"Не забудьте выбрать категории у дисконтной карты «{entity.Name}».",
            $"discountcard;{entity.Id.Value}");
    }

    public async Task SchedulePromotionNotifications(IPromotionEntity entity)
    {
        await CancelPromotionNotifications(entity);

        if (entity.Id is null ||
            entity.ValidUntil is null ||
            entity.IsUsed ||
            !entity.AreNotificationsEnabled)
        {
            return;
        }

        // Берём только календарную дату, без сохранённого времени.
        var expirationDate = entity.ValidUntil.Value.Date;

        // Уведомления назначаются ровно на 00:00.
        var threeDaysDate = expirationDate.AddDays(-3);
        var oneDayDate = expirationDate.AddDays(-1);

        var notificationIds = GetNotificationIds(entity);

        await ScheduleEntityNotification(
            notificationIds[0],
            threeDaysDate,
            "Скоро закончится промокод",
            $"Промокод «{entity.Name}» закончится через 3 дня.",
            $"promocode;{entity.Id.Value}");

        await ScheduleEntityNotification(
            notificationIds[1],
            oneDayDate,
            "Промокод заканчивается завтра",
            $"Промокод «{entity.Name}» закончится завтра.",
            $"promocode;{entity.Id.Value}");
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
        string description,
        string returningData)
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
            ReturningData = returningData,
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
                NotifyTime = new DateTimeOffset(date, TimeZoneInfo.Local.GetUtcOffset(date))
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

    public async Task RescheduleAllNotificationsAsync()
    {

        // Не вижу смысла в Parallel.For: всё равно придётся делать лок на LocalNotificationCenter и будет выполняться по одной операции за раз
        await foreach (var entity in _bankCardRepo.GetAllEntriesAsync())
        {
            var temp = entity;
            await ScheduleBankCardNotification(temp);
        }

        await foreach (var entity in _discountCardRepo.GetAllEntriesAsync())
        {
            var temp = entity;
            await ScheduleDiscountCardNotification(temp);
        }

        await foreach (var entity in _promotionRepo.GetAllEntriesAsync())
        {
            var temp = entity;
            await SchedulePromotionNotifications(temp);
        }

    }
}