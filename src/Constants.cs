namespace FamilyHubTimer
{
    /// <summary>
    /// Application-wide constants and configuration values.
    /// </summary>
    public static class Constants
    {
        // Screen dimensions for 21.5" FHD Family Hub display
        public const int ScreenWidth = 1920;
        public const int ScreenHeight = 1080;

        // Colors
        public const string ColorPrimaryBlue = "#6366F1";
        public const string ColorDarkBackground = "#1A1A1A";
        public const string ColorText = "#FFFFFF";
        public const string ColorTextSecondary = "#999999";
        public const string ColorBorder = "#333333";
        public const string ColorButtonRed = "#FF4444";
        public const string ColorProgressBlue = "#6366F1";

        // Typography
        public const int FontSizeDisplay = 80;
        public const int FontSizeTitle = 36;
        public const int FontSizeLabel = 24;
        public const int FontSizeSmall = 18;

        // UI Dimensions
        public const int TouchMinimumSize = 80;
        public const int TimerCardWidth = 420;
        public const int TimerCardHeight = 200;
        public const int ButtonHeight = 60;
        public const int ButtonWidth = 200;
        public const int BorderRadius = 20;
        public const int CircularProgressRadius = 250;

        // Timer Logic
        public const int MinTimerSeconds = 1;
        public const int MaxTimerSeconds = 359999; // 99:59:59
        public const int TimerTickInterval = 100; // milliseconds
        public const string TimerStorageKey = "FamilyHubTimers";
        public const string TimerIdPrefix = "timer_";

        // Preset Durations (in seconds)
        public const int PresetDuration1 = 600;   // 10 minutes
        public const int PresetDuration2 = 900;   // 15 minutes
        public const int PresetDuration3 = 1800;  // 30 minutes

        // Margins and Padding
        public const int MarginLarge = 40;
        public const int MarginMedium = 20;
        public const int MarginSmall = 10;
        public const int PaddingLarge = 30;
        public const int PaddingMedium = 20;
        public const int PaddingSmall = 10;

        // Animation durations
        public const uint AnimationDuration = 300;
    }
}
