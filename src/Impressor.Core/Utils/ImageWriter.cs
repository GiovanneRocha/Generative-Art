using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;

namespace Impressor.Core.Utils;

public static class ImageWriter
{
    public static byte[] ToPngBytes(Image<Rgba32> img)
    {
        using var ms = new MemoryStream();
        img.Save(ms, new PngEncoder(){ ColorType = PngColorType.RgbWithAlpha });
        return ms.ToArray();
    }
}
