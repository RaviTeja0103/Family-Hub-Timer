using System;
using System.Collections.Generic;
using Tizen;
using Tizen.NUI;
using Tizen.NUI.BaseComponents;
using Tizen.NUI.Components;

namespace FamilyHubTimer
{
    /// <summary>
    /// Main UI page for the Family Hub Timer application.
    /// </summary>
    public class MainPage : View
    {
        private static readonly string LogTag = "FamilyHubTimer.UI";

        private TimerService _timerService;
        private View _mainContainer;
        private View _timersContainer;
        private View _addTimerPanel;
        private Dictionary<string, TimerCardView> _timerCards;
        private bool _showingAddPanel;

        // Timer creation UI
        private TextLabel _hoursLabel;
        private TextLabel _minutesLabel;
        private TextLabel _secondsLabel;
        private TextLabel _timeDisplay;
        private int _selectedHours;
        private int _selectedMinutes;
        private int _selectedSeconds;

        public MainPage()
        {
            _timerCards = new Dictionary<string, TimerCardView>();
            _timerService = new TimerService();
            _showingAddPanel = false;

            InitializeUI();
            SubscribeToEvents();
            LoadAndDisplayTimers();
        }

        /// <summary>
        /// Initializes the user interface.
        /// </summary>
        private void InitializeUI()
        {
            try
            {
                Size = new Size(Constants.ScreenWidth, Constants.ScreenHeight);
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorDarkBackground);

                // Main container
                _mainContainer = new View
                {
                    Size = new Size(Constants.ScreenWidth, Constants.ScreenHeight),
                    BackgroundColor = ColorHelper.HexToColor(Constants.ColorDarkBackground)
                };

                // Top bar with title and add button
                var topBar = CreateTopBar();
                _mainContainer.Add(topBar);

                // Timers container
                _timersContainer = new View
                {
                    Position = new Position(Constants.MarginLarge, 100),
                    Size = new Size(Constants.ScreenWidth - Constants.MarginLarge * 2, 
                                   Constants.ScreenHeight - 300),
                    BackgroundColor = ColorHelper.HexToColor(Constants.ColorDarkBackground)
                };
                _mainContainer.Add(_timersContainer);

                // Add timer panel (hidden by default)
                _addTimerPanel = CreateAddTimerPanel();
                _mainContainer.Add(_addTimerPanel);

                Add(_mainContainer);
                Log.Info(LogTag, "UI initialized successfully");
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error initializing UI: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates the top navigation bar.
        /// </summary>
        private View CreateTopBar()
        {
            var topBar = new View
            {
                Position = new Position(0, 0),
                Size = new Size(Constants.ScreenWidth, 80),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorBorder)
            };

            var titleLabel = new TextLabel
            {
                Text = "Timers",
                PointSize = Constants.FontSizeTitle,
                TextColor = ColorHelper.HexToColor(Constants.ColorText),
                Position = new Position(Constants.PaddingLarge, Constants.PaddingMedium),
                Size = new Size(Constants.ScreenWidth - 200, 60)
            };

            var addButton = new Button
            {
                Text = "+",
                Position = new Position(Constants.ScreenWidth - 120, 10),
                Size = new Size(80, 60),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorProgressBlue),
                TextColor = ColorHelper.HexToColor(Constants.ColorText)
            };
            addButton.Clicked += OnAddTimerButtonClicked;

            topBar.Add(titleLabel);
            topBar.Add(addButton);

            return topBar;
        }

        /// <summary>
        /// Creates the add timer panel.
        /// </summary>
        private View CreateAddTimerPanel()
        {
            var panel = new View
            {
                Position = new Position(Constants.MarginLarge, 150),
                Size = new Size(Constants.ScreenWidth - Constants.MarginLarge * 2, 800),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorBorder),
                CornerRadius = Constants.BorderRadius
            };

            // Title
            var titleLabel = new TextLabel
            {
                Text = "Create New Timer",
                PointSize = Constants.FontSizeLabel,
                TextColor = ColorHelper.HexToColor(Constants.ColorText),
                Position = new Position(Constants.PaddingLarge, Constants.PaddingLarge),
                Size = new Size(Constants.ScreenWidth - Constants.MarginLarge * 4, 40)
            };
            panel.Add(titleLabel);

            // Time display
            _timeDisplay = new TextLabel
            {
                Text = "00:00:00",
                PointSize = Constants.FontSizeDisplay,
                TextColor = ColorHelper.HexToColor(Constants.ColorText),
                Position = new Position(Constants.PaddingLarge, 80),
                Size = new Size(Constants.ScreenWidth - Constants.MarginLarge * 4, 100),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            panel.Add(_timeDisplay);

            int yPos = 200;
            const int controlHeight = 80;
            const int spacing = 30;

            // Hours control
            var hoursLabel = new TextLabel
            {
                Text = "Hours: 0",
                PointSize = Constants.FontSizeLabel,
                TextColor = ColorHelper.HexToColor(Constants.ColorText),
                Position = new Position(Constants.PaddingLarge, yPos),
                Size = new Size(200, controlHeight)
            };
            _hoursLabel = hoursLabel;
            panel.Add(hoursLabel);

            var hoursInc = new Button
            {
                Text = "+",
                Position = new Position(250, yPos),
                Size = new Size(60, controlHeight),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorProgressBlue)
            };
            hoursInc.Clicked += (s, e) => OnTimeIncrement("hours");
            panel.Add(hoursInc);

            var hoursDec = new Button
            {
                Text = "-",
                Position = new Position(320, yPos),
                Size = new Size(60, controlHeight),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorButtonRed)
            };
            hoursDec.Clicked += (s, e) => OnTimeDecrement("hours");
            panel.Add(hoursDec);

            yPos += controlHeight + spacing;

            // Minutes control
            var minutesLabel = new TextLabel
            {
                Text = "Minutes: 0",
                PointSize = Constants.FontSizeLabel,
                TextColor = ColorHelper.HexToColor(Constants.ColorText),
                Position = new Position(Constants.PaddingLarge, yPos),
                Size = new Size(200, controlHeight)
            };
            _minutesLabel = minutesLabel;
            panel.Add(minutesLabel);

            var minutesInc = new Button
            {
                Text = "+",
                Position = new Position(250, yPos),
                Size = new Size(60, controlHeight),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorProgressBlue)
            };
            minutesInc.Clicked += (s, e) => OnTimeIncrement("minutes");
            panel.Add(minutesInc);

            var minutesDec = new Button
            {
                Text = "-",
                Position = new Position(320, yPos),
                Size = new Size(60, controlHeight),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorButtonRed)
            };
            minutesDec.Clicked += (s, e) => OnTimeDecrement("minutes");
            panel.Add(minutesDec);

            yPos += controlHeight + spacing;

            // Seconds control
            var secondsLabel = new TextLabel
            {
                Text = "Seconds: 0",
                PointSize = Constants.FontSizeLabel,
                TextColor = ColorHelper.HexToColor(Constants.ColorText),
                Position = new Position(Constants.PaddingLarge, yPos),
                Size = new Size(200, controlHeight)
            };
            _secondsLabel = secondsLabel;
            panel.Add(secondsLabel);

            var secondsInc = new Button
            {
                Text = "+",
                Position = new Position(250, yPos),
                Size = new Size(60, controlHeight),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorProgressBlue)
            };
            secondsInc.Clicked += (s, e) => OnTimeIncrement("seconds");
            panel.Add(secondsInc);

            var secondsDec = new Button
            {
                Text = "-",
                Position = new Position(320, yPos),
                Size = new Size(60, controlHeight),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorButtonRed)
            };
            secondsDec.Clicked += (s, e) => OnTimeDecrement("seconds");
            panel.Add(secondsDec);

            yPos += controlHeight + spacing + 20;

            // Preset buttons
            var preset1 = new Button
            {
                Text = "10 min",
                Position = new Position(Constants.PaddingLarge, yPos),
                Size = new Size(140, 60),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorProgressBlue)
            };
            preset1.Clicked += (s, e) => SetPresetTimer(600);
            panel.Add(preset1);

            var preset2 = new Button
            {
                Text = "15 min",
                Position = new Position(160, yPos),
                Size = new Size(140, 60),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorProgressBlue)
            };
            preset2.Clicked += (s, e) => SetPresetTimer(900);
            panel.Add(preset2);

            var preset3 = new Button
            {
                Text = "30 min",
                Position = new Position(310, yPos),
                Size = new Size(140, 60),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorProgressBlue)
            };
            preset3.Clicked += (s, e) => SetPresetTimer(1800);
            panel.Add(preset3);

            yPos += 80;

            // Control buttons
            var cancelBtn = new Button
            {
                Text = "Cancel",
                Position = new Position(Constants.PaddingLarge, yPos),
                Size = new Size(Constants.ButtonWidth, Constants.ButtonHeight),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorButtonRed)
            };
            cancelBtn.Clicked += OnCancelAddTimerClicked;
            panel.Add(cancelBtn);

            var startBtn = new Button
            {
                Text = "Start",
                Position = new Position(Constants.PaddingLarge + Constants.ButtonWidth + Constants.MarginMedium, yPos),
                Size = new Size(Constants.ButtonWidth, Constants.ButtonHeight),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorProgressBlue)
            };
            startBtn.Clicked += OnStartNewTimerClicked;
            panel.Add(startBtn);

            panel.Opacity = 0; panel.Sensitive = false;
            return panel;
        }

        /// <summary>
        /// Loads and displays all active timers.
        /// </summary>
        private void LoadAndDisplayTimers()
        {
            try
            {
                _timerService.LoadTimers();
                var timers = _timerService.GetActiveTimers();

                int xPos = 0;
                int yPos = 0;
                const int cardsPerRow = 2;
                int cardIndex = 0;

                foreach (var timer in timers)
                {
                    var card = new TimerCardView(timer, _timerService)
                    {
                        Position = new Position(xPos, yPos)
                    };
                    _timerCards[timer.Id] = card;
                    _timersContainer.Add(card);
                    
                    cardIndex++;
                    xPos += Constants.TimerCardWidth + Constants.MarginLarge;

                    if (cardIndex % cardsPerRow == 0)
                    {
                        xPos = 0;
                        yPos += Constants.TimerCardHeight + Constants.MarginLarge;
                    }
                }

                Log.Info(LogTag, $"Loaded and displayed {timers.Count} timers");
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error loading timers: {ex.Message}");
            }
        }

        /// <summary>
        /// Adds a timer card to the UI.
        /// </summary>
        private void AddTimerCard(TimerModel timer)
        {
            try
            {
                var card = new TimerCardView(timer, _timerService)
                {
                    Position = new Position(0, 0)
                };
                _timerCards[timer.Id] = card;
                _timersContainer.Add(card);

                Log.Info(LogTag, $"Added timer card: {timer.Id}");
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error adding timer card: {ex.Message}");
            }
        }

        /// <summary>
        /// Removes a timer card from the UI.
        /// </summary>
        private void RemoveTimerCard(string timerId)
        {
            try
            {
                if (_timerCards.TryGetValue(timerId, out var card))
                {
                    _timersContainer.Remove(card);
                    _timerCards.Remove(timerId);
                    card.CleanUp();
                    Log.Info(LogTag, $"Removed timer card: {timerId}");
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error removing timer card: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates the time display in the add timer panel.
        /// </summary>
        private void UpdateTimeDisplay()
        {
            if (_timeDisplay != null)
            {
                _timeDisplay.Text = $"{_selectedHours:D2}:{_selectedMinutes:D2}:{_selectedSeconds:D2}";
            }

            if (_hoursLabel != null)
                _hoursLabel.Text = $"Hours: {_selectedHours}";
            if (_minutesLabel != null)
                _minutesLabel.Text = $"Minutes: {_selectedMinutes}";
            if (_secondsLabel != null)
                _secondsLabel.Text = $"Seconds: {_selectedSeconds}";
        }

        /// <summary>
        /// Subscribes to timer service events.
        /// </summary>
        private void SubscribeToEvents()
        {
            try
            {
                _timerService.TimerTicked += OnTimerTicked;
                _timerService.TimerCompleted += OnTimerCompleted;
                _timerService.TimersChanged += OnTimersChanged;

                Log.Info(LogTag, "Subscribed to timer service events");
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error subscribing to events: {ex.Message}");
            }
        }

        // Event handlers

        private void OnAddTimerButtonClicked(object sender, ClickedEventArgs e)
        {
            try
            {
                _showingAddPanel = !_showingAddPanel;
                _addTimerPanel.Opacity = _showingAddPanel ? 1f : 0f; _addTimerPanel.Sensitive = _showingAddPanel;
                Log.Info(LogTag, $"Add timer panel toggled: {_showingAddPanel}");
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error toggling add panel: {ex.Message}");
            }
        }

        private void OnCancelAddTimerClicked(object sender, ClickedEventArgs e)
        {
            try
            {
                _showingAddPanel = false;
                _addTimerPanel.Opacity = 0; _addTimerPanel.Sensitive = false;
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error canceling add timer: {ex.Message}");
            }
        }

        private void OnStartNewTimerClicked(object sender, ClickedEventArgs e)
        {
            try
            {
                int totalSeconds = _selectedHours * 3600 + _selectedMinutes * 60 + _selectedSeconds;

                if (totalSeconds <= 0)
                {
                    Log.Warn(LogTag, "Invalid timer duration");
                    return;
                }

                var timer = _timerService.CreateTimer("Timer", totalSeconds);
                if (timer != null)
                {
                    _timerService.StartTimer(timer.Id);
                    AddTimerCard(timer);

                    _showingAddPanel = false;
                    _addTimerPanel.Opacity = 0; _addTimerPanel.Sensitive = false;
                    _selectedHours = 0;
                    _selectedMinutes = 0;
                    _selectedSeconds = 0;
                    UpdateTimeDisplay();

                    Log.Info(LogTag, $"Started new timer: {totalSeconds}s");
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error starting new timer: {ex.Message}");
            }
        }

        private void OnPresetButtonClicked(object sender, ClickedEventArgs e)
        {
            // Handled in preset button creation
        }

        private void OnTimeIncrement(string type)
        {
            try
            {
                switch (type)
                {
                    case "hours":
                        if (_selectedHours < 99) _selectedHours++;
                        break;
                    case "minutes":
                        if (_selectedMinutes < 59) _selectedMinutes++;
                        break;
                    case "seconds":
                        if (_selectedSeconds < 59) _selectedSeconds++;
                        break;
                }
                UpdateTimeDisplay();
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error incrementing time: {ex.Message}");
            }
        }

        private void OnTimeDecrement(string type)
        {
            try
            {
                switch (type)
                {
                    case "hours":
                        if (_selectedHours > 0) _selectedHours--;
                        break;
                    case "minutes":
                        if (_selectedMinutes > 0) _selectedMinutes--;
                        break;
                    case "seconds":
                        if (_selectedSeconds > 0) _selectedSeconds--;
                        break;
                }
                UpdateTimeDisplay();
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error decrementing time: {ex.Message}");
            }
        }

        private void SetPresetTimer(int seconds)
        {
            try
            {
                _selectedHours = seconds / 3600;
                _selectedMinutes = (seconds % 3600) / 60;
                _selectedSeconds = seconds % 60;
                UpdateTimeDisplay();
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error setting preset timer: {ex.Message}");
            }
        }

        private void OnTimerTicked(object sender, TimerTickEventArgs e)
        {
            try
            {
                if (_timerCards.TryGetValue(e.TimerId, out var card))
                {
                    card.UpdateDisplay();
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error on timer tick: {ex.Message}");
            }
        }

        private void OnTimerCompleted(object sender, TimerCompletedEventArgs e)
        {
            try
            {
                Log.Info(LogTag, $"Timer completed: {e.TimerName}");
                // Play alert sound and show notification
                // For now, just show it completed
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error on timer completed: {ex.Message}");
            }
        }

        private void OnTimersChanged(object sender, EventArgs e)
        {
            try
            {
                // Refresh UI
                Log.Info(LogTag, "Timers changed, refreshing UI");
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error on timers changed: {ex.Message}");
            }
        }

        /// <summary>
        /// Cleans up resources.
        /// </summary>
        public void CleanUp()
        {
            try
            {
                _timerService?.Dispose();
            }
            catch (Exception ex)
            {
                Log.Error(LogTag, $"Error cleaning up MainPage: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Individual timer card component.
    /// </summary>
    public class TimerCardView : View
    {
        private TimerModel _timer;
        private TimerService _timerService;
        private TextLabel _timeLabel;
        private TextLabel _nameLabel;
        private TextLabel _progressLabel;
        private Button _pauseButton;
        private Button _deleteButton;

        public TimerCardView(TimerModel timer, TimerService timerService)
        {
            _timer = timer;
            _timerService = timerService;

            Size = new Size(Constants.TimerCardWidth, Constants.TimerCardHeight);
            BackgroundColor = ColorHelper.HexToColor(Constants.ColorBorder);
            CornerRadius = Constants.BorderRadius;

            // Timer name
            _nameLabel = new TextLabel
            {
                Text = _timer.Name,
                PointSize = Constants.FontSizeSmall,
                TextColor = ColorHelper.HexToColor(Constants.ColorTextSecondary),
                Position = new Position(Constants.PaddingMedium, Constants.PaddingMedium),
                Size = new Size(Constants.TimerCardWidth - Constants.PaddingMedium * 2, 30)
            };
            Add(_nameLabel);

            // Time display (large)
            _timeLabel = new TextLabel
            {
                Text = _timer.FormattedTime,
                PointSize = 48,
                TextColor = ColorHelper.HexToColor(Constants.ColorText),
                Position = new Position(Constants.PaddingMedium, 40),
                Size = new Size(Constants.TimerCardWidth - Constants.PaddingMedium * 2, 70),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            Add(_timeLabel);

            // Progress label
            _progressLabel = new TextLabel
            {
                Text = $"{_timer.ProgressPercentage:F0}%",
                PointSize = Constants.FontSizeSmall,
                TextColor = ColorHelper.HexToColor(Constants.ColorTextSecondary),
                Position = new Position(Constants.PaddingMedium, 110),
                Size = new Size(Constants.TimerCardWidth - Constants.PaddingMedium * 2, 25),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            Add(_progressLabel);

            // Control buttons
            _pauseButton = new Button
            {
                Text = _timer.IsRunning ? "Pause" : "Resume",
                PointSize = 14,
                Position = new Position(Constants.PaddingMedium, 145),
                Size = new Size((Constants.TimerCardWidth - Constants.PaddingMedium * 3) / 2, 45),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorProgressBlue)
            };
            _pauseButton.Clicked += OnPauseResumeClicked;
            Add(_pauseButton);

            _deleteButton = new Button
            {
                Text = "Delete",
                PointSize = 14,
                Position = new Position(Constants.PaddingMedium + (Constants.TimerCardWidth - Constants.PaddingMedium * 3) / 2 + Constants.MarginSmall, 145),
                Size = new Size((Constants.TimerCardWidth - Constants.PaddingMedium * 3) / 2, 45),
                BackgroundColor = ColorHelper.HexToColor(Constants.ColorButtonRed)
            };
            _deleteButton.Clicked += OnDeleteClicked;
            Add(_deleteButton);
        }

        public void UpdateDisplay()
        {
            try
            {
                _timeLabel.Text = _timer.FormattedTime;
                _progressLabel.Text = $"{_timer.ProgressPercentage:F0}%";
                _pauseButton.Text = _timer.IsRunning ? "Pause" : "Resume";
            }
            catch (Exception ex)
            {
                Tizen.Log.Error("TimerCardView", $"Error updating display: {ex.Message}");
            }
        }

        private void OnPauseResumeClicked(object sender, ClickedEventArgs e)
        {
            try
            {
                if (_timer.IsRunning)
                {
                    _timerService.PauseTimer(_timer.Id);
                }
                else if (_timer.IsPaused)
                {
                    _timerService.ResumeTimer(_timer.Id);
                }

                UpdateDisplay();
            }
            catch (Exception ex)
            {
                Tizen.Log.Error("TimerCardView", $"Error on pause/resume: {ex.Message}");
            }
        }

        private void OnDeleteClicked(object sender, ClickedEventArgs e)
        {
            try
            {
                _timerService.RemoveTimer(_timer.Id);
            }
            catch (Exception ex)
            {
                Tizen.Log.Error("TimerCardView", $"Error on delete: {ex.Message}");
            }
        }

        public void CleanUp()
        {
            try
            {
                _pauseButton?.Dispose();
                _deleteButton?.Dispose();
            }
            catch (Exception ex)
            {
                Tizen.Log.Error("TimerCardView", $"Error cleaning up: {ex.Message}");
            }
        }
    }
}
