namespace LedProject;
using System.Device.Spi;
using System.Drawing;
using Iot.Device.Ws28xx;
class Program
{
    private const int PixelCount = 50;

    private static void Main()
    {
        using var spi = SpiDevice.Create(new SpiConnectionSettings(0, 0)
        {
            ClockFrequency = 2_400_000,
            Mode = SpiMode.Mode0,
            DataBitLength = 8
        });
        var strip = new Ws2812b(spi, PixelCount);

        int position = 0;
var rand = new Random();

        while (true)
        {
            Color c = Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256));
            strip.Image.Clear();
            strip.Image.SetPixel(position, 0, c);
            strip.Update();

            position = (position+1)% PixelCount;

            Thread.Sleep(50);
        }

        strip.Image.Clear();
        strip.Update();
    }
}
