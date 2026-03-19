using System.Windows;
using System.Windows.Controls;
using FilmEXIF.Models;
using FilmEXIF.Services;

namespace FilmEXIF.Views;

public partial class LensManagementPage : UserControl
{
    private readonly DataService _dataService;

    public LensManagementPage()
    {
        InitializeComponent();
        _dataService = new DataService();
        LoadData();
    }

    private void LoadData()
    {
        lstItems.ItemsSource = null;
        lstItems.ItemsSource = _dataService.LoadLenses();
    }

    private void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is Lens lens)
        {
            txtBrand.Text = lens.Brand;
            txtModel.Text = lens.Model;
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBrand.Text) && string.IsNullOrWhiteSpace(txtModel.Text))
            return;

        var lens = new Lens(txtBrand.Text.Trim(), txtModel.Text.Trim());
        var list = _dataService.LoadLenses();
        list.Add(lens);
        _dataService.SaveLenses(list);
        LoadData();
        ClearFields();
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (lstItems.SelectedItem is Lens selectedLens)
        {
            var list = _dataService.LoadLenses();
            var itemToUpdate = list.FirstOrDefault(l => l.Id == selectedLens.Id);
            if (itemToUpdate != null)
            {
                itemToUpdate.Brand = txtBrand.Text.Trim();
                itemToUpdate.Model = txtModel.Text.Trim();
                _dataService.SaveLenses(list);
                LoadData();
                lstItems.SelectedItem = lstItems.Items.Cast<Lens>().FirstOrDefault(l => l.Id == itemToUpdate.Id);
            }
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (lstItems.SelectedItem is Lens lens)
        {
            var list = _dataService.LoadLenses();
            list.RemoveAll(l => l.Id == lens.Id);
            _dataService.SaveLenses(list);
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
