using System;

namespace FilmEXIF.Models;

public class FilmStock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int ISO { get; set; }

    public FilmStock() { }

    public FilmStock(string brand, string model, int iso)
    {
        Brand = brand;
        Model = model;
        ISO = iso;
    }

    public override string ToString() => $"{Brand} {Model} (ISO {ISO})";
}
