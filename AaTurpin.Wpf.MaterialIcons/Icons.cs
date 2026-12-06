using System.Windows.Media;

namespace AaTurpin.Wpf.MaterialIcons;

/// <summary>
/// Google Material Icon visual styles.
/// <see cref="Filled"/> is the default style, matching Flutter's <c>Icons.*</c> default.
/// </summary>
public enum IconStyle
{
    /// <summary>Classic solid filled Material Icons (<c>MaterialIcons-Regular.ttf</c>). Default.</summary>
    Filled,

    /// <summary>Unfilled stroke outline Material Icons (<c>MaterialIconsOutlined-Regular.otf</c>).</summary>
    Outlined,

    /// <summary>Soft rounded-corner Material Icons (<c>MaterialIconsRound-Regular.otf</c>).</summary>
    Rounded,

    /// <summary>Crisp 90-degree sharp-corner Material Icons (<c>MaterialIconsSharp-Regular.otf</c>).</summary>
    Sharp
}

/// <summary>
/// Google Material Icons catalog for WPF.
/// All icon glyph constants are in <c>Icons.g.cs</c> from <c>Fonts/MaterialIcons-Regular.codepoints</c>.
/// </summary>
public static partial class Icons
{
    private static FontFamily CreateFontFamily(string familyName) =>
        new(new Uri("pack://application:,,,/AaTurpin.Wpf.MaterialIcons;component/Fonts/"), $"./#{familyName}");

    /// <summary>Default WPF <see cref="System.Windows.Media.FontFamily"/> (<see cref="IconStyle.Filled"/>).</summary>
    public static FontFamily FontFamily => FontFamilyFilled;

    /// <summary>Filled Material Icons WPF <see cref="System.Windows.Media.FontFamily"/> (<c>MaterialIcons-Regular.ttf</c>).</summary>
    public static FontFamily FontFamilyFilled { get; } = CreateFontFamily("Material Icons");

    /// <summary>Outlined Material Icons WPF <see cref="System.Windows.Media.FontFamily"/> (<c>MaterialIconsOutlined-Regular.otf</c>).</summary>
    public static FontFamily FontFamilyOutlined { get; } = CreateFontFamily("Material Icons Outlined");

    /// <summary>Rounded Material Icons WPF <see cref="System.Windows.Media.FontFamily"/> (<c>MaterialIconsRound-Regular.otf</c>).</summary>
    public static FontFamily FontFamilyRounded { get; } = CreateFontFamily("Material Icons Round");

    /// <summary>Sharp Material Icons WPF <see cref="System.Windows.Media.FontFamily"/> (<c>MaterialIconsSharp-Regular.otf</c>).</summary>
    public static FontFamily FontFamilySharp { get; } = CreateFontFamily("Material Icons Sharp");

    /// <summary>Resolves the WPF <see cref="System.Windows.Media.FontFamily"/> for the specified <see cref="IconStyle"/>.</summary>
    public static FontFamily GetFontFamily(IconStyle style = IconStyle.Filled) => style switch
    {
        IconStyle.Outlined => FontFamilyOutlined,
        IconStyle.Rounded => FontFamilyRounded,
        IconStyle.Sharp => FontFamilySharp,
        _ => FontFamilyFilled
    };
}
