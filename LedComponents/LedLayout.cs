namespace LedProject;
public class LedLayout
{
    public int PixelCount {get;}
    public int LayerCount {get;}
    public int[] LayerOfPixel {get;} //Map of pixels in each layer
    public double[] PosOfPixel {get;} //Position on the clock
    public LedLayout(int[] layers)
    {
        PixelCount = layers.Sum();
        LayerCount = layers.Length;
        
        LayerOfPixel = new int[PixelCount];
        PosOfPixel = new double[PixelCount];

        int i = 0;
        //layer 0 - bottom 
        for (int layer = 0; layer < LayerCount; layer++)
        {
            for (int layerPixel = 0; layerPixel < layers[layer]; layerPixel++, i++)
            {
                LayerOfPixel[i] = layer;
                PosOfPixel[i] = (double)layerPixel / layers[layer];
            }
        }
        Console.WriteLine("PixelCount: {0}", PixelCount);
        Console.WriteLine("LayerCount: {0}", LayerCount);
    }
}