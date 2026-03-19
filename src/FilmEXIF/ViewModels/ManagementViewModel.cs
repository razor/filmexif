using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FilmEXIF.Models;
using FilmEXIF.Services;

namespace FilmEXIF.ViewModels;

public partial class ManagementViewModel<T> : ViewModelBase where T : class, new()
{
    protected readonly DataService _dataService;
    protected readonly Func<List<T>> _loadFunc;
    protected readonly Action<List<T>> _saveFunc;

    public ObservableCollection<T> Items { get; } = new();

    [ObservableProperty]
    private T? _selectedItem;

    [ObservableProperty]
    private string _itemBrand = string.Empty;

    [ObservableProperty]
    private string _itemModel = string.Empty;

    [ObservableProperty]
    private int _itemIso;

    [ObservableProperty]
    private string _itemVersion = string.Empty;

    public ManagementViewModel(Func<List<T>> loadFunc, Action<List<T>> saveFunc)
    {
        _dataService = new DataService();
        _loadFunc = loadFunc;
        _saveFunc = saveFunc;
        LoadItems();
    }

    protected void LoadItems()
    {
        Items.Clear();
        foreach (var item in _loadFunc())
            Items.Add(item);
    }

    protected void SaveItems()
    {
        _saveFunc(Items.ToList());
    }

    partial void OnSelectedItemChanged(T? value)
    {
        if (value == null) return;

        if (value is Scanner scanner)
        {
            ItemBrand = scanner.Brand;
            ItemModel = scanner.Model;
        }
        else if (value is Camera camera)
        {
            ItemBrand = camera.Brand;
            ItemModel = camera.Model;
        }
        else if (value is Lens lens)
        {
            ItemBrand = lens.Brand;
            ItemModel = lens.Model;
        }
        else if (value is FilmStock film)
        {
            ItemBrand = film.Brand;
            ItemModel = film.Model;
            ItemIso = film.ISO;
        }
        else if (value is ScanningSoftware software)
        {
            ItemBrand = software.Name;
            ItemModel = software.Version;
        }
    }

    [RelayCommand]
    protected void Add()
    {
        T newItem;

        if (typeof(T) == typeof(Scanner))
            newItem = new Scanner(ItemBrand, ItemModel) as T ?? new T();
        else if (typeof(T) == typeof(Camera))
            newItem = new Camera(ItemBrand, ItemModel) as T ?? new T();
        else if (typeof(T) == typeof(Lens))
            newItem = new Lens(ItemBrand, ItemModel) as T ?? new T();
        else if (typeof(T) == typeof(FilmStock))
            newItem = new FilmStock(ItemBrand, ItemModel, ItemIso) as T ?? new T();
        else if (typeof(T) == typeof(ScanningSoftware))
            newItem = new ScanningSoftware(ItemBrand, ItemModel) as T ?? new T();
        else
            newItem = new T();

        Items.Add(newItem);
        SaveItems();
        ClearFields();
    }

    [RelayCommand]
    protected void Update()
    {
        if (SelectedItem == null) return;

        if (SelectedItem is Scanner scanner)
        {
            scanner.Brand = ItemBrand;
            scanner.Model = ItemModel;
        }
        else if (SelectedItem is Camera camera)
        {
            camera.Brand = ItemBrand;
            camera.Model = ItemModel;
        }
        else if (SelectedItem is Lens lens)
        {
            lens.Brand = ItemBrand;
            lens.Model = ItemModel;
        }
        else if (SelectedItem is FilmStock film)
        {
            film.Brand = ItemBrand;
            film.Model = ItemModel;
            film.ISO = ItemIso;
        }
        else if (SelectedItem is ScanningSoftware software)
        {
            software.Name = ItemBrand;
            software.Version = ItemModel;
        }

        SaveItems();

        // Refresh the collection to update display
        var index = Items.IndexOf(SelectedItem);
        LoadItems();
        if (index >= 0 && index < Items.Count)
            SelectedItem = Items[index];
    }

    [RelayCommand]
    protected void Delete()
    {
        if (SelectedItem == null) return;

        Items.Remove(SelectedItem);
        SaveItems();
        ClearFields();
    }

    [RelayCommand]
    protected void ClearFields()
    {
        ItemBrand = string.Empty;
        ItemModel = string.Empty;
        ItemIso = 0;
        ItemVersion = string.Empty;
        SelectedItem = null;
    }

    public void Refresh()
    {
        LoadItems();
    }
}

// Specific ViewModels for each entity type
public class ScannerManagementViewModel : ManagementViewModel<Scanner>
{
    public ScannerManagementViewModel() : base(
        () => new DataService().LoadScanners(),
        list => new DataService().SaveScanners(list)) { }
}

public class CameraManagementViewModel : ManagementViewModel<Camera>
{
    public CameraManagementViewModel() : base(
        () => new DataService().LoadCameras(),
        list => new DataService().SaveCameras(list)) { }
}

public class LensManagementViewModel : ManagementViewModel<Lens>
{
    public LensManagementViewModel() : base(
        () => new DataService().LoadLenses(),
        list => new DataService().SaveLenses(list)) { }
}

public class FilmStockManagementViewModel : ManagementViewModel<FilmStock>
{
    public FilmStockManagementViewModel() : base(
        () => new DataService().LoadFilmStocks(),
        list => new DataService().SaveFilmStocks(list)) { }
}

public class SoftwareManagementViewModel : ManagementViewModel<ScanningSoftware>
{
    public SoftwareManagementViewModel() : base(
        () => new DataService().LoadSoftware(),
        list => new DataService().SaveSoftware(list)) { }
}
