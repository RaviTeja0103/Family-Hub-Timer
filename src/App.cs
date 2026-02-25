using System;
using Tizen.Applications;
using Tizen.NUI;
using Tizen.NUI.Components;
using Tizen.NUI.BaseComponents;

namespace FamilyHubTimer
{
    /// <summary>
    /// Main application class for Family Hub Timer.
    /// </summary>
    class Program : NUIApplication
    {
        private MainPage _mainPage;

        /// <summary>
        /// Overrides the OnCreate method of NUIApplication.
        /// </summary>
        protected override void OnCreate()
        {
            base.OnCreate();

            try
            {
                // Create and show main page
                _mainPage = new MainPage
                {
                    Size = new Size(Constants.ScreenWidth, Constants.ScreenHeight)
                };

                // Add main page to application root
                GetDefaultWindow().Add(_mainPage);
            }
            catch (Exception ex)
            {
                Tizen.Log.Error("FamilyHubTimer.App", $"Error in OnCreate: {ex.Message}");
            }
        }

        /// <summary>
        /// Overrides the OnTerminate method of NUIApplication.
        /// </summary>
        protected override void OnTerminate()
        {
            base.OnTerminate();

            try
            {
                if (_mainPage != null)
                {
                    _mainPage.CleanUp();
                }
            }
            catch (Exception ex)
            {
                Tizen.Log.Error("FamilyHubTimer.App", $"Error in OnTerminate: {ex.Message}");
            }
        }

        /// <summary>
        /// Main entry point.
        /// </summary>
        static void Main(string[] args)
        {
            var app = new Program();
            app.Run(args);
        }
    }
}

