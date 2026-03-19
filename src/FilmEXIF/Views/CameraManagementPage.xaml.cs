using System.Windows;
using System.Windows.Controls;
using FilmEXIF.Models;
using FilmEXIF.Services;

namespace FilmEXIF.Views;

public partial class CameraManagementPage : UserControl
{
    private readonly DataService _dataService;

    public CameraManagementPage()
    {
        InitializeComponent();
        _dataService = new DataService();
        LoadData();
    }

    private void LoadData()
    {
        lstItems.ItemsSource = null;
        lstItems.ItemsSource = _dataService.LoadCameras();
    }

    private void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is Camera camera)
        {
            txtBrand.Text = camera.Brand;
            txtModel.Text = camera.Model;
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBrand.Text) && string.IsNullOrWhiteSpace(txtModel.Text))
            return;

        var camera = new Camera(txtBrand.Text.Trim(), txtModel.Text.Trim());
        var list = _dataService.LoadCameras();
        list.Add(camera);
        _dataService.SaveCameras(list);
        LoadData();
        ClearFields();
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (lstItems.SelectedItem is Camera selectedCamera)
        {
            var list = _dataService.LoadCameras();
            var itemToUpdate = list.FirstOrDefault(c => c.Id == selectedCamera.Id);
            if (itemToUpdate != null)
            {
                itemToUpdate.Brand = txtBrand.Text.Trim();
                itemToUpdate.Model = txtModel.Text.Trim();
                _dataService.SaveCameras(list);
                LoadData();
                lstItems.SelectedItem = lstItems.Items.Cast<Camera>().FirstOrDefault(c => c.Id == itemToUpdate.Id);
            }
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (lstItems.SelectedItem is Camera camera)
        {
            var list = _dataService.LoadCameras();
            list.RemoveAll(c => c.Id == camera.Id);
            _dataService.SaveCameras(list);
            LoadData();
            ClearFields();
        }
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        ClearFields();
    }

    private void ClearFields()
    {
        txtBrand.Text = string.Empty;
        txtModel.Text = string.Empty;
        lstItems.SelectedItem = null;
    }
}
