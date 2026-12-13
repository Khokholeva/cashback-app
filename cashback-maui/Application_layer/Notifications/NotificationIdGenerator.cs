using System.Security.Cryptography;
using System.Text;

namespace cashback_maui.Application_layer.Notifications;

public static class NotificationIdGenerator
{
    public static int Generate(int entityType, int entityId, int notificationType = 0)
    {
        var key = $"{entityType}{entityId}{notificationType}";
        return int.Parse(key);
    }
}