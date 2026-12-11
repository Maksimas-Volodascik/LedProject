using System.Drawing;
using LedProject;

public class RedBlinker : IEffect
{
    public string Name => "Red Blinker Effect";

    public void Render(LedLayout ledLayout, Color[] colors)
    {
        for (int i = 0; i < ledLayout.PixelCount; i++)
        {
            colors[i] = Color.Red;
        }
    }
}