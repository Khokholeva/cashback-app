using System;
using System.Collections.Generic;
using System.Text;

namespace cashback_maui.Extensions
{
    public static class VisualTreeExtensions
    {
        public static T FindParent<T>(this Element element) where T : Element
        {
            while (element != null)
            {
                if (element is T parent)
                    return parent;
                element = element.Parent;
            }
            return null;
        }

        public static async Task<bool> RequestNotificationPermissionAsync()
        {

            if (OperatingSystem.IsAndroidVersionAtLeast(33))
            {
                var status = await Permissions.CheckStatusAsync<Permissions.PostNotifications>();
                if (status != PermissionStatus.Granted)
                    await Permissions.RequestAsync<Permissions.PostNotifications>();
                return await Permissions.CheckStatusAsync<Permissions.PostNotifications>() == PermissionStatus.Granted;
            }

            return false;
        }
    }
}
