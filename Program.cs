namespace LedProject;

public class Program
{
    private const int PixelCount = 350;

    private static void Main()
    {
        var leds = new LedLayout([50, 45, 30, 20, 10]);
        var strip = new LedStrip(leds.PixelCount);
        

        /*Color baseColor = Color.BlueViolet;
        while (true)
        {
            for (int i = 0; i < PixelCount; i++)
            {
                double opacity = 0.5 + 0.5 * Math.Sin(i * 0.4);
                opacity = opacity * opacity;                   
                Color c = Color.FromArgb(
                    (int)(baseColor.R * opacity),
                    (int)(baseColor.G * opacity),
                    (int)(baseColor.B * opacity));
                strip.Image.SetPixel(i, 0, c);
            }

            strip.Update();
            Thread.Sleep(500);
        }*/
    }
}
