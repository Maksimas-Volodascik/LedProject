using System.Device.Spi;
using System.Drawing;
using Iot.Device.ExplorerHat;
using Iot.Device.Ws28xx;

public class LedStrip
{
    public double MaxBrightness = 0.8;
    public int PixelCount;
    private readonly SpiDevice spi;
    private readonly Ws2812b strip;  
    public LedStrip(int pixelCount)
    {
        PixelCount = pixelCount;
        spi = SpiDevice.Create(new SpiConnectionSettings(0, 0)
        {
            ClockFrequency = 2_400_000,
            Mode = SpiMode.Mode0,
            DataBitLength = 8
        });
        strip = new Ws2812b(spi, PixelCount);
    }

    public void Show(Color[] colors)
    {
        for (int i = 0; i < PixelCount; i++)
        {
            strip.Image.SetPixel(i, 0, colors[i]);
        }
        strip.Update();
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