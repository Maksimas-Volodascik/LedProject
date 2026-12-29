using System.Drawing;
using LedProject;

public class LayerBounce : IEffect
{
    public string Name => "Layer Bounce Effect";
    public int SwitchDuration => 45; //seconds
    public int WaitDuration => 160; //milliseconds
    private IReadOnlyList<Color> _baseColor = new[] { Color.FromArgb(255, 0, 0), Color.FromArgb(255, 0, 255)} ;
    private Color _ledOff = Color.FromArgb(0, 0, 0);
    private int _layer = 0; //current active layer
    private int _direction = 1; //moving up or down

    public void Render(LedLayout ledLayout, Color[] colors)
    {
        int layerCount = ledLayout.LayerCount;
        
        if (_baseColor.Count == 0)
            return;
 
        int topLayer = layerCount - 1;
        _layer = Math.Clamp(_layer, 0, topLayer);  
 
        Color ringColor = _baseColor[_layer % _baseColor.Count];
    
        for (int i = 0; i < ledLayout.PixelCount; i++)
        {
            colors[i] = ledLayout.LayerOfPixel[i] == _layer ? ringColor : _ledOff;
        }
        
        Advance(topLayer);
    }

    private void Advance(int topLayer)
    {
        if (topLayer == 0)
            return;                                 
 
        int next = _layer + _direction;
        if (next > topLayer || next < 0)
            _direction = -_direction;               

        _layer += _direction;
    }

    public void Reset(IReadOnlyList<Color> palette)
    {
        _layer = 0;
        _direction = 1;
        _baseColor = palette;
    }
}