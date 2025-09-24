using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace Impressor.Core.Art;

public static class FlowField
{
    public static Image<Rgba32> Render(int width, int height, int steps = 9000, float scale = 0.01f, int seed = 42, IPalette? palette = null)
    {
        palette ??= new VillaresBluePalette();
        var rnd = new Random(seed);
        using var img = new Image<Rgba32>(width, height, new Rgba32(0,0,0));
        var acc = new float[width * height];

        for (int p = 0; p < steps; p++)
        {
            float x = rnd.NextSingle() * (width - 1);
            float y = rnd.NextSingle() * (height - 1);
            for(int i=0;i<200;i++)
            {
                float a = (Noise.Perlin(x * scale, y * scale) * 2f - 1f) * MathF.PI; // direção
                x += MathF.Cos(a);
                y += MathF.Sin(a);
                if (x < 1 || y < 1 || x >= width-1 || y >= height-1) break;
                acc[(int)y * width + (int)x] += 0.02f;
            }
        }

        var output = img.Clone();
        output.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < height; y++)
            {
                var row = accessor.GetRowSpan(y);
                for (int x = 0; x < width; x++)
                {
                    float t = MathF.Tanh(acc[y*width + x]);
                    row[x] = palette.Map(t);
                }
            }
        });
        return output;
    }
}
