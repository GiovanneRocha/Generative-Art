using Impressor.Core.Art;
using Impressor.Core.Utils;

if (args.Length == 0)
{
    Console.WriteLine("Impressor CLI
Usage: flow <w> <h> [steps] [scale] [seed] [palette] | rd <w> <h> [iter] [feed] [kill] [palette]");
    return;
}

if (args[0] == "flow")
{
    int w = int.Parse(args.ElementAtOrDefault(1) ?? "1600");
    int h = int.Parse(args.ElementAtOrDefault(2) ?? "900");
    int steps = int.Parse(args.ElementAtOrDefault(3) ?? "9000");
    float scale = float.Parse(args.ElementAtOrDefault(4) ?? "0.008");
    int seed = int.Parse(args.ElementAtOrDefault(5) ?? "42");
    var pal = args.ElementAtOrDefault(6) is string p ? PaletteRegistry.Get(p) : new VillaresBluePalette();
    using var img = FlowField.Render(w, h, steps, scale, seed, pal);
    var bytes = ImageWriter.ToPngBytes(img);
    File.WriteAllBytes("flow.png", bytes);
    Console.WriteLine("Saved flow.png");
}
else if (args[0] == "rd")
{
    int w = int.Parse(args.ElementAtOrDefault(1) ?? "800");
    int h = int.Parse(args.ElementAtOrDefault(2) ?? "800");
    int it = int.Parse(args.ElementAtOrDefault(3) ?? "2000");
    float f = float.Parse(args.ElementAtOrDefault(4) ?? "0.055");
    float k = float.Parse(args.ElementAtOrDefault(5) ?? "0.062");
    var pal = args.ElementAtOrDefault(6) is string p ? PaletteRegistry.Get(p) : new InfernoPalette();
    using var img = ReactionDiffusion.Simulate(w, h, it, f, k);
    var bytes = ImageWriter.ToPngBytes(img);
    File.WriteAllBytes("rd.png", bytes);
    Console.WriteLine("Saved rd.png");
}
else
{
    Console.WriteLine("Unknown command");
}
