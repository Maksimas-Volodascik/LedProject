using System.Drawing;
using LedProject;

public class Spinner : IEffect
{
    public string Name => "Spinner Effect";
    public int SwitchDuration => 60; //seconds
    public int WaitDuration => 50; //milliseconds
    private IReadOnlyList<Color> _baseColor = new[] { Color.FromArgb(255, 0, 0), Color.FromArgb(255, 0, 255)} ;
    private Color _ledOff = Color.FromArgb(0, 0, 0);
    private double _clockPosition = 0;

    public void Render(LedLayout ledLayout, Color[] colors)
    {
        if (_baseColor.Count == 0)
            return;

        for (int i = 0; i < ledLayout.PixelCount; i++)
        {
            double distance = ledLayout.PosOfPixel[i] - _clockPosition;

            distance = (distance + 1.0) % 1.0;

            if (_baseColor.Count == 1)
            {          
                if (distance < 0.0)
                    distance += 1.0;

                if (distance > 0.0 && distance <= 0.5)
                {
                    colors[i] = _baseColor[0];
                }
                else
                {              
                    colors[i] = _ledOff;
                }
            }
            else
            {
                int side = (int)(distance * _baseColor.Count); 
                side = Math.Clamp(side, 0, _baseColor.Count - 1);
                colors[i] = _baseColor[side];
            }
        }
        _clockPosition = (_clockPosition + 0.01) % 1.0;
    }
    public void Reset(IReadOnlyList<Color> palette)
    {
        _clockPosition = 0;
        _baseColor = palette;
    }
}