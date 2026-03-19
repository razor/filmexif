namespace FilmEXIF.Models;

public class AppSettings
{
    public Guid? LastFilmId { get; set; }
    public Guid? LastCameraId { get; set; }
    public Guid? LastLensId { get; set; }
    public Guid? LastScannerId { get; set; }
    public Guid? LastSoftwareId { get; set; }
    public string? LastFilmLoadedDate { get; set; }
    public string? LastFilmFinishedDate { get; set; }
    public string? LastFilmProcessedDate { get; set; }
    public string? LastFilmScannedDate { get; set; }
}
