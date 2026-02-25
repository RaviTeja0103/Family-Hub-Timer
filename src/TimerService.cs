using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tizen;

namespace FamilyHubTimer
{
    /// <summary>
    /// Manages timer lifecycle, ticking, and persistence.
    /// </summary>
    public class TimerService
    {
        private static readonly string LogTag = "FamilyHubTimer";
        private List<TimerModel> _activeTimers;
        private System.Timers.Timer _tickTimer;
        private readonly StorageService _storageService;

        /// <summary>
        /// Event fired when a timer tick occurs.
        /// </summary>
        public event EventHandler<TimerTickEventArgs> TimerTicked;

        /// <summary>
        /// Event fired when a timer completes.
        /// </summary>
        public event EventHandler<TimerCompletedEventArgs> TimerCompleted;

        /// <summary>
        /// Event fired when timers list changes.
        /// </summary>
        public event EventHandler<EventArgs> TimersChanged;

        public TimerService()
        {
            _activeTimers = new List<TimerModel>();
            _storageService = new StorageService();
            InitializeTickTimer();
        }

        /// <summary>
        /// Initializes the tick timer.
        /// </summary>
        private void InitializeTickTimer()
        {
            _tickTimer = new System.Timers.Timer(Constants.TimerTickInterval);
            _tickTimer.Elapsed += (s, e) => ProcessTimerTicks();
            _tickTimer.AutoReset = true;
        }

        /// <summary>
        /// Gets all active timers.
        /// </summary>
        public List<TimerModel> GetActiveTimers()
        {
            return _activeTimers.ToList();
        }

        /// <summary>
        /// Creates and adds a new timer.
        /// </summary>
        public TimerModel CreateTimer(string name, int durationSeconds)
        {
            try
            {
                if (durationSeconds < Constants.MinTimerSeconds || durationSeconds > Constants.MaxTimerSeconds)
                {
                    Log.Error(LogTag, $"Invalid duration: {durationSeconds}");
                    return null;
                }

                var timer = new TimerModel(name, durationSeconds);
                _activeTimers.Add(timer);
                SaveTimers();
                TimersChanged?.Invoke(this, EventArgs.Empty);

                Log.Info(LogTag, $"Created timer: {timer.Id} - {name} ({durationSeconds}s)");
                return timer;
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to create timer: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Starts a timer.
        /// </summary>
        public bool StartTimer(string timerId)
        {
            try
            {
                var timer = _activeTimers.FirstOrDefault(t => t.Id == timerId);
                if (timer == null)
                {
                    Log.Error(LogTag, $"Timer not found: {timerId}");
                    return false;
                }

                if (timer.IsCompleted)
                {
                    Log.Warn(LogTag, $"Timer already completed: {timerId}");
                    return false;
                }

                timer.State = TimerState.Running;
                timer.StartTime = DateTime.Now;

                if (!_tickTimer.Enabled)
                {
                    _tickTimer.Start();
                }

                SaveTimers();
                TimersChanged?.Invoke(this, EventArgs.Empty);
                Log.Info(LogTag, $"Started timer: {timerId}");
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to start timer: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Pauses a timer.
        /// </summary>
        public bool PauseTimer(string timerId)
        {
            try
            {
                var timer = _activeTimers.FirstOrDefault(t => t.Id == timerId);
                if (timer == null || !timer.IsRunning)
                {
                    Log.Error(LogTag, $"Cannot pause timer: {timerId}");
                    return false;
                }

                timer.State = TimerState.Paused;
                timer.PauseTime = DateTime.Now;
                SaveTimers();
                TimersChanged?.Invoke(this, EventArgs.Empty);
                Log.Info(LogTag, $"Paused timer: {timerId}");
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to pause timer: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Resumes a paused timer.
        /// </summary>
        public bool ResumeTimer(string timerId)
        {
            try
            {
                var timer = _activeTimers.FirstOrDefault(t => t.Id == timerId);
                if (timer == null || !timer.IsPaused)
                {
                    Log.Error(LogTag, $"Cannot resume timer: {timerId}");
                    return false;
                }

                timer.State = TimerState.Running;
                timer.StartTime = DateTime.Now;
                SaveTimers();
                TimersChanged?.Invoke(this, EventArgs.Empty);
                Log.Info(LogTag, $"Resumed timer: {timerId}");
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to resume timer: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Resets a timer to its initial state.
        /// </summary>
        public bool ResetTimer(string timerId)
        {
            try
            {
                var timer = _activeTimers.FirstOrDefault(t => t.Id == timerId);
                if (timer == null)
                {
                    Log.Error(LogTag, $"Timer not found: {timerId}");
                    return false;
                }

                timer.State = TimerState.Ready;
                timer.RemainingSeconds = timer.TotalSeconds;
                timer.ElapsedMilliseconds = 0;
                timer.StartTime = null;
                timer.PauseTime = null;
                SaveTimers();
                TimersChanged?.Invoke(this, EventArgs.Empty);
                Log.Info(LogTag, $"Reset timer: {timerId}");
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to reset timer: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Removes a timer.
        /// </summary>
        public bool RemoveTimer(string timerId)
        {
            try
            {
                var timer = _activeTimers.FirstOrDefault(t => t.Id == timerId);
                if (timer == null)
                {
                    Log.Error(LogTag, $"Timer not found: {timerId}");
                    return false;
                }

                _activeTimers.Remove(timer);
                SaveTimers();
                TimersChanged?.Invoke(this, EventArgs.Empty);
                Log.Info(LogTag, $"Removed timer: {timerId}");

                // Stop tick timer if no timers are running
                if (!_activeTimers.Any(t => t.IsRunning))
                {
                    _tickTimer.Stop();
                }

                return true;
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to remove timer: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Processes timer ticks and updates remaining time.
        /// </summary>
        private void ProcessTimerTicks()
        {
            try
            {
                bool anyRunning = false;
                List<TimerModel> completedTimers = new List<TimerModel>();

                foreach (var timer in _activeTimers)
                {
                    if (!timer.IsRunning)
                        continue;

                    anyRunning = true;

                    if (timer.StartTime.HasValue)
                    {
                        long elapsedMs = (long)(DateTime.Now - timer.StartTime.Value).TotalMilliseconds;
                        timer.ElapsedMilliseconds = elapsedMs;

                        int newRemaining = Math.Max(0, timer.TotalSeconds - (int)(elapsedMs / 1000));
                        if (newRemaining != timer.RemainingSeconds)
                        {
                            timer.RemainingSeconds = newRemaining;
                            TimerTicked?.Invoke(this, new TimerTickEventArgs { TimerId = timer.Id });
                        }

                        if (timer.IsCompleted && timer.State == TimerState.Running)
                        {
                            timer.State = TimerState.Completed;
                            completedTimers.Add(timer);
                        }
                    }
                }

                // Process completed timers
                foreach (var timer in completedTimers)
                {
                    SaveTimers();
                    TimerCompleted?.Invoke(this, new TimerCompletedEventArgs { TimerId = timer.Id, TimerName = timer.Name });
                    Log.Info(LogTag, $"Timer completed: {timer.Id} - {timer.Name}");
                }

                if (anyRunning && completedTimers.Count > 0)
                {
                    TimersChanged?.Invoke(this, EventArgs.Empty);
                }

                // Stop tick timer if no timers are running
                if (!anyRunning)
                {
                    _tickTimer.Stop();
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error processing timer ticks: {ex.Message}");
            }
        }

        /// <summary>
        /// Loads timers from persistent storage.
        /// </summary>
        public bool LoadTimers()
        {
            try
            {
                _activeTimers = _storageService.LoadTimers();
                Log.Info(LogTag, $"Loaded {_activeTimers.Count} timers from storage");
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to load timers: {ex.Message}");
                _activeTimers = new List<TimerModel>();
                return false;
            }
        }

        /// <summary>
        /// Saves timers to persistent storage.
        /// </summary>
        private void SaveTimers()
        {
            try
            {
                _storageService.SaveTimers(_activeTimers);
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to save timers: {ex.Message}");
            }
        }

        /// <summary>
        /// Clears all timers.
        /// </summary>
        public void ClearAllTimers()
        {
            try
            {
                _activeTimers.Clear();
                SaveTimers();
                _tickTimer.Stop();
                TimersChanged?.Invoke(this, EventArgs.Empty);
                Log.Info(LogTag, "Cleared all timers");
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Failed to clear timers: {ex.Message}");
            }
        }

        /// <summary>
        /// Disposes the service.
        /// </summary>
        public void Dispose()
        {
            try
            {
                _tickTimer?.Stop();
                _tickTimer?.Dispose();
                SaveTimers();
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error disposing TimerService: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Event arguments for timer tick.
    /// </summary>
    public class TimerTickEventArgs : EventArgs
    {
        public string TimerId { get; set; }
    }

    /// <summary>
    /// Event arguments for timer completion.
    /// </summary>
    public class TimerCompletedEventArgs : EventArgs
    {
        public string TimerId { get; set; }
        public string TimerName { get; set; }
    }
}
