using System.Device.Spi;
using System.Drawing;
using System.Drawing.Drawing2D;
using Iot.Device.ExplorerHat;
using Iot.Device.Ws28xx;

public class LedStrip
{
    public double MaxBrightness = 0.09;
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
        strip.Image.Clear();
        for (int i = 0; i < PixelCount; i++)
        {
            Color c = Color.FromArgb(
                    (int)(colors[i].G * MaxBrightness),
                    (int)(colors[i].R * MaxBrightness),
                    (int)(colors[i].B * MaxBrightness));
            strip.Image.SetPixel(i, 0, c);
            
        }
        strip.Update();
    }
}