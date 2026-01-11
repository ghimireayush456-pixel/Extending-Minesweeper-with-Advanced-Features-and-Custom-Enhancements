using System;
using System.Drawing;

// Stores theme details for UI styling
public class Theme
{
    public int BackgroundColorArgb { get; set; }
    public int CellColorArgb { get; set; }
    public byte[] FlagIcon { get; set; } // Image stored as byte array
    public string FontName { get; set; }
    public float FontSize { get; set; }

    public Theme() { } // Parameterless constructor for serialization

    public Theme(Color bg, Color cell, byte[] icon, string fontName, float fontSize)
    {
        BackgroundColorArgb = bg.ToArgb();
        CellColorArgb = cell.ToArgb();
        FlagIcon = icon;
        FontName = fontName;
        FontSize = fontSize;
    }

    public Color GetBackgroundColor() => Color.FromArgb(BackgroundColorArgb);
    public Color GetCellColor() => Color.FromArgb(CellColorArgb);
}