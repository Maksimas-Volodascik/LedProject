using System.Drawing;
using LedProject;

public class Snowfall : IEffect
{
    public string Name => "Layer Bounce Effect";
    public int SwitchDuration => 45; //seconds
    public int WaitDuration => 40; //milliseconds
    private static readonly Color Snow = Color.FromArgb(180, 200, 255);   // LED-tuned cool white
    private const double BackgroundLevel = 0.03;// background brightness (0..1)
    private const double FlakesPerSecond = 4.0;
    private const double MinSpeed = 1.5; // layers per second
    private const double MaxSpeed = 3.0;
    private const double MaxDrift = 0.03; // turns per second, sideways
    private const double LandingAmount = 0.6; // how much snow one flake adds to the bottom ring
    private const double MeltPerSecond = 0.25; // how fast settled snow fades
 
    private sealed class Flake
    {
        public double Angle;    // position around the tree, 0..1 (same scale as PosOfPixel)
        public double Height;   // in layers: starts at the top layer, 0 = bottom
        public double Speed;    // layers per second
        public double Drift;    // turns per second
    }
    private Color _background = Color.Black;
    private readonly List<Flake> _flakes = new();
    private double _spawnDebt;                              // fraction of a flake owed to the next frame
    private double[] _settled = Array.Empty<double>();      // snow lying on each pixel, 0..1
    private double[] _snow = Array.Empty<double>();         // snow on each pixel this frame, 0..1
 
    // Derived from the layout, built once per layout
    private LedLayout? _layout;
    private List<int>[] _pixelsByLayer = Array.Empty<List<int>>();
 
    public void Reset(IReadOnlyList<Color> palette)
    {
        _background = palette.Count > 0 ? Scale(palette[0], BackgroundLevel) : Color.Black;
        _flakes.Clear();
        _spawnDebt = 0;
        _settled = Array.Empty<double>();
    }
 
    public void Render(LedLayout ledLayout, Color[] colors)
    {
        int count = ledLayout.PixelCount;
        int topLayer = ledLayout.LayerCount - 1;
        if (topLayer < 0)
        {
            Array.Fill(colors, Color.Black);
            return;
        }
 
        if (_layout != ledLayout)
            IndexLayers(ledLayout);
        if (_settled.Length != count)
        {
            _settled = new double[count];
            _snow = new double[count];
        }
 
        double dt = Math.Max(1, WaitDuration) / 1000.0;  
        Spawn(dt, topLayer);
 
        for (int i = 0; i < count; i++)
        {
            _settled[i] = Math.Max(0, _settled[i] - MeltPerSecond * dt);
            _snow[i] = _settled[i];
        }

        for (int f = _flakes.Count - 1; f >= 0; f--)
        {
            Flake flake = _flakes[f];
            flake.Height -= flake.Speed * dt;
            flake.Angle = WrapToUnit(flake.Angle + flake.Drift * dt);
 
            if (flake.Height <= 0)
            {
                int landed = Nearest(0, flake.Angle, ledLayout);
                if (landed >= 0)
                    _settled[landed] = Math.Min(1, _settled[landed] + LandingAmount);
                _flakes.RemoveAt(f);
                continue;
            }

            int lower = (int)Math.Floor(flake.Height);
            double toUpper = flake.Height - lower;
            Light(lower, flake.Angle, 1 - toUpper, ledLayout);
            Light(lower + 1, flake.Angle, toUpper, ledLayout);
        }
 
        for (int i = 0; i < count; i++)
        {
            double s = Math.Min(1, _snow[i]);
            colors[i] = s > 0 ? Blend(_background, Snow, s * s) : _background; 
        }
    }
 
    private void Spawn(double dt, int topLayer)
    {
        _spawnDebt += FlakesPerSecond * dt;
        while (_spawnDebt >= 1)
        {
            _spawnDebt -= 1;
            _flakes.Add(new Flake
            {
                Angle = Random.Shared.NextDouble(),
                Height = topLayer,
                Speed = MinSpeed + Random.Shared.NextDouble() * (MaxSpeed - MinSpeed),
                Drift = (Random.Shared.NextDouble() * 2 - 1) * MaxDrift
            });
        }
    }
 
    private void Light(int layer, double angle, double amount, LedLayout layout)
    {
        if (amount <= 0)
            return;
        int p = Nearest(layer, angle, layout);
        if (p >= 0)
            _snow[p] = Math.Max(_snow[p], amount);
    }

    private int Nearest(int layer, double angle, LedLayout layout)
    {
        if (layer < 0 || layer >= _pixelsByLayer.Length)
            return -1;
 
        int best = -1;
        double bestDistance = double.MaxValue;
        foreach (int i in _pixelsByLayer[layer])
        {
            double d = CircularDistance(layout.PosOfPixel[i], angle);
            if (d < bestDistance)
            {
                bestDistance = d;
                best = i;
            }
        }
        return best;
    }
 
    private void IndexLayers(LedLayout layout)
    {
        _pixelsByLayer = new List<int>[layout.LayerCount];
        for (int l = 0; l < _pixelsByLayer.Length; l++)
            _pixelsByLayer[l] = new List<int>();
 
        for (int i = 0; i < layout.PixelCount; i++)
        {
            int l = layout.LayerOfPixel[i];
            if (l >= 0 && l < _pixelsByLayer.Length)
                _pixelsByLayer[l].Add(i);
        }
        _layout = layout;
    }
    private static double WrapToUnit(double x) => (x % 1.0 + 1.0) % 1.0;
    private static double CircularDistance(double a, double b)
    {
        double d = Math.Abs(a - b) % 1.0;
        return Math.Min(d, 1 - d);
    }
 
    private static Color Scale(Color c, double level) =>
        Color.FromArgb((int)(c.R * level), (int)(c.G * level), (int)(c.B * level));
 
    private static Color Blend(Color from, Color to, double t) =>
        Color.FromArgb(
            (int)(from.R + (to.R - from.R) * t),
            (int)(from.G + (to.G - from.G) * t),
            (int)(from.B + (to.B - from.B) * t));
}
 