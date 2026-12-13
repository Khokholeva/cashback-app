using System.Security.Cryptography;
using System.Text;

namespace cashback_maui.Application_layer.Notifications;

public static class NotificationIdGenerator
{
    public static int Generate(string entityType, int entityId, string notificationType)
    {
        var key = $"{entityType}_{entityId}_{notificationType}";
        return int.Parse(key);
    }
}