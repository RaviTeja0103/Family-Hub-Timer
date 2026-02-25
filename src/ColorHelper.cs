using System;
using Tizen.NUI;

namespace FamilyHubTimer
{
    /// <summary>
    /// Color utility helper class.
    /// </summary>
    public static class ColorHelper
    {
        /// <summary>
        /// Converts hex color string to Color object.
        /// </summary>
        public static Color HexToColor(string hex)
        {
            try
            {
                if (string.IsNullOrEmpty(hex))
                    return Color.White;

                hex = hex.TrimStart('#');

                if (hex.Length == 6)
                {
                    byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
                    byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
                    byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
                    return new Color(r / 255f, g / 255f, b / 255f, 1f);
                }
                else if (hex.Length == 8)
                {
                    byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
                    byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
                    byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
                    byte a = byte.Parse(hex.Substring(6, 2), System.Globalization.NumberStyles.HexNumber);
                    return new Color(r / 255f, g / 255f, b / 255f, a / 255f);
                }
            }
            catch (Exception ex)
            {
                Tizen.Log.Error("ColorHelper", $"Error parsing hex color {hex}: {ex.Message}");
            }

            return Color.White;
        }
    }
}
