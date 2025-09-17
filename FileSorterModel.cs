using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;

namespace FileSorterWPF
{
    /// <summary>
    /// Event arguments for file processing events
    /// </summary>
    public class FileProcessedEventArgs : EventArgs
    {
        public int TotalProcessed { get; }
        public int TotalSorted { get; }
        public string FilePath { get; }

        public FileProcessedEventArgs(int totalProcessed, int totalSorted, string filePath)
        {
            TotalProcessed = totalProcessed;
            TotalSorted = totalSorted;
            FilePath = filePath;
        }
    }

    /// <summary>
    /// Model class that handles the file sorting logic
    /// </summary>
    public class FileSorterModel
    {
        // Define file categories and their extensions
        private readonly Dictionary<string, string[]> _fileCategories = new Dictionary<string, string[]>
        {
            { "Images", new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".webp", ".svg", ".ico", ".heic" } },
            { "Videos", new[] { ".mp4", ".avi", ".mov", ".wmv", ".flv", ".mkv", ".webm", ".m4v", ".mpg", ".mpeg" } },
            { "Audio", new[] { ".mp3", ".wav", ".ogg", ".flac", ".aac", ".wma", ".m4a", ".mid", ".midi" } },
            { "Documents", new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".rtf", ".odt", ".ods", ".odp" } },
            { "Archives", new[] { ".zip", ".rar", ".7z", ".tar", ".gz", ".bz2", ".xz", ".iso" } },
            { "Executables", new[] { ".exe", ".msi", ".bat", ".cmd", ".ps1", ".sh", ".app", ".dmg" } },
            { "Code", new[] { ".cs", ".java", ".py", ".js", ".html", ".css", ".php", ".cpp", ".h", ".rb", ".go", ".ts", ".json", ".xml" } }
        };

        // Events
        public event ProgressChangedEventHandler ProgressChanged;
        public event EventHandler<FileProcessedEventArgs> FileProcessed;

        /// <summary>
        /// Sorts files from source directory to destination directory based on file types
        /// </summary>
        /// <param name="sourceDir">Source directory path</param>
        /// <param name="destDir">Destination directory path</param>
        public void SortFiles(string sourceDir, string destDir)
        {
            SortFiles(sourceDir, destDir, false);
        }

        /// <summary>
        /// Sorts files from source directory to destination directory based on file types.
        /// </summary>
        /// <param name="sourceDir">Source directory path</param>
        /// <param name="destDir">Destination directory path</param>
        /// <param name="moveFiles">If true, files will be moved instead of copied</param>
        public void SortFiles(string sourceDir, string destDir, bool moveFiles)
        {
            if (string.IsNullOrEmpty(sourceDir) || string.IsNullOrEmpty(destDir))
                throw new ArgumentException("Source and destination directories must be specified");

            if (!Directory.Exists(sourceDir))
                throw new DirectoryNotFoundException($"Source directory not found: {sourceDir}");

            if (!Directory.Exists(destDir))
                Directory.CreateDirectory(destDir);

            // Get all files in the source directory (including subdirectories)
            string[] files = Directory.GetFiles(sourceDir, "*.*", SearchOption.AllDirectories);
            int totalFiles = files.Length;
            int processedFiles = 0;
            int sortedFiles = 0;

            // Create category folders in destination directory
            foreach (string category in _fileCategories.Keys)
            {
                string categoryPath = Path.Combine(destDir, category);
                if (!Directory.Exists(categoryPath))
                    Directory.CreateDirectory(categoryPath);
            }

            // Create "Other" category for uncategorized files
            string otherPath = Path.Combine(destDir, "Other");
            if (!Directory.Exists(otherPath))
                Directory.CreateDirectory(otherPath);

            // Process each file
            foreach (string filePath in files)
            {
                try
                {
                    string fileName = Path.GetFileName(filePath);
                    string extension = Path.GetExtension(filePath).ToLowerInvariant();
                    string targetCategory = "Other"; // Default category

                    // Determine file category based on extension
                    foreach (var category in _fileCategories)
                    {
                        if (category.Value.Contains(extension))
                        {
                            targetCategory = category.Key;
                            break;
                        }
                    }

                    // Create target directory path
                    string targetDir = Path.Combine(destDir, targetCategory);
                    string targetPath = Path.Combine(targetDir, fileName);

                    // Handle duplicate file names
                    if (File.Exists(targetPath))
                    {
                        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                        string newFileName = $"{fileNameWithoutExt}_{DateTime.Now.Ticks}{extension}";
                        targetPath = Path.Combine(targetDir, newFileName);
                    }

                    // Copy or move the file
                    if (moveFiles)
                    {
                        File.Move(filePath, targetPath);
                    }
                    else
                    {
                        File.Copy(filePath, targetPath);
                    }

                    sortedFiles++;

                    // Update progress
                    processedFiles++;
                    int progressPercentage = (int)((double)processedFiles / totalFiles * 100);
                    
                    // Raise events
                    OnProgressChanged(new ProgressChangedEventArgs(progressPercentage, null));
                    OnFileProcessed(new FileProcessedEventArgs(processedFiles, sortedFiles, filePath));
                    
                    // Small delay to prevent UI freezing and allow cancellation
                    Thread.Sleep(10);
                }
                catch (Exception ex)
                {
                    // Just count the file as processed but not sorted
                    processedFiles++;
                    Console.WriteLine($"Error processing file {filePath}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Raises the ProgressChanged event
        /// </summary>
        protected virtual void OnProgressChanged(ProgressChangedEventArgs e)
        {
            ProgressChanged?.Invoke(this, e);
        }

        /// <summary>
        /// Raises the FileProcessed event
        /// </summary>
        protected virtual void OnFileProcessed(FileProcessedEventArgs e)
        {
            FileProcessed?.Invoke(this, e);
        }
    }
}
