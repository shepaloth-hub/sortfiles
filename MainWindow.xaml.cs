using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace FileSorterWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private FileSorterViewModel _viewModel;

        public MainWindow()
        {
            try
            {
                InitializeComponent();

                // Initialize the ViewModel
                _viewModel = new FileSorterViewModel();
                DataContext = _viewModel;

                // Subscribe to ViewModel events
                _viewModel.SortingStarted += OnSortingStarted;
                _viewModel.SortingCompleted += OnSortingCompleted;

                // No animations in this simplified version
                System.Diagnostics.Debug.WriteLine("Animations disabled for troubleshooting");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing main window: {ex.Message}",
                                "Initialization Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Event handler for when the window is loaded
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Ensure the GIF animation plays
                if (LogoGif != null)
                {
                    LogoGif.Play();
                    LogoGif.MediaEnded += (s, args) => {
                        // Loop the GIF by restarting it when it ends
                        LogoGif.Position = TimeSpan.Zero;
                        LogoGif.Play();
                    };
                }

                System.Diagnostics.Debug.WriteLine("Window loaded - GIF animation started");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error starting GIF animation: {ex.Message}");
            }
        }

        /// <summary>
        /// Event handler for when sorting starts
        /// </summary>
        private void OnSortingStarted(object sender, EventArgs e)
        {
            // No animations in this simplified version
            System.Diagnostics.Debug.WriteLine("Sorting started");
        }

        /// <summary>
        /// Event handler for when sorting completes
        /// </summary>
        private void OnSortingCompleted(object sender, EventArgs e)
        {
            // No animations in this simplified version
            System.Diagnostics.Debug.WriteLine("Sorting completed");
        }

        /// <summary>
        /// Handle title bar dragging to move the window
        /// </summary>
        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        /// <summary>
        /// Handle close button click
        /// </summary>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Clean up event handlers when window is closed
        /// </summary>
        protected override void OnClosed(EventArgs e)
        {
            try
            {
                // Stop the GIF animation
                if (LogoGif != null)
                {
                    LogoGif.Stop();
                    LogoGif.Close();
                }

                // Unsubscribe from events to prevent memory leaks
                if (_viewModel != null)
                {
                    _viewModel.SortingStarted -= OnSortingStarted;
                    _viewModel.SortingCompleted -= OnSortingCompleted;
                    _viewModel.Dispose();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnClosed: {ex.Message}");
            }
            finally
            {
                base.OnClosed(e);
            }
        }
    }
}
