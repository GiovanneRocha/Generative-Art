using SixLabors.ImageSharp.PixelFormats;

namespace Impressor.Core.Art;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class PaletteAttribute : Attribute
{
    public string Name { get; }
    public PaletteAttribute(string name) => Name = name;
}

public interface IPalette
{
    Rgba32 Map(float t);
}

[Palette("VillaresBlue")] // homenagem às suas cores favoritas
public sealed class VillaresBluePalette : IPalette
{
    public Rgba32 Map(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        var r = (byte)(4 + 50 * (1 - t));
        var g = (byte)(84 + 80 * (1 - t));
        var b = (byte)(148 + 100 * t);
        return new Rgba32(r, g, b);
    }
}

[Palette("Inferno")] // inspirada no mapa de cores científico
public sealed class InfernoPalette : IPalette
{
    public Rgba32 Map(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        // simples gradiente: preto -> laranja -> amarelo
        if (t < 0.5f)
        {
            var k = t / 0.5f;
            return new Rgba32((byte)(255 * k * 0.8f), (byte)(100 * k), (byte)(20 * k));
        }
        else
        {
            var k = (t - 0.5f) / 0.5f;
            return new Rgba32( (byte)(204 + 51 * k), (byte)(50 + 205 * k), (byte)(20 + 10 * k) );
        }
    }
}
