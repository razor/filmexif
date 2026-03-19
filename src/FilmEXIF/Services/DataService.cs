using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using FilmEXIF.Models;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace FilmEXIF.Services;

public class DataService
{
    private static readonly string DataFolder;

    private static readonly string ScannersFile;
    private static readonly string CamerasFile;
    private static readonly string LensesFile;
    private static readonly string FilmsFile;
    private static readonly string SoftwareFile;
    private static readonly string SettingsFile;

    private readonly ISerializer _serializer;
    private readonly IDeserializer _deserializer;

    static DataService()
    {
        // For .NET Core, the executable path may be in a different location
        // Use the base directory of the app
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        DataFolder = Path.Combine(baseDir, "data");

        ScannersFile = Path.Combine(DataFolder, "scanners.yaml");
        CamerasFile = Path.Combine(DataFolder, "cameras.yaml");
        LensesFile = Path.Combine(DataFolder, "lenses.yaml");
        FilmsFile = Path.Combine(DataFolder, "films.yaml");
        SoftwareFile = Path.Combine(DataFolder, "software.yaml");
        SettingsFile = Path.Combine(DataFolder, "settings.yaml");

        if (!Directory.Exists(DataFolder))
            Directory.CreateDirectory(DataFolder);
    }

    public DataService()
    {
        _serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        _deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();
    }

    // Scanners
    public List<Scanner> LoadScanners() => Load<Scanner>(ScannersFile);
    public void SaveScanners(List<Scanner> scanners) => Save(ScannersFile, scanners);

    // Cameras
    public List<Camera> LoadCameras() => Load<Camera>(CamerasFile);
    public void SaveCameras(List<Camera> cameras) => Save(CamerasFile, cameras);

    // Lenses
    public List<Lens> LoadLenses() => Load<Lens>(LensesFile);
    public void SaveLenses(List<Lens> lenses) => Save(LensesFile, lenses);

    // Film Stocks
    public List<FilmStock> LoadFilmStocks() => Load<FilmStock>(FilmsFile);
    public void SaveFilmStocks(List<FilmStock> films) => Save(FilmsFile, films);

    // Scanning Software
    public List<ScanningSoftware> LoadSoftware() => Load<ScanningSoftware>(SoftwareFile);
    public void SaveSoftware(List<ScanningSoftware> software) => Save(SoftwareFile, software);

    // App Settings
    public AppSettings LoadSettings()
    {
        try
        {
            if (File.Exists(SettingsFile))
            {
                var yaml = File.ReadAllText(SettingsFile);
                if (!string.IsNullOrWhiteSpace(yaml))
                {
                    return _deserializer.Deserialize<AppSettings>(yaml) ?? new AppSettings();
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading settings: {ex.Message}");
        }
        return new AppSettings();
    }

    public void SaveSettings(AppSettings settings)
    {
        try
        {
            var yaml = _serializer.Serialize(settings);
            File.WriteAllText(SettingsFile, yaml);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving settings: {ex.Message}");
        }
    }

    private List<T> Load<T>(string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                var yaml = File.ReadAllText(filePath);
                if (!string.IsNullOrWhiteSpace(yaml))
                {
                    var result = _deserializer.Deserialize<List<T>>(yaml);
                    return result ?? new List<T>();
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading {filePath}: {ex.Message}");
        }
        return new List<T>();
    }

    private void Save<T>(string filePath, List<T> items)
    {
        try
        {
            var yaml = _serializer.Serialize(items);
            File.WriteAllText(filePath, yaml);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving {filePath}: {ex.Message}");
        }
    }
}
