using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Impressor.Core.Art;

public static class ReactionDiffusion
{
    public static Image<Rgba32> Simulate(int width, int height, int iterations = 2000, float feed = 0.055f, float kill = 0.062f, float du = 0.16f, float dv = 0.08f, IPalette? palette = null)
    {
        palette ??= new InfernoPalette();
        var U = new float[width * height];
        var V = new float[width * height];
        for (int i=0;i<U.Length;i++) U[i] = 1f;
        // seed quad
        for (int y = height/2 - 10; y < height/2 + 10; y++)
            for (int x = width/2 - 10; x < width/2 + 10; x++)
                V[y*width + x] = 1f;

        float[] U2 = new float[U.Length];
        float[] V2 = new float[V.Length];
        float dt = 1.0f;

        for (int it=0; it<iterations; it++)
        {
            for (int y=1; y<height-1; y++)
            for (int x=1; x<width-1; x++)
            {
                int i = y*width + x;
                float u = U[i];
                float v = V[i];
                float lapU = U[i-1] + U[i+1] + U[i-width] + U[i+width] - 4*u;
                float lapV = V[i-1] + V[i+1] + V[i-width] + V[i+width] - 4*v;
                float uvv = u*v*v;
                U2[i] = u + (du*lapU - uvv + feed*(1-u)) * dt;
                V2[i] = v + (dv*lapV + uvv - (kill + feed)*v) * dt;
            }
            // swap
            (U, U2) = (U2, U);
            (V, V2) = (V2, V);
        }

        var img = new Image<Rgba32>(width, height);
        img.ProcessPixelRows(accessor =>
        {
            for (int y=0; y<height; y++)
            {
                var row = accessor.GetRowSpan(y);
                for (int x=0; x<width; x++)
                {
                    float t = U[y*width + x];
                    row[x] = palette.Map(t);
                }
            }
        });
        return img;
    }
}
