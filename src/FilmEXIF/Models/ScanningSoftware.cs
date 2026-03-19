using System;

namespace FilmEXIF.Models;

public class ScanningSoftware
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;

    public ScanningSoftware() { }

    public ScanningSoftware(string name, string version)
    {
        Name = name;
        Version = version;
    }

    public override string ToString() => $"{Name} {Version}".Trim();
}
