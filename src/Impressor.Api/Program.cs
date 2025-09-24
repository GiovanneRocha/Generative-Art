using Impressor.Core.Art;
using Impressor.Core.Utils;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/art/flow"));

app.MapGet("/palettes", () => Results.Json(PaletteRegistry.All.Keys));

app.MapGet("/art/flow", (int w, int h, int steps, float scale, int seed, string? palette) =>
{
    w = w <= 0 ? 1600 : w; h = h <= 0 ? 900 : h; steps = steps <= 0 ? 9000 : steps; scale = scale <= 0 ? 0.008f : scale;
    var pal = palette is null ? new VillaresBluePalette() : PaletteRegistry.Get(palette);
    using var img = FlowField.Render(w, h, steps, scale, seed, pal);
    return Results.File(ImageWriter.ToPngBytes(img), "image/png");
});

app.MapGet("/art/rd", (int w, int h, int it, float f, float k, string? palette) =>
{
    w = w <= 0 ? 800 : w; h = h <= 0 ? 800 : h; it = it <= 0 ? 2000 : it; f = f <= 0 ? 0.055f : f; k = k <= 0 ? 0.062f : k;
    var pal = palette is null ? new InfernoPalette() : PaletteRegistry.Get(palette);
    using var img = ReactionDiffusion.Simulate(w, h, it, f, k, 0.16f, 0.08f, pal);
    return Results.File(ImageWriter.ToPngBytes(img), "image/png");
});

app.Run();
