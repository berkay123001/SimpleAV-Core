using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using AntivirusPoC.Core;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Avalonia.Threading;

namespace AntivirusPoC.UI.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly ScannerService _scannerService;
    private string _statusMessage = "Ready to scan.";
    private bool _isScanning;
    private double _progress;
    private string _scanPath = "No file selected";
    
    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<ScanResult> ScanResults { get; } = new();

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public bool IsScanning
    {
        get => _isScanning;
        set => SetProperty(ref _isScanning, value);
    }

    public double Progress
    {
        get => _progress;
        set => SetProperty(ref _progress, value);
    }

    public string ScanPath
    {
        get => _scanPath;
        set => SetProperty(ref _scanPath, value);
    }

    public MainWindowViewModel()
    {
        _scannerService = new ScannerService();
    }

    public async Task ScanFile(IStorageProvider storageProvider)
    {
        var files = await storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select File to Scan",
            AllowMultiple = false
        });

        if (files.Count > 0)
        {
            var file = files[0];
            var path = file.Path.LocalPath; // Use LocalPath for file system
            ScanPath = path;
            
            IsScanning = true;
            Progress = 0;
            StatusMessage = "Scanning file...";
            ScanResults.Clear();

            var result = await Task.Run(() => _scannerService.ScanFileAsync(path));
            
            ScanResults.Add(result);
            StatusMessage = result.IsInfected ? "Threat Found!" : "System Secure";
            Progress = 100;
            IsScanning = false;
        }
    }

    public async Task ScanFolder(IStorageProvider storageProvider)
    {
        var folders = await storageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select Folder to Scan",
            AllowMultiple = false
        });

        if (folders.Count > 0)
        {
            var folder = folders[0];
            var path = folder.Path.LocalPath;
            ScanPath = path;

            IsScanning = true;
            Progress = 0;
            StatusMessage = "Scanning folder...";
            ScanResults.Clear();

            var progressReporter = new Progress<int>(percent =>
            {
                Dispatcher.UIThread.Post(() => Progress = percent);
            });

            var results = await Task.Run(() => _scannerService.ScanDirectoryAsync(path, progressReporter));
            
            foreach (var res in results)
            {
                // Only show infected files or if list is empty
                if (res.IsInfected)
                {
                    ScanResults.Add(res);
                }
            }

            if (ScanResults.Count == 0 && results.Count > 0)
            {
                ScanResults.Add(new ScanResult("All files", false, "No threats found in " + results.Count + " files.", null));
            }

            StatusMessage = ScanResults.Any(r => r.IsInfected) ? "Threats Found!" : "System Secure";
            Progress = 100;
            IsScanning = false;
        }
    }

    protected void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (!EqualityComparer<T>.Default.Equals(field, value))
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
