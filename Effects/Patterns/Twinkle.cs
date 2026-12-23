using System.Drawing;
using LedProject;

public class Twinkle : IEffect
{
    public string Name => "Layer Bounce Effect";
    public int SwitchDuration => 45; //seconds
    public int WaitDuration => 40; //milliseconds
     private const double BaseLevel = 0.04;              
    private const double StartChancePerSecond = 0.03; 
    private const int MinFadeMs = 400;             
    private const int MaxFadeMs = 1200;          
    private static readonly Color Fallback = Color.FromArgb(255, 170, 80);   
 
    private IReadOnlyList<Color> _palette = new[] { Fallback };
    private double[] _level = Array.Empty<double>();    
    private double[] _step = Array.Empty<double>();   
    private int[] _colorIndex = Array.Empty<int>();    

    public void Reset(IReadOnlyList<Color> palette)
    {
        _palette = palette.Count > 0 ? palette : new[] { Fallback };
        _level = Array.Empty<double>();
        _step = Array.Empty<double>();
        _colorIndex = Array.Empty<int>();
    }
 
    public void Render(LedLayout ledLayout, Color[] colors)
    {
        int count = ledLayout.PixelCount;
        if (_level.Length != count)
            CreateState(count);
 
        double frameMs = Math.Max(1, WaitDuration);
        double startChance = StartChancePerSecond * frameMs / 1000.0;
 
        for (int i = 0; i < count; i++)
        {
            if (_step[i] == 0)
            {
                if (Random.Shared.NextDouble() < startChance)
                {
                    _step[i] = frameMs / Random.Shared.Next(MinFadeMs, MaxFadeMs + 1);
                    _colorIndex[i] = Random.Shared.Next(_palette.Count);
                }
            }
            else
            {
                _level[i] += _step[i];
                if (_level[i] >= 1)
                {
                    _level[i] = 1;
                    _step[i] = -_step[i];  
                }
                else if (_level[i] <= 0)
                {
                    _level[i] = 0;
                    _step[i] = 0;         
                }
            }
 
            double brightness = BaseLevel + (1 - BaseLevel) * _level[i] * _level[i];
            colors[i] = Scale(_palette[_colorIndex[i]], brightness);
        }
    }
 
    private void CreateState(int count)
    {
        _level = new double[count];
        _step = new double[count];
        _colorIndex = new int[count];
        for (int i = 0; i < count; i++)
            _colorIndex[i] = Random.Shared.Next(_palette.Count);  
    }
 
    private static Color Scale(Color c, double level) =>
        Color.FromArgb((int)(c.R * level), (int)(c.G * level), (int)(c.B * level));
}