namespace AaTurpin.Maui.MaterialIcons;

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
/// Google Material Symbols catalog.
/// All symbol glyph constants are in <c>Symbols.g.cs</c> from
/// <c>Fonts/MaterialSymbolsOutlined[FILL,GRAD,opsz,wght].codepoints</c>.
/// </summary>
public static partial class Symbols
{
    /// <summary>Default font family alias (<see cref="SymbolStyle.Outlined"/>).</summary>
    public const string FontFamily = FontFamilyOutlined;

    /// <summary>Outlined Material Symbols font family alias (<c>MaterialSymbolsOutlined[FILL,GRAD,opsz,wght].ttf</c>).</summary>
    public const string FontFamilyOutlined = "MaterialSymbolsOutlined";

    /// <summary>Rounded Material Symbols font family alias (<c>MaterialSymbolsRounded[FILL,GRAD,opsz,wght].ttf</c>).</summary>
    public const string FontFamilyRounded = "MaterialSymbolsRounded";

    /// <summary>Sharp Material Symbols font family alias (<c>MaterialSymbolsSharp[FILL,GRAD,opsz,wght].ttf</c>).</summary>
    public const string FontFamilySharp = "MaterialSymbolsSharp";

    /// <summary>Resolves the registered MAUI font family alias for the specified <see cref="SymbolStyle"/>.</summary>
    public static string GetFontFamily(SymbolStyle style = SymbolStyle.Outlined) => style switch
    {
        SymbolStyle.Rounded => FontFamilyRounded,
        SymbolStyle.Sharp => FontFamilySharp,
        _ => FontFamilyOutlined
    };
}
