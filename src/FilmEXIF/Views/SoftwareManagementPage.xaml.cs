using System.Windows;
using System.Windows.Controls;
using FilmEXIF.Models;
using FilmEXIF.Services;

namespace FilmEXIF.Views;

public partial class SoftwareManagementPage : UserControl
{
    private readonly DataService _dataService;

    public SoftwareManagementPage()
    {
        InitializeComponent();
        _dataService = new DataService();
        LoadData();
    }

    private void LoadData()
    {
        lstItems.ItemsSource = null;
        lstItems.ItemsSource = _dataService.LoadSoftware();
    }

    private void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is ScanningSoftware software)
        {
            txtName.Text = software.Name;
            txtVersion.Text = software.Version;
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text) && string.IsNullOrWhiteSpace(txtVersion.Text))
            return;

        var software = new ScanningSoftware(txtName.Text.Trim(), txtVersion.Text.Trim());
        var list = _dataService.LoadSoftware();
        list.Add(software);
        _dataService.SaveSoftware(list);
        LoadData();
        ClearFields();
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (lstItems.SelectedItem is ScanningSoftware selectedSoftware)
        {
            var list = _dataService.LoadSoftware();
            var itemToUpdate = list.FirstOrDefault(s => s.Id == selectedSoftware.Id);
            if (itemToUpdate != null)
            {
                itemToUpdate.Name = txtName.Text.Trim();
                itemToUpdate.Version = txtVersion.Text.Trim();
                _dataService.SaveSoftware(list);
                LoadData();
                lstItems.SelectedItem = lstItems.Items.Cast<ScanningSoftware>().FirstOrDefault(s => s.Id == itemToUpdate.Id);
            }
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (lstItems.SelectedItem is ScanningSoftware software)
        {
            var list = _dataService.LoadSoftware();
            list.RemoveAll(s => s.Id == software.Id);
            _dataService.SaveSoftware(list);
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
        txtName.Text = string.Empty;
        txtVersion.Text = string.Empty;
        lstItems.SelectedItem = null;
    }
}
