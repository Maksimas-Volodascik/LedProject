using System.Drawing;
using LedProject;

public class Fader : IEffect
{
    public string Name => "Fader Effect";
    public int SwitchDuration => 60; //seconds
    public int WaitDuration => 20; //milliseconds
    private IReadOnlyList<Color> _baseColor = new[] { Color.FromArgb(255, 0, 0), Color.FromArgb(255, 0, 255)} ;
    private Color _ledOff = Color.FromArgb(0, 0, 0);
    private const int MaxBrightnessSteps = 100;
    private double Gamma = 2.2;
    private int _step = MaxBrightnessSteps;
    private Color[] _defaultLedColors;
    private bool _fadingOut = false;
    private bool _isColorSet = false;
    private int _colorOrder = 0;

    public void Render(LedLayout ledLayout, Color[] colors)
    {
        if (_baseColor.Count == 0)
                return;

        if (_isColorSet == false)
        {
            _defaultLedColors = new Color[ledLayout.PixelCount];
            for (int i = 0; i < ledLayout.PixelCount; i++)
            {
                if (i % 2 == 1)
                {
                    _defaultLedColors[i] = _baseColor[_colorOrder];
                    _colorOrder = (_colorOrder + 1) % _baseColor.Count;
                }
                else
                {
                    _defaultLedColors[i] = _ledOff;
                }
            }
            _isColorSet = true;
        }
        else
        {
            _step += _fadingOut ? 1 : -1;

            if (_step >= MaxBrightnessSteps) _fadingOut = false;  
            else if (_step <= 0)          _fadingOut = true;   
        }

        double t = 1.0 - (double) _step / MaxBrightnessSteps;
        double level = Math.Pow(t, Gamma);

        for (int i = 0; i < ledLayout.PixelCount; i++)
        {
            Color c = _defaultLedColors[i];
            colors[i] = Color.FromArgb(
                (int)(c.R * level),
                (int)(c.G * level),
                (int)(c.B * level));
        }
    }
    public void Reset(IReadOnlyList<Color> palette)
    {
        _step = MaxBrightnessSteps;
        _isColorSet = false;
        _fadingOut = false;
        _colorOrder = 0;
        _baseColor = palette;
    }
}