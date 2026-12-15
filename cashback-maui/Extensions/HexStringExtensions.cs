using System;
using System.Collections.Generic;
using System.Text;

namespace cashback_maui.Extensions
{
    public static class HexStringExtensions
    {
        public static string ConvertColorToBWContrast(this string hexColor)
        {
            var actualColor = Color.FromArgb(hexColor);

            var yiq = (actualColor.Red * 299
                    + actualColor.Green * 587
                    + actualColor.Blue * 114) / 1000;

            return yiq >= 0.5
                ? Colors.Black.ToHex()
                : Colors.White.ToHex();
        }
    }
}
