using System;
using System.Windows;
using System.Windows.Threading;

namespace FileSorterWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Set up global exception handling
            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                Exception ex = (Exception)args.ExceptionObject;
                MessageBox.Show($"An unhandled exception occurred: {ex.Message}",
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            };

            // Add dispatcher unhandled exception handling
            Current.DispatcherUnhandledException += (sender, args) =>
            {
                MessageBox.Show($"An unhandled exception occurred: {args.Exception.Message}",
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                args.Handled = true;
            };

            // Set startup URI directly to MainWindow
            this.StartupUri = new Uri("MainWindow.xaml", UriKind.Relative);
        }
    }
}
