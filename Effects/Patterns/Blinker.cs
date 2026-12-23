using System.Drawing;
using LedProject;

public class Blinker : IEffect
{
    public string Name => "Blinker Effect";
    public int SwitchDuration => 5; //seconds
    public int WaitDuration => 500; //milliseconds
    private IReadOnlyList<Color> _baseColor = new[] { Color.FromArgb(255, 0, 0), Color.FromArgb(255, 0, 255)} ;
    private Color _ledOff = Color.FromArgb(0, 0, 0);
    private bool _isTurningOn = true;
    private double _brightness = 0.5;
    private int _colorOrder = 0;

    public void Render(LedLayout ledLayout, Color[] colors)
    {
        if (_baseColor.Count == 0)
            return;

        for (int i = 0; i < ledLayout.PixelCount; i++)
        {
            if (i % 2 == 1)
            {
                colors[i] = _baseColor[_colorOrder];
                _colorOrder = (_colorOrder + 1) % _baseColor.Count;
            }
            else
            {
                colors[i] = _ledOff;
            }
        }
    }
    public void Reset(IReadOnlyList<Color> palette)
    {
        _isTurningOn = true;
        _brightness = 0.5;
        _colorOrder = 0;
        _baseColor = palette;
    }
}