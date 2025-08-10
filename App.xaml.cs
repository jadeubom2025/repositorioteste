using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace StrixBotAI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private Window? _window;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();
            AppDomain.CurrentDomain.UnhandledException += OnGlobalUnhandledException;
            Application.Current.UnhandledException += OnAppUnhandledException;
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            _window.Activate();
        }

        private void OnGlobalUnhandledException(object sender, System.UnhandledExceptionEventArgs e)
        {
            ErrorLogger.Log(e.ExceptionObject as Exception ?? new Exception("Unknown global exception"));
            ShowErrorNotification("Erro crítico: O aplicativo encontrou uma falha inesperada.");
        }

        private void OnAppUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
        {
            ErrorLogger.Log(e.Exception);
            ShowErrorNotification($"Erro: {e.Exception.Message}");
            e.Handled = true;
        }

        private void ShowErrorNotification(string message)
        {
            // Simple notification: can be replaced with a dialog/toast
            try
            {
                if (_window is MainWindow mainWindow)
                {
                    mainWindow.ShowErrorNotification(message);
                }
            }
            catch { }
        }
    }

    public static class ErrorLogger
    {
        private static readonly string LogFilePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "StrixBotAI_ErrorLog.txt");

        public static void Log(Exception ex)
        {
            try
            {
                var log = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex.GetType().Name}: {ex.Message}\n{ex.StackTrace}\n";
                File.AppendAllText(LogFilePath, log);
            }
            catch { }
        }
    }
}
