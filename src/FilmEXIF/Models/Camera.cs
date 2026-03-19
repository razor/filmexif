using System;

namespace FilmEXIF.Models;

public class Camera
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;

    public Camera() { }

    public Camera(string brand, string model)
    {
        Brand = brand;
        Model = model;
    }

    public override string ToString() => $"{Brand} {Model}".Trim();
}
