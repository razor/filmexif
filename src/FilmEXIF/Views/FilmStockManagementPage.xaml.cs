using System.Windows;
using System.Windows.Controls;
using FilmEXIF.Models;
using FilmEXIF.Services;

namespace FilmEXIF.Views;

public partial class FilmStockManagementPage : UserControl
{
    private readonly DataService _dataService;

    public FilmStockManagementPage()
    {
        InitializeComponent();
        _dataService = new DataService();
        LoadData();
    }

    private void LoadData()
    {
        lstItems.ItemsSource = null;
        lstItems.ItemsSource = _dataService.LoadFilmStocks();
    }

    private void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is FilmStock film)
        {
            txtBrand.Text = film.Brand;
            txtModel.Text = film.Model;
            txtISO.Text = film.ISO.ToString();
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBrand.Text) && string.IsNullOrWhiteSpace(txtModel.Text))
            return;

        if (!int.TryParse(txtISO.Text, out int iso))
            iso = 0;

        var film = new FilmStock(txtBrand.Text.Trim(), txtModel.Text.Trim(), iso);
        var list = _dataService.LoadFilmStocks();
        list.Add(film);
        _dataService.SaveFilmStocks(list);
        LoadData();
        ClearFields();
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (lstItems.SelectedItem is FilmStock selectedFilm)
        {
            var list = _dataService.LoadFilmStocks();
            var itemToUpdate = list.FirstOrDefault(f => f.Id == selectedFilm.Id);
            if (itemToUpdate != null)
            {
                itemToUpdate.Brand = txtBrand.Text.Trim();
                itemToUpdate.Model = txtModel.Text.Trim();
                if (int.TryParse(txtISO.Text, out int iso))
                    itemToUpdate.ISO = iso;
                _dataService.SaveFilmStocks(list);
                LoadData();
                lstItems.SelectedItem = lstItems.Items.Cast<FilmStock>().FirstOrDefault(f => f.Id == itemToUpdate.Id);
            }
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (lstItems.SelectedItem is FilmStock film)
        {
            var list = _dataService.LoadFilmStocks();
            list.RemoveAll(f => f.Id == film.Id);
            _dataService.SaveFilmStocks(list);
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
        txtISO.Text = string.Empty;
        lstItems.SelectedItem = null;
    }
}
