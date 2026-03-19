using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FilmEXIF.Models;
using FilmEXIF.Services;
using FilmEXIF.ViewModels;

namespace FilmEXIF;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly DataService _dataService;

    // Navigation buttons for styling
    private Button[] _navButtons;

    public MainWindow()
    {
        InitializeComponent();

        _dataService = new DataService();
        _viewModel = new MainViewModel();
        DataContext = _viewModel;

        _navButtons = new[] { btnMain, btnScanner, btnCamera, btnLens, btnFilm, btnSoftware };

        InitializeComboBoxes();
        LoadSettings();

        // Set default dates
        dpDateLoaded.SelectedDate = DateTime.Today;
        dpDateFinished.SelectedDate = DateTime.Today;
        dpDateProcessed.SelectedDate = DateTime.Today;
        dpDateScanned.SelectedDate = DateTime.Today;
    }

    private void InitializeComboBoxes()
    {
        // Preserve current selections
        var prevFilm = cmbFilmStock.SelectedItem as FilmStock;
        var prevCamera = cmbCamera.SelectedItem as Camera;
        var prevLens = cmbLens.SelectedItem as Lens;
        var prevScanner = cmbScanner.SelectedItem as Scanner;
        var prevSoftware = cmbSoftware.SelectedItem as ScanningSoftware;

        // Load data into combo boxes using ObservableCollection
        cmbFilmStock.ItemsSource = new ObservableCollection<FilmStock>(_dataService.LoadFilmStocks());
        cmbCamera.ItemsSource = new ObservableCollection<Camera>(_dataService.LoadCameras());
        cmbLens.ItemsSource = new ObservableCollection<Lens>(_dataService.LoadLenses());
        cmbScanner.ItemsSource = new ObservableCollection<Scanner>(_dataService.LoadScanners());
        cmbSoftware.ItemsSource = new ObservableCollection<ScanningSoftware>(_dataService.LoadSoftware());

        // Restore previous selections or select first item
        if (prevFilm != null)
            cmbFilmStock.SelectedItem = ((ObservableCollection<FilmStock>)cmbFilmStock.ItemsSource).FirstOrDefault(f => f.Id == prevFilm.Id);
        if (cmbFilmStock.SelectedItem == null && cmbFilmStock.Items.Count > 0)
            cmbFilmStock.SelectedIndex = 0;

        if (prevCamera != null)
            cmbCamera.SelectedItem = ((ObservableCollection<Camera>)cmbCamera.ItemsSource).FirstOrDefault(c => c.Id == prevCamera.Id);
        if (cmbCamera.SelectedItem == null && cmbCamera.Items.Count > 0)
            cmbCamera.SelectedIndex = 0;

        if (prevLens != null)
            cmbLens.SelectedItem = ((ObservableCollection<Lens>)cmbLens.ItemsSource).FirstOrDefault(l => l.Id == prevLens.Id);
        if (cmbLens.SelectedItem == null && cmbLens.Items.Count > 0)
            cmbLens.SelectedIndex = 0;

        if (prevScanner != null)
            cmbScanner.SelectedItem = ((ObservableCollection<Scanner>)cmbScanner.ItemsSource).FirstOrDefault(s => s.Id == prevScanner.Id);
        if (cmbScanner.SelectedItem == null && cmbScanner.Items.Count > 0)
            cmbScanner.SelectedIndex = 0;

        if (prevSoftware != null)
            cmbSoftware.SelectedItem = ((ObservableCollection<ScanningSoftware>)cmbSoftware.ItemsSource).FirstOrDefault(s => s.Id == prevSoftware.Id);
        if (cmbSoftware.SelectedItem == null && cmbSoftware.Items.Count > 0)
            cmbSoftware.SelectedIndex = 0;
    }

    private void LoadSettings()
    {
        var settings = _dataService.LoadSettings();

        if (settings.LastFilmId.HasValue && cmbFilmStock.Items.Count > 0)
        {
            cmbFilmStock.SelectedItem = cmbFilmStock.Items.Cast<FilmStock>()
                .FirstOrDefault(f => f.Id == settings.LastFilmId.Value);
        }

        if (settings.LastCameraId.HasValue && cmbCamera.Items.Count > 0)
        {
            cmbCamera.SelectedItem = cmbCamera.Items.Cast<Camera>()
                .FirstOrDefault(c => c.Id == settings.LastCameraId.Value);
        }

        if (settings.LastLensId.HasValue && cmbLens.Items.Count > 0)
        {
            cmbLens.SelectedItem = cmbLens.Items.Cast<Lens>()
                .FirstOrDefault(l => l.Id == settings.LastLensId.Value);
        }

        if (settings.LastScannerId.HasValue && cmbScanner.Items.Count > 0)
        {
            cmbScanner.SelectedItem = cmbScanner.Items.Cast<Scanner>()
                .FirstOrDefault(s => s.Id == settings.LastScannerId.Value);
        }

        if (settings.LastSoftwareId.HasValue && cmbSoftware.Items.Count > 0)
        {
            cmbSoftware.SelectedItem = cmbSoftware.Items.Cast<ScanningSoftware>()
                .FirstOrDefault(s => s.Id == settings.LastSoftwareId.Value);
        }

        if (!string.IsNullOrEmpty(settings.LastFilmLoadedDate) && DateTime.TryParse(settings.LastFilmLoadedDate, out var dLoaded))
            dpDateLoaded.SelectedDate = dLoaded;

        if (!string.IsNullOrEmpty(settings.LastFilmFinishedDate) && DateTime.TryParse(settings.LastFilmFinishedDate, out var dFinished))
            dpDateFinished.SelectedDate = dFinished;

        if (!string.IsNullOrEmpty(settings.LastFilmProcessedDate) && DateTime.TryParse(settings.LastFilmProcessedDate, out var dProcessed))
            dpDateProcessed.SelectedDate = dProcessed;

        if (!string.IsNullOrEmpty(settings.LastFilmScannedDate) && DateTime.TryParse(settings.LastFilmScannedDate, out var dScanned))
            dpDateScanned.SelectedDate = dScanned;
    }

    private void SaveSettings()
    {
        var settings = new AppSettings
        {
            LastFilmId = (cmbFilmStock.SelectedItem as FilmStock)?.Id,
            LastCameraId = (cmbCamera.SelectedItem as Camera)?.Id,
            LastLensId = (cmbLens.SelectedItem as Lens)?.Id,
            LastScannerId = (cmbScanner.SelectedItem as Scanner)?.Id,
            LastSoftwareId = (cmbSoftware.SelectedItem as ScanningSoftware)?.Id,
            LastFilmLoadedDate = dpDateLoaded.SelectedDate?.ToString("yyyy-MM-dd"),
            LastFilmFinishedDate = dpDateFinished.SelectedDate?.ToString("yyyy-MM-dd"),
            LastFilmProcessedDate = dpDateProcessed.SelectedDate?.ToString("yyyy-MM-dd"),
            LastFilmScannedDate = dpDateScanned.SelectedDate?.ToString("yyyy-MM-dd")
        };
        _dataService.SaveSettings(settings);
    }

    private void SetSelectedButton(Button selectedButton)
    {
        foreach (var btn in _navButtons)
        {
            btn.Style = (Style)FindResource("NavButtonStyle");
        }
        selectedButton.Style = (Style)FindResource("SelectedNavButtonStyle");
    }

    private void HideAllPages()
    {
        MainPage.Visibility = Visibility.Collapsed;
        ScannerPage.Visibility = Visibility.Collapsed;
        CameraPage.Visibility = Visibility.Collapsed;
        LensPage.Visibility = Visibility.Collapsed;
        FilmPage.Visibility = Visibility.Collapsed;
        SoftwarePage.Visibility = Visibility.Collapsed;
    }

    private void NavigateToMain(object sender, RoutedEventArgs e)
    {
        HideAllPages();
        MainPage.Visibility = Visibility.Visible;
        SetSelectedButton(btnMain);
        _viewModel.RefreshData();
        InitializeComboBoxes();
        LoadSettings();
    }

    private void NavigateToScanner(object sender, RoutedEventArgs e)
    {
        HideAllPages();
        ScannerPage.Visibility = Visibility.Visible;
        SetSelectedButton(btnScanner);
    }

    private void NavigateToCamera(object sender, RoutedEventArgs e)
    {
        HideAllPages();
        CameraPage.Visibility = Visibility.Visible;
        SetSelectedButton(btnCamera);
    }

    private void NavigateToLens(object sender, RoutedEventArgs e)
    {
        HideAllPages();
        LensPage.Visibility = Visibility.Visible;
        SetSelectedButton(btnLens);
    }

    private void NavigateToFilm(object sender, RoutedEventArgs e)
    {
        HideAllPages();
        FilmPage.Visibility = Visibility.Visible;
        SetSelectedButton(btnFilm);
    }

    private void NavigateToSoftware(object sender, RoutedEventArgs e)
    {
        HideAllPages();
        SoftwarePage.Visibility = Visibility.Visible;
        SetSelectedButton(btnSoftware);
    }

    // Drop Zone Events
    private void DropZone_DragEnter(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && Directory.Exists(files[0]))
            {
                e.Effects = DragDropEffects.Copy;
                DropZone.BorderBrush = System.Windows.Media.Brushes.Orange;
            }
        }
        e.Handled = true;
    }

    private void DropZone_DragLeave(object sender, DragEventArgs e)
    {
        DropZone.BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(85, 85, 85));
    }

    private void DropZone_Drop(object sender, DragEventArgs e)
    {
        DropZone.BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(85, 85, 85));

        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0 && Directory.Exists(files[0]))
            {
                SetFolder(files[0]);
            }
        }
    }

    private void DropZone_Click(object sender, MouseButtonEventArgs e)
    {
        BrowseFolder();
    }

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

    private void SetFolder(string folderPath)
    {
        if (Directory.Exists(folderPath))
        {
            txtSelectedFolder.Text = $"已选择: {folderPath}";

            var files = ExifService.GetImageFiles(folderPath);
            txtFileCount.Text = $"文件数量: {files.Count}";

            _viewModel.SetFolder(folderPath);
            txtStatus.Text = $"已选择: {folderPath} ({files.Count} 张图片)";
        }
    }

    // Selection Changed Events
    private void cmbFilmStock_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedFilmStock = cmbFilmStock.SelectedItem as FilmStock;
    }

    private void cmbCamera_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedCamera = cmbCamera.SelectedItem as Camera;
    }

    private void cmbLens_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedLens = cmbLens.SelectedItem as Lens;
    }

    private void cmbScanner_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedScanner = cmbScanner.SelectedItem as Scanner;
    }

    private void cmbSoftware_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedSoftware = cmbSoftware.SelectedItem as ScanningSoftware;
    }

    private void dpDateLoaded_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dpDateLoaded.SelectedDate.HasValue)
            _viewModel.DateLoaded = dpDateLoaded.SelectedDate.Value;
    }

    private void dpDateFinished_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dpDateFinished.SelectedDate.HasValue)
            _viewModel.DateFinished = dpDateFinished.SelectedDate.Value;
    }

    private void dpDateProcessed_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dpDateProcessed.SelectedDate.HasValue)
            _viewModel.DateProcessed = dpDateProcessed.SelectedDate.Value;
    }

    private void dpDateScanned_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dpDateScanned.SelectedDate.HasValue)
            _viewModel.DateScanned = dpDateScanned.SelectedDate.Value;
    }

    private async void StartProcessing_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_viewModel.SelectedFolderPath) || _viewModel.FileCount == 0)
        {
            MessageBox.Show("请先选择一个包含图片的文件夹。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (_viewModel.SelectedFilmStock == null || _viewModel.SelectedCamera == null ||
            _viewModel.SelectedLens == null || _viewModel.SelectedScanner == null)
        {
            MessageBox.Show("请选择胶卷、相机、镜头和扫描仪。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Check if more than 41 files
        if (_viewModel.FileCount > 41)
        {
            var result = MessageBox.Show(
                $"当前目录有 {_viewModel.FileCount} 张照片，远超过1卷胶卷的正常数量。\n\n请确认这是否是1卷胶卷的目录？",
                "确认",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                txtStatus.Text = "已取消";
                return;
            }
        }

        SaveSettings();

        IsEnabled = false;
        txtStatus.Text = "正在处理...";
        progressBar.Visibility = Visibility.Visible;
        txtProgress.Visibility = Visibility.Visible;

        try
        {
            var exifService = new ExifService();
            var (success, failed) = await Task.Run(() =>
                exifService.ProcessFolder(
                    _viewModel.SelectedFolderPath,
                    _viewModel.SelectedFilmStock,
                    _viewModel.SelectedCamera,
                    _viewModel.SelectedLens,
                    _viewModel.SelectedScanner,
                    _viewModel.SelectedSoftware ?? new ScanningSoftware(),
                    _viewModel.DateLoaded,
                    _viewModel.DateFinished,
                    _viewModel.DateProcessed,
                    _viewModel.DateScanned,
                    (current, total) =>
                    {
                        Dispatcher.Invoke(() =>
                        {
                            progressBar.Maximum = total;
                            progressBar.Value = current;
                            txtProgress.Text = $"{current}/{total} ({(current * 100 / total)}%)";
                            txtStatus.Text = $"正在处理... {current}/{total}";
                        });
                    }));

            txtStatus.Text = $"完成! 成功: {success}, 失败: {failed}";
            MessageBox.Show($"处理完成！\n\n成功: {success} 张\n失败: {failed} 张",
                "完成", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            txtStatus.Text = $"错误: {ex.Message}";
            MessageBox.Show($"处理过程中发生错误: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsEnabled = true;
            progressBar.Visibility = Visibility.Collapsed;
            txtProgress.Visibility = Visibility.Collapsed;
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        SaveSettings();
        base.OnClosed(e);
    }
}
