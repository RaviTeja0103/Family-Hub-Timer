using System;
using System.Collections.Generic;

namespace FamilyHubTimer
{
    /// <summary>
    /// Represents a single countdown timer.
    /// </summary>
    public class TimerModel
    {
        /// <summary>
        /// Unique identifier for this timer.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Timer name/label.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Total duration in seconds.
        /// </summary>
        public int TotalSeconds { get; set; }

        /// <summary>
        /// Remaining seconds on the timer.
        /// </summary>
        public int RemainingSeconds { get; set; }

        /// <summary>
        /// Current state of the timer.
        /// </summary>
        public TimerState State { get; set; }

        /// <summary>
        /// Timestamp when the timer was started.
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// Timestamp when the timer was paused (if applicable).
        /// </summary>
        public DateTime? PauseTime { get; set; }

        /// <summary>
        /// Creation timestamp.
        /// </summary>
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// Time elapsed in milliseconds (for progress tracking).
        /// </summary>
        public long ElapsedMilliseconds { get; set; }

        /// <summary>
        /// Initializes a new timer instance.
        /// </summary>
        public TimerModel(string name, int durationSeconds)
        {
            Id = Constants.TimerIdPrefix + Guid.NewGuid().ToString().Substring(0, 8);
            Name = name ?? "Timer";
            TotalSeconds = durationSeconds;
            RemainingSeconds = durationSeconds;
            State = TimerState.Ready;
            CreatedTime = DateTime.Now;
            ElapsedMilliseconds = 0;
        }

        /// <summary>
        /// Gets the formatted time string (MM:SS or HH:MM:SS).
        /// </summary>
        public string FormattedTime
        {
            get
            {
                int hours = RemainingSeconds / 3600;
                int minutes = (RemainingSeconds % 3600) / 60;
                int seconds = RemainingSeconds % 60;

                if (hours > 0)
                {
                    return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
                }
                return $"{minutes:D2}:{seconds:D2}";
            }
        }

        /// <summary>
        /// Gets the total formatted time string.
        /// </summary>
        public string TotalFormattedTime
        {
            get
            {
                int hours = TotalSeconds / 3600;
                int minutes = (TotalSeconds % 3600) / 60;
                int seconds = TotalSeconds % 60;

                if (hours > 0)
                {
                    return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
                }
                return $"{minutes:D2}:{seconds:D2}";
            }
        }

        /// <summary>
        /// Gets the progress percentage (0-100).
        /// </summary>
        public float ProgressPercentage
        {
            get
            {
                if (TotalSeconds == 0)
                    return 0;
                return (float)(TotalSeconds - RemainingSeconds) / TotalSeconds * 100f;
            }
        }

        /// <summary>
        /// Checks if the timer has completed.
        /// </summary>
        public bool IsCompleted => RemainingSeconds <= 0;

        /// <summary>
        /// Checks if the timer is currently running.
        /// </summary>
        public bool IsRunning => State == TimerState.Running;

        /// <summary>
        /// Checks if the timer is paused.
        /// </summary>
        public bool IsPaused => State == TimerState.Paused;

        /// <summary>
        /// Converts the timer to a serializable dictionary.
        /// </summary>
        public Dictionary<string, object> ToDict()
        {
            return new Dictionary<string, object>
            {
                { "id", Id },
                { "name", Name },
                { "totalSeconds", TotalSeconds },
                { "remainingSeconds", RemainingSeconds },
                { "state", State.ToString() },
                { "startTime", StartTime?.ToString("O") },
                { "pauseTime", PauseTime?.ToString("O") },
                { "createdTime", CreatedTime.ToString("O") },
                { "elapsedMilliseconds", ElapsedMilliseconds }
            };
        }

        /// <summary>
        /// Creates a TimerModel from a serialized dictionary.
        /// </summary>
        public static TimerModel FromDict(Dictionary<string, object> dict)
        {
            var timer = new TimerModel(dict["name"].ToString(), (int)dict["totalSeconds"]);
            timer.Id = dict["id"].ToString();
            timer.RemainingSeconds = (int)dict["remainingSeconds"];
            if (Enum.TryParse(dict["state"].ToString(), out TimerState state))
                timer.State = state;

            if (dict.ContainsKey("startTime") && dict["startTime"] != null)
                timer.StartTime = DateTime.Parse(dict["startTime"].ToString());

            if (dict.ContainsKey("pauseTime") && dict["pauseTime"] != null)
                timer.PauseTime = DateTime.Parse(dict["pauseTime"].ToString());

            if (dict.ContainsKey("createdTime"))
                timer.CreatedTime = DateTime.Parse(dict["createdTime"].ToString());

            if (dict.ContainsKey("elapsedMilliseconds"))
                timer.ElapsedMilliseconds = (long)dict["elapsedMilliseconds"];

            return timer;
        }
    }

    /// <summary>
    /// Timer state enumeration.
    /// </summary>
    public enum TimerState
    {
        Ready,
        Running,
        Paused,
        Completed,
        Cancelled
    }
}
