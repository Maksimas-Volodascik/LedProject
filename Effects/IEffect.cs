using System.Drawing;
using LedProject;

public interface IEffect
{
    string Name {get;}
    void Render(LedLayout ledLayout, Color[] colors);
}