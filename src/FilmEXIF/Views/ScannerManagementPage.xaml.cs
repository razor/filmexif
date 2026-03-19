using System.Windows;
using System.Windows.Controls;
using FilmEXIF.Models;
using FilmEXIF.Services;

namespace FilmEXIF.Views;

public partial class ScannerManagementPage : UserControl
{
    private readonly DataService _dataService;

    public ScannerManagementPage()
    {
        InitializeComponent();
        _dataService = new DataService();
        LoadData();
    }

    private void LoadData()
    {
        lstItems.ItemsSource = null;
        lstItems.ItemsSource = _dataService.LoadScanners();
    }

    private void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is Scanner scanner)
        {
            txtBrand.Text = scanner.Brand;
            txtModel.Text = scanner.Model;
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBrand.Text) && string.IsNullOrWhiteSpace(txtModel.Text))
            return;

        var scanner = new Scanner(txtBrand.Text.Trim(), txtModel.Text.Trim());
        var list = _dataService.LoadScanners();
        list.Add(scanner);
        _dataService.SaveScanners(list);
        LoadData();
        ClearFields();
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (lstItems.SelectedItem is Scanner selectedScanner)
        {
            var list = _dataService.LoadScanners();
            var itemToUpdate = list.FirstOrDefault(s => s.Id == selectedScanner.Id);
            if (itemToUpdate != null)
            {
                itemToUpdate.Brand = txtBrand.Text.Trim();
                itemToUpdate.Model = txtModel.Text.Trim();
                _dataService.SaveScanners(list);
                LoadData();
                // Re-select the updated item
                lstItems.SelectedItem = lstItems.Items.Cast<Scanner>().FirstOrDefault(s => s.Id == itemToUpdate.Id);
            }
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (lstItems.SelectedItem is Scanner scanner)
        {
            var list = _dataService.LoadScanners();
            list.RemoveAll(s => s.Id == scanner.Id);
            _dataService.SaveScanners(list);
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
