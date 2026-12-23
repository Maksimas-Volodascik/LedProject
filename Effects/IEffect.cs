using System.Drawing;
using LedProject;

public interface IEffect
{
    string Name {get;}
    int SwitchDuration {get;}
    int WaitDuration {get;}
    void Render(LedLayout ledLayout, Color[] colors);
    void Reset(IReadOnlyList<Color> palette);
}