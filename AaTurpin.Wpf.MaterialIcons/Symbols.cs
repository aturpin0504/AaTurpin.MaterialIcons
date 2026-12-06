using System.Windows.Media;

namespace AaTurpin.Wpf.MaterialIcons;

/// <summary>
/// Google Material Symbol visual styles.
/// <see cref="Outlined"/> is the default style, matching Google's Material Symbols default.
/// </summary>
public enum SymbolStyle
{
    /// <summary>Outlined Material Symbols (<c>MaterialSymbolsOutlined[FILL,GRAD,opsz,wght].ttf</c>). Default.</summary>
    Outlined,

    /// <summary>Rounded Material Symbols (<c>MaterialSymbolsRounded[FILL,GRAD,opsz,wght].ttf</c>).</summary>
    Rounded,

    /// <summary>Sharp Material Symbols (<c>MaterialSymbolsSharp[FILL,GRAD,opsz,wght].ttf</c>).</summary>
    Sharp
}

/// <summary>
/// Google Material Symbols catalog for WPF.
/// All symbol glyph constants are in <c>Symbols.g.cs</c> from
/// <c>Fonts/MaterialSymbolsOutlined[FILL,GRAD,opsz,wght].codepoints</c>.
/// </summary>
public static partial class Symbols
{
    private static FontFamily CreateFontFamily(string familyName) =>
        new(new Uri("pack://application:,,,/AaTurpin.Wpf.MaterialIcons;component/Fonts/"), $"./#{familyName}");

    /// <summary>Default WPF <see cref="System.Windows.Media.FontFamily"/> (<see cref="SymbolStyle.Outlined"/>).</summary>
    public static FontFamily FontFamily => FontFamilyOutlined;

    /// <summary>Outlined Material Symbols WPF <see cref="System.Windows.Media.FontFamily"/> (<c>MaterialSymbolsOutlined[FILL,GRAD,opsz,wght].ttf</c>).</summary>
    public static FontFamily FontFamilyOutlined { get; } = CreateFontFamily("Material Symbols Outlined");

    /// <summary>Rounded Material Symbols WPF <see cref="System.Windows.Media.FontFamily"/> (<c>MaterialSymbolsRounded[FILL,GRAD,opsz,wght].ttf</c>).</summary>
    public static FontFamily FontFamilyRounded { get; } = CreateFontFamily("Material Symbols Rounded");

    /// <summary>Sharp Material Symbols WPF <see cref="System.Windows.Media.FontFamily"/> (<c>MaterialSymbolsSharp[FILL,GRAD,opsz,wght].ttf</c>).</summary>
    public static FontFamily FontFamilySharp { get; } = CreateFontFamily("Material Symbols Sharp");

    /// <summary>Resolves the WPF <see cref="System.Windows.Media.FontFamily"/> for the specified <see cref="SymbolStyle"/>.</summary>
    public static FontFamily GetFontFamily(SymbolStyle style = SymbolStyle.Outlined) => style switch
    {
        SymbolStyle.Rounded => FontFamilyRounded,
        SymbolStyle.Sharp => FontFamilySharp,
        _ => FontFamilyOutlined
    };
}
