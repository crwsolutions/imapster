using System.Drawing;
using System.Drawing.Imaging;

foreach (var f in args)
{
    try
    {
        using var bmp = new Bitmap(f);
        int w = bmp.Width, h = bmp.Height;
        int total = w * h;
        double white = 0, nearWhite = 0, colored = 0, dark = 0;
        double sumR = 0, sumG = 0, sumB = 0;
        var hist = new Dictionary<(int,int,int), int>();
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var px = bmp.GetPixel(x, y);
                int R = px.R, G = px.G, B = px.B;
                sumR += R; sumG += G; sumB += B;
                int mn = Math.Min(R, Math.Min(G, B)); int mx = Math.Max(R, Math.Max(G, B));
                int sat = mx - mn; int lum = (R + G + B) / 3;
                if (mn >= 245) white++;
                else if (mn >= 200) nearWhite++;
                if (sat > 40 && lum < 245) colored++;
                if (lum < 100) dark++;
                var key = (R / 32, G / 32, B / 32);
                hist[key] = hist.TryGetValue(key, out var c) ? c + 1 : 1;
            }
        Console.WriteLine($"\n=== {Path.GetFileName(f)} : {w}x{h} ===");
        Console.WriteLine($"  avg RGB = ({sumR / total:0.0}, {sumG / total:0.0}, {sumB / total:0.0})");
        Console.WriteLine($"  pureWhite: {white * 100.0 / total:0.0}%   nearWhite: {nearWhite * 100.0 / total:0.0}%   colored(sat>40): {colored * 100.0 / total:0.0}%   dark: {dark * 100.0 / total:0.0}%");
        Console.WriteLine("  top colors:");
        foreach (var (k, v) in hist.OrderByDescending(k => k.Value).Take(8))
            Console.WriteLine($"    rgb({k.Item1 * 32},{k.Item2 * 32},{k.Item3 * 32}) : {v} px ({v * 100.0 / total:0.0}%)");
        string verdict = (colored * 100.0 / total > 20) ? "COLORFUL -> real logo" : (white * 100.0 / total > 70 ? "MOSTLY WHITE -> placeholder/[OBJ]" : "mixed");
        Console.WriteLine($"  VERDICT: {verdict}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{Path.GetFileName(f)}: ERROR: {ex.Message}");
    }
}
