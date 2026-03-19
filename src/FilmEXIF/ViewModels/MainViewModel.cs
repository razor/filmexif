using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FilmEXIF.Models;
using FilmEXIF.Services;

namespace FilmEXIF.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly DataService _dataService;
    private readonly ExifService _exifService;

    [ObservableProperty]
    private string _selectedFolderPath = string.Empty;

    [ObservableProperty]
    private int _fileCount;

    [ObservableProperty]
    private bool _isProcessing;

    [ObservableProperty]
    private int _progressValue;

    [ObservableProperty]
    private int _progressMax = 100;

    [ObservableProperty]
    private string _statusMessage = "就绪";

    // Collections for selection
    public ObservableCollection<FilmStock> FilmStocks { get; } = new();
    public ObservableCollection<Camera> Cameras { get; } = new();
    public ObservableCollection<Lens> Lenses { get; } = new();
    public ObservableCollection<Scanner> Scanners { get; } = new();
    public ObservableCollection<ScanningSoftware> SoftwareList { get; } = new();

    // Selected items
    [ObservableProperty]
    private FilmStock? _selectedFilmStock;

    [ObservableProperty]
    private Camera? _selectedCamera;

    [ObservableProperty]
    private Lens? _selectedLens;

    [ObservableProperty]
    private Scanner? _selectedScanner;

    [ObservableProperty]
    private ScanningSoftware? _selectedSoftware;

    // Date fields
    [ObservableProperty]
    private DateTime _dateLoaded = DateTime.Today;

    [ObservableProperty]
    private DateTime _dateFinished = DateTime.Today;

    [ObservableProperty]
    private DateTime _dateProcessed = DateTime.Today;

    [ObservableProperty]
    private DateTime _dateScanned = DateTime.Today;

    public MainViewModel()
    {
        _dataService = new DataService();
        _exifService = new ExifService();
        LoadData();
        LoadSettings();
    }

    private void LoadData()
    {
        FilmStocks.Clear();
        foreach (var film in _dataService.LoadFilmStocks())
            FilmStocks.Add(film);

        Cameras.Clear();
        foreach (var camera in _dataService.LoadCameras())
            Cameras.Add(camera);

        Lenses.Clear();
        foreach (var lens in _dataService.LoadLenses())
            Lenses.Add(lens);

        Scanners.Clear();
        foreach (var scanner in _dataService.LoadScanners())
            Scanners.Add(scanner);

        SoftwareList.Clear();
        foreach (var software in _dataService.LoadSoftware())
            SoftwareList.Add(software);
    }

    private void LoadSettings()
    {
        var settings = _dataService.LoadSettings();

        if (settings.LastFilmId.HasValue)
            SelectedFilmStock = FilmStocks.FirstOrDefault(f => f.Id == settings.LastFilmId.Value);

        if (settings.LastCameraId.HasValue)
            SelectedCamera = Cameras.FirstOrDefault(c => c.Id == settings.LastCameraId.Value);

        if (settings.LastLensId.HasValue)
            SelectedLens = Lenses.FirstOrDefault(l => l.Id == settings.LastLensId.Value);

        if (settings.LastScannerId.HasValue)
            SelectedScanner = Scanners.FirstOrDefault(s => s.Id == settings.LastScannerId.Value);

        if (settings.LastSoftwareId.HasValue)
            SelectedSoftware = SoftwareList.FirstOrDefault(s => s.Id == settings.LastSoftwareId.Value);

        if (!string.IsNullOrEmpty(settings.LastFilmLoadedDate) && DateTime.TryParse(settings.LastFilmLoadedDate, out var dLoaded))
            DateLoaded = dLoaded;

        if (!string.IsNullOrEmpty(settings.LastFilmFinishedDate) && DateTime.TryParse(settings.LastFilmFinishedDate, out var dFinished))
            DateFinished = dFinished;

        if (!string.IsNullOrEmpty(settings.LastFilmProcessedDate) && DateTime.TryParse(settings.LastFilmProcessedDate, out var dProcessed))
            DateProcessed = dProcessed;

        if (!string.IsNullOrEmpty(settings.LastFilmScannedDate) && DateTime.TryParse(settings.LastFilmScannedDate, out var dScanned))
            DateScanned = dScanned;
    }

    public void SaveSettings()
    {
        var settings = new AppSettings
        {
            LastFilmId = SelectedFilmStock?.Id,
            LastCameraId = SelectedCamera?.Id,
            LastLensId = SelectedLens?.Id,
            LastScannerId = SelectedScanner?.Id,
            LastSoftwareId = SelectedSoftware?.Id,
            LastFilmLoadedDate = DateLoaded.ToString("yyyy-MM-dd"),
            LastFilmFinishedDate = DateFinished.ToString("yyyy-MM-dd"),
            LastFilmProcessedDate = DateProcessed.ToString("yyyy-MM-dd"),
            LastFilmScannedDate = DateScanned.ToString("yyyy-MM-dd")
        };
        _dataService.SaveSettings(settings);
    }

    public void RefreshData()
    {
        LoadData();
        LoadSettings();
    }

    [RelayCommand]
    private void BrowseFolder()
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog
        {
            Title = "选择包含图片的文件夹"
        };

        if (dialog.ShowDialog() == true)
        {
            SetFolder(dialog.FolderName);
        }
    }

    public void SetFolder(string folderPath)
    {
        if (Directory.Exists(folderPath))
        {
            SelectedFolderPath = folderPath;
            var files = ExifService.GetImageFiles(folderPath);
            FileCount = files.Count;
            StatusMessage = $"已选择: {folderPath} ({FileCount} 张图片)";
        }
    }

    [RelayCommand]
    private async Task StartProcessing()
    {
        if (string.IsNullOrEmpty(SelectedFolderPath) || FileCount == 0)
        {
            MessageBox.Show("请先选择一个包含图片的文件夹。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (SelectedFilmStock == null || SelectedCamera == null ||
            SelectedLens == null || SelectedScanner == null)
        {
            MessageBox.Show("请选择胶卷、相机、镜头和扫描仪。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Check if more than 41 files
        if (FileCount > 41)
        {
            var result = MessageBox.Show(
                $"当前目录有 {FileCount} 张照片，远超过1卷胶卷的正常数量。\n\n请确认这是否是1卷胶卷的目录？",
                "确认",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                StatusMessage = "已取消";
                return;
            }
        }

        SaveSettings();

        IsProcessing = true;
        ProgressValue = 0;
        ProgressMax = FileCount;
        StatusMessage = "正在处理...";

        try
        {
            var (success, failed) = await Task.Run(() =>
                _exifService.ProcessFolder(
                    SelectedFolderPath,
                    SelectedFilmStock,
                    SelectedCamera,
                    SelectedLens,
                    SelectedScanner,
                    SelectedSoftware!,
                    DateLoaded,
                    DateFinished,
                    DateProcessed,
                    DateScanned,
                    (current, total) =>
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            ProgressValue = current;
                            StatusMessage = $"正在处理... {current}/{total}";
                        });
                    }));

            StatusMessage = $"完成! 成功: {success}, 失败: {failed}";
            MessageBox.Show($"处理完成！\n\n成功: {success} 张\n失败: {failed} 张",
                "完成", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            StatusMessage = $"错误: {ex.Message}";
            MessageBox.Show($"处理过程中发生错误: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsProcessing = false;
        }
    }
}
