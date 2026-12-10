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
    }
}
