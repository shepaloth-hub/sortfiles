using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace FileSorterWPF
{
    /// <summary>
    /// ViewModel for the File Sorter application
    /// </summary>
    public class FileSorterViewModel : INotifyPropertyChanged, IDisposable
    {
        private readonly FileSorterModel _model;
        private string _sourceFolderPath;
        private string _destinationFolderPath;
        private double _progress;
        private bool _isSorting;
        private bool _isCompleted;
        private string _statusMessage;
        private string _completionMessage;
        private int _totalFilesProcessed;
        private int _totalFilesSorted;
        private bool _disposed;
        private bool _moveFiles; // New property

        public FileSorterViewModel()
        {
            try
            {
                // Initialize model
                _model = new FileSorterModel();

                // Subscribe to events
                if (_model != null)
                {
                    _model.ProgressChanged += OnProgressChanged;
                    _model.FileProcessed += OnFileProcessed;
                }

                // Initialize commands with null checks
                BrowseSourceCommand = new RelayCommand(BrowseSource);
                BrowseDestinationCommand = new RelayCommand(BrowseDestination);
                StartSortingCommand = new RelayCommand(StartSorting, CanStartSorting);

                // Set default values for properties
                _sourceFolderPath = string.Empty;
                _destinationFolderPath = string.Empty;
                _statusMessage = "Ready to sort files";
                _completionMessage = string.Empty;
                _progress = 0;
                _totalFilesProcessed = 0;
                _totalFilesSorted = 0;
                _isSorting = false;
                _isCompleted = false;
                _moveFiles = false; // Default to copying file
            
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in ViewModel constructor: {ex.Message}");
                // Initialize with default values in case of error
                _statusMessage = "Error initializing application";
            }
        }

        #region Properties

        public string SourceFolderPath
        {
            get => _sourceFolderPath;
            set
            {
                if (_sourceFolderPath != value)
                {
                    _sourceFolderPath = value;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested(); // Refresh command state
                }
            }
        }

        public string DestinationFolderPath
        {
            get => _destinationFolderPath;
            set
            {
                if (_destinationFolderPath != value)
                {
                    _destinationFolderPath = value;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested(); // Refresh command state
                }
            }
        }

        public double Progress
        {
            get => _progress;
            set
            {
                if (_progress != value)
                {
                    _progress = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsSorting
        {
            get => _isSorting;
            set
            {
                if (_isSorting != value)
                {
                    _isSorting = value;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested(); // Refresh command state
                }
            }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage != value)
                {
                    _statusMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public string CompletionMessage
        {
            get => _completionMessage;
            set
            {
                if (_completionMessage != value)
                {
                    _completionMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public int TotalFilesProcessed
        {
            get => _totalFilesProcessed;
            set
            {
                if (_totalFilesProcessed != value)
                {
                    _totalFilesProcessed = value;
                    OnPropertyChanged();
                }
            }
        }

        public int TotalFilesSorted
        {
            get => _totalFilesSorted;
            set
            {
                if (_totalFilesSorted != value)
                {
                    _totalFilesSorted = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool MoveFiles
        {
            get => _moveFiles;
            set
            {
                if (_moveFiles != value)
                {
                    _moveFiles = value;
                    OnPropertyChanged();
                }
            }
        }

        #endregion

        #region Commands

        public ICommand BrowseSourceCommand { get; }
        public ICommand BrowseDestinationCommand { get; }
        public ICommand StartSortingCommand { get; }

        #endregion

        #region Command Methods

        private void BrowseSource(object parameter)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Select Source Folder",
                ShowNewFolderButton = false
            };

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                SourceFolderPath = dialog.SelectedPath;
            }
        }

        private void BrowseDestination(object parameter)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Select Destination Folder",
                ShowNewFolderButton = true
            };

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                DestinationFolderPath = dialog.SelectedPath;
            }
        }

        private async void StartSorting(object parameter)
        {
            // Reset state
            Progress = 0;
            TotalFilesProcessed = 0;
            TotalFilesSorted = 0;
            IsCompleted = false;
            IsSorting = true;
            StatusMessage = "Sorting files...";

            // Raise event
            SortingStarted?.Invoke(this, EventArgs.Empty);

            try
            {
                // Start sorting asynchronously
                await Task.Run(() => _model.SortFiles(SourceFolderPath, DestinationFolderPath, MoveFiles));

                // Update UI after completion
                CompletionMessage = $"Successfully sorted {TotalFilesSorted} files into categories.";
                StatusMessage = "Sorting completed successfully";
                IsCompleted = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sorting files: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusMessage = "Error occurred during sorting";
            }
            finally
            {
                IsSorting = false;

                // Raise event
                SortingCompleted?.Invoke(this, EventArgs.Empty);
            }
        }

        public bool CanStartSorting(object parameter)
        {
            return !IsSorting &&
                   !string.IsNullOrWhiteSpace(SourceFolderPath) &&
                   !string.IsNullOrWhiteSpace(DestinationFolderPath) &&
                   Directory.Exists(SourceFolderPath) &&
                   Directory.Exists(DestinationFolderPath);
        }

        #endregion

        #region Event Handlers

        private void OnProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            try
            {
                // Update progress on UI thread
                Application.Current?.Dispatcher?.Invoke(() =>
                {
                    Progress = e.ProgressPercentage;
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnProgressChanged: {ex.Message}");
            }
        }

        private void OnFileProcessed(object sender, FileProcessedEventArgs e)
        {
            try
            {
                // Update file counts on UI thread
                Application.Current?.Dispatcher?.Invoke(() =>
                {
                    TotalFilesProcessed = e.TotalProcessed;
                    TotalFilesSorted = e.TotalSorted;
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnFileProcessed: {ex.Message}");
            }
        }

        #endregion

        #region Events

        public event EventHandler SortingStarted;
        public event EventHandler SortingCompleted;
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        #region IDisposable Implementation

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // Unsubscribe from events
                    if (_model != null)
                    {
                        _model.ProgressChanged -= OnProgressChanged;
                        _model.FileProcessed -= OnFileProcessed;
                    }
                }

                _disposed = true;
            }
        }

        #endregion
    }
}
