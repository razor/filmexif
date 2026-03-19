using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using FilmEXIF.Models;

namespace FilmEXIF.Services;

public class ExifService
{
    private static readonly string[] SupportedExtensions = { ".tif", ".tiff", ".jpg", ".jpeg", ".dng" };

    // exiftool path - look in app directory first, then system PATH
    private static string? _exiftoolPath;

    private static string GetExiftoolPath()
    {
        if (_exiftoolPath != null)
            return _exiftoolPath;

        // Try app directory first
        var appDir = AppDomain.CurrentDomain.BaseDirectory;
        var localExiftool = Path.Combine(appDir, "exiftool.exe");
        if (File.Exists(localExiftool))
        {
            _exiftoolPath = localExiftool;
            return _exiftoolPath;
        }

        // Try system PATH
        var systemPath = Environment.GetEnvironmentVariable("PATH");
        if (systemPath != null)
        {
            foreach (var path in systemPath.Split(Path.PathSeparator))
            {
                var exiftool = Path.Combine(path, "exiftool.exe");
                if (File.Exists(exiftool))
                {
                    _exiftoolPath = exiftool;
                    return _exiftoolPath;
                }
            }
        }

        // Return the name and hope it's in PATH
        _exiftoolPath = "exiftool.exe";
        return _exiftoolPath;
    }

    public static bool IsSupportedFile(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        return SupportedExtensions.Contains(ext);
    }

    public static List<string> GetImageFiles(string folderPath)
    {
        if (!Directory.Exists(folderPath))
            return new List<string>();

        return Directory.GetFiles(folderPath)
            .Where(f => IsSupportedFile(f))
            .OrderBy(f => f)
            .ToList();
    }

    public bool WriteExifData(string filePath, FilmStock film, Camera camera, Lens lens,
        Scanner scanner, ScanningSoftware software, DateTime dateLoaded, DateTime dateFinished,
        DateTime dateProcessed, DateTime dateScanned)
    {
        try
        {
            var exiftool = GetExiftoolPath();

            // Build arguments for exiftool
            var args = new StringBuilder();

            // DateTimeOriginal - 胶卷启用日期
            args.Append($"-DateTimeOriginal=\"{dateLoaded:yyyy:MM:dd HH:mm:ss}\" ");

            // DateTimeDigitized - 胶卷扫描日期
            args.Append($"-DateTimeDigitized=\"{dateScanned:yyyy:MM:dd HH:mm:ss}\" ");

            // Make - 相机品牌
            if (!string.IsNullOrEmpty(camera.Brand))
                args.Append($"-Make=\"{camera.Brand}\" ");

            // Model - 相机型号
            if (!string.IsNullOrEmpty(camera.Model))
                args.Append($"-Model=\"{camera.Model}\" ");

            // LensMake - 镜头品牌
            if (!string.IsNullOrEmpty(lens.Brand))
                args.Append($"-LensMake=\"{lens.Brand}\" ");

            // LensModel - 镜头型号
            if (!string.IsNullOrEmpty(lens.Model))
                args.Append($"-LensModel=\"{lens.Model}\" ");

            // ISO
            if (film.ISO > 0)
                args.Append($"-ISO={film.ISO} ");

            // ProcessingSoftware - 扫描软件名称和版本
            if (software != null)
            {
                var softwareInfo = string.IsNullOrEmpty(software.Version)
                    ? software.Name
                    : $"{software.Name} {software.Version}";
                if (!string.IsNullOrEmpty(softwareInfo))
                    args.Append($"-ProcessingSoftware=\"{softwareInfo}\" ");
            }

            // ImageDescription - 存储额外信息
            var imageDescParts = new List<string>();

            imageDescParts.Add($"Shot: {dateLoaded:yyyy-MM-dd} ~ {dateFinished:yyyy-MM-dd}");
            imageDescParts.Add($"Developed: {dateProcessed:yyyy-MM-dd}");

            if (scanner != null)
            {
                var scannerInfo = string.IsNullOrEmpty(scanner.Model)
                    ? scanner.Brand
                    : $"{scanner.Brand} {scanner.Model}";
                imageDescParts.Add($"Scanner: {scannerInfo}");
            }

            var imageDesc = string.Join("; ", imageDescParts);
            if (!string.IsNullOrEmpty(imageDesc))
                args.Append($"-ImageDescription=\"{imageDesc}\" ");

            // Add the file path
            args.Append($"\"{filePath}\"");

            // Execute exiftool (overwrite_original to avoid creating _original backup files)
            var psi = new ProcessStartInfo
            {
                FileName = exiftool,
                Arguments = "-overwrite_original " + args.ToString(),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process == null)
            {
                System.Diagnostics.Debug.WriteLine("Failed to start exiftool process");
                return false;
            }

            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit(30000); // 30 second timeout

            if (process.ExitCode != 0)
            {
                System.Diagnostics.Debug.WriteLine($"exiftool error: {error}");
                return false;
            }

            System.Diagnostics.Debug.WriteLine($"exiftool success: {output}");
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error writing EXIF to {filePath}: {ex.Message}");
            System.Diagnostics.Debug.WriteLine(ex.StackTrace);
            return false;
        }
    }

    public (int success, int failed) ProcessFolder(string folderPath, FilmStock film, Camera camera,
        Lens lens, Scanner scanner, ScanningSoftware software, DateTime dateLoaded, DateTime dateFinished,
        DateTime dateProcessed, DateTime dateScanned, Action<int, int>? progressCallback = null)
    {
        var files = GetImageFiles(folderPath);
        int success = 0;
        int failed = 0;

        for (int i = 0; i < files.Count; i++)
        {
            var file = files[i];
            if (WriteExifData(file, film, camera, lens, scanner, software,
                dateLoaded, dateFinished, dateProcessed, dateScanned))
            {
                success++;
            }
            else
            {
                failed++;
            }

            progressCallback?.Invoke(i + 1, files.Count);
        }

        return (success, failed);
    }
}
