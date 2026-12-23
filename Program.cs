using System.Drawing;

namespace LedProject;

public class Program
{
    private const int PixelCount = 350;

    private static void Main()
    {
        var ledLayout = new LedLayout([50, 48, 47, 38, 41, 33, 28, 25, 21, 15, 4]);
        var strip = new LedStrip(ledLayout.PixelCount);
        var effects = new IEffect[] {new Twinkle(),  new Fader(), new Blinker(), new Spinner(), new LayerBounce(), new Snowfall()};
        
        Color[] colors = new Color[ledLayout.PixelCount];

        var clock = System.Diagnostics.Stopwatch.StartNew();

        Random rnd = new Random();
        IEffect effect = effects[rnd.Next(0,effects.Length)];
        Console.WriteLine("Current Effect: {0}", effect.Name);

        var schedule = new LightSchedule(new TimeOnly(16, 0, 0), new TimeOnly(01, 00, 00)); //Time in UTC+2

        while (true)
        {
            if (!schedule.IsOn(TimeOnly.FromDateTime(DateTime.Now)))
            {
                Array.Fill(colors, Color.Black);
                strip.Show(colors);
                Thread.Sleep(30000);
                continue;
            }

            double t = clock.Elapsed.TotalSeconds;
            if (effect.SwitchDuration < t && schedule.IsOn(TimeOnly.FromDateTime(DateTime.Now)))
            {
                effect = effects[rnd.Next(0,effects.Length)];
                effect.Reset(ChristmasPalettes.All[Random.Shared.Next(ChristmasPalettes.All.Count)]);
                Console.WriteLine("Current Effect: {0}", effect.Name);
                clock = System.Diagnostics.Stopwatch.StartNew();
            }
            effect.Render(ledLayout, colors);
            strip.Show(colors);
            
            Thread.Sleep(effect.WaitDuration);
        }
    }
}
