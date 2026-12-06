# AaTurpin.Maui.MaterialIcons

Complete **Google Material Icons** (2,234 icons) and **Google Material Symbols** (4,304 symbols) library for **.NET MAUI**, with strongly-typed `Icons` and `Symbols` constants and one-line font registration.

---

## Features

- **All 2,234 Google Material Icons** (`Icons.*`):
  - `IconStyle.Filled` *(default)* — `Icons.FontFamily` / `Icons.FontFamilyFilled`
  - `IconStyle.Outlined` — `Icons.FontFamilyOutlined`
  - `IconStyle.Rounded` — `Icons.FontFamilyRounded`
  - `IconStyle.Sharp` — `Icons.FontFamilySharp`
- **All 4,304 Google Material Symbols** (`Symbols.*`):
  - `SymbolStyle.Outlined` *(default)* — `Symbols.FontFamily` / `Symbols.FontFamilyOutlined`
  - `SymbolStyle.Rounded` — `Symbols.FontFamilyRounded`
  - `SymbolStyle.Sharp` — `Symbols.FontFamilySharp`
- **Zero Manual Font Copying**: All 7 font files are embedded inside the library and registered in a single call.

> **Note on Material Symbols variable font axes:** Google's Material Symbols `.ttf` files are variable fonts (`FILL`, `wght`, `GRAD`, `opsz`), but .NET MAUI's `Label` and `FontImageSource` do not expose variable font axis controls—they render at the font's default `Outlined`/`Rounded`/`Sharp` weight and unfilled (`FILL=0`) state. If you need solid filled glyphs, use `Icons` with `IconStyle.Filled`.

---

## Quick Start

### 1. Register in `MauiProgram.cs`

Call `.UseMaterialIconsAndSymbols()` (or register only the set you use with `.UseMaterialIcons()` or `.UseMaterialSymbols()`):

```csharp
using AaTurpin.Maui.MaterialIcons;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMaterialIconsAndSymbols(); // Registers both Icons (4 styles) & Symbols (3 styles)

        return builder.Build();
    }
}
```

### 2. Add the XAML Namespace

```xml
xmlns:mi="clr-namespace:AaTurpin.Maui.MaterialIcons;assembly=AaTurpin.Maui.MaterialIcons"
```

---

## Material Symbols Examples

### XAML (`FontImageSource`, `Label`, and `Button`)

```xml
<!-- Image with Material Symbol (Outlined default) -->
<Image>
    <Image.Source>
        <FontImageSource Glyph="{x:Static mi:Symbols.Home}"
                         FontFamily="{x:Static mi:Symbols.FontFamily}"
                         Size="24"
                         Color="{AppThemeBinding Light=#0F172A, Dark=#F8FAFC}" />
    </Image.Source>
</Image>

<!-- Label with Rounded Material Symbol -->
<Label Text="{x:Static mi:Symbols.Settings}"
       FontFamily="{x:Static mi:Symbols.FontFamilyRounded}"
       FontSize="28" />

<!-- Button with Sharp Material Symbol -->
<Button Text="Search">
    <Button.ImageSource>
        <FontImageSource Glyph="{x:Static mi:Symbols.Search}"
                         FontFamily="{x:Static mi:Symbols.FontFamilySharp}"
                         Size="20" />
    </Button.ImageSource>
</Button>
```

### C# (`Symbols.GetFontFamily`)

```csharp
using AaTurpin.Maui.MaterialIcons;

var symbolImage = new Image
{
    Source = new FontImageSource
    {
        Glyph = Symbols.NotificationsActive,
        FontFamily = Symbols.GetFontFamily(SymbolStyle.Rounded),
        Size = 24,
        Color = Colors.DodgerBlue
    }
};
```

---

## Material Icons Examples

```xml
<!-- Image with Material Icon (Outlined) -->
<Image>
    <Image.Source>
        <FontImageSource Glyph="{x:Static mi:Icons.AccountBalance}"
                         FontFamily="{x:Static mi:Icons.FontFamilyOutlined}"
                         Size="24"
                         Color="{AppThemeBinding Light=#0F172A, Dark=#F8FAFC}" />
    </Image.Source>
</Image>

<!-- Label with Material Icon (Filled default) -->
<Label Text="{x:Static mi:Icons.Settings}"
       FontFamily="{x:Static mi:Icons.FontFamily}"
       FontSize="24" />
```
