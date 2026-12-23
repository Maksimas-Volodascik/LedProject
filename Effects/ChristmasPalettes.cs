using System.Drawing;
 
public static class ChristmasPalettes
{
    private static readonly Color Red = Color.FromArgb(255, 0, 0);
    private static readonly Color Green = Color.FromArgb(0, 200, 0);
    private static readonly Color WarmWhite = Color.FromArgb(255, 170, 80);
    private static readonly Color Gold = Color.FromArgb(255, 140, 0);
    private static readonly Color IceBlue = Color.FromArgb(0, 150, 255);
    private static readonly Color CoolWhite = Color.FromArgb(230, 240, 255);
    private static readonly Color DeepBlue = Color.FromArgb(0, 0, 255);
    private static readonly Color White = Color.FromArgb(255, 225, 190);
    private static readonly Color Amber = Color.FromArgb(255, 80, 0);
    private static readonly Color Yellow = Color.FromArgb(255, 200, 0);
    private static readonly Color Purple = Color.FromArgb(110, 0, 255);
    private static readonly Color Pink = Color.FromArgb(255, 30, 110);
    private static readonly Color Aqua = Color.FromArgb(0, 220, 160);
    private static readonly Color Magenta = Color.FromArgb(255, 0, 255);  
    private static readonly Color Lime = Color.FromArgb(120, 230, 0);  
    private static readonly Color Mint = Color.FromArgb(60, 230, 110); 
    private static readonly Color Lavender = Color.FromArgb(160, 80, 255); 
    private static readonly Color Frost = Color.FromArgb(100, 180, 255);
    private static readonly Color RoseGold = Color.FromArgb(255, 100, 80); 
    private static readonly Color Burgundy = Color.FromArgb(150, 0, 30);   
    private static readonly Color Midnight = Color.FromArgb(0, 10, 60);    
    private static readonly Color Off = Color.FromArgb(0, 0, 0);      
 
    public static readonly IReadOnlyList<IReadOnlyList<Color>> All = new Color[][]
    {
        new[] { WarmWhite },
        new[] { Red, Green },
        new[] { IceBlue, CoolWhite },
        new[] { DeepBlue, CoolWhite },
        new[] { Red, Green, Gold },
        new[] { Red, Green, WarmWhite, Gold },
        new[] { Red, Green, White },
        new[] { Green, Green, Red },
        new[] { DeepBlue, IceBlue, CoolWhite },
        new[] { Gold, WarmWhite, CoolWhite },
        new[] { Amber, Gold, WarmWhite },
        new[] { Pink, Aqua, CoolWhite },
        new[] { Purple, Gold, WarmWhite },
        new[] { Pink, White, Purple },
        new[] { Red, Green, Amber, DeepBlue, Yellow }, 
        new[] { Red, Red, White, White },
        new[] { Red, White, Green, White },
        new[] { Purple, Purple, Pink, Purple },
        new[] { Green, Green, Red, Gold },
        new[] { Red, Red, Gold, Green },
        new[] { DeepBlue, DeepBlue, DeepBlue, WarmWhite },
        new[] { Green, Green, White },
        new[] { Green, CoolWhite, CoolWhite },
        new[] { Gold, Gold, Red },
        new[] { DeepBlue, Gold, White },
        new[] { Pink, Gold, White },
        new[] { Aqua, Amber, White },
        new[] { Green, Aqua, Purple },
        new[] { Red, Gold, DeepBlue },
        new[] { Purple, IceBlue, CoolWhite },
        new[] { Red, White, White, White },
        new[] { CoolWhite, CoolWhite, CoolWhite, IceBlue },
        new[] { Red, Yellow, Green, Purple },
        new[] { Green, Green, Green, Gold },
        new[] { Red, White, Pink, White },
        new[] { White, Red },
        new[] { White, Green },
        new[] { White, Pink },
        new[] { White, Aqua },
        new[] { Gold, Red },
        new[] { Green, Gold },
        new[] { Red, Red, Green, Green },
        new[] { Green, Green, White, White },
        new[] { Pink, Pink, White, White },
        new[] { White, Pink, White, Aqua },
        new[] { CoolWhite, IceBlue, CoolWhite, DeepBlue },
        new[] { Red, Off, Green, Off, Amber, Off, DeepBlue, Off, Yellow, Off },               
        new[] { WarmWhite, Off, Off },                                                        
        new[] { Red, White, Mint, White },                                                    
        new[] { Green, Aqua, IceBlue, Purple, Magenta, Purple, IceBlue, Aqua },               
        new[] { Purple, Magenta, Lavender, CoolWhite },                                       
        new[] { Frost, CoolWhite, Lavender, CoolWhite },                                      
        new[] { RoseGold, Mint, Lavender, Yellow, Frost },                                    
        new[] { RoseGold, RoseGold, CoolWhite },                                              
        new[] { Burgundy, Red, Amber, Gold, Amber, Red },                                     
        new[] { Midnight, Midnight, Midnight, Midnight, Midnight, CoolWhite },                
        new[] { CoolWhite, CoolWhite, Frost, IceBlue, DeepBlue, Midnight, Midnight, Midnight },
        new[] { Green, Lime, Green, White },                                                  
    };
}
 