# AaTurpin.MaterialIcons

Complete **Google Material Icons** (2,234 icons) and **Google Material Symbols** (4,304 symbols) libraries for **.NET MAUI** and **WPF**, sharing a single generated glyph catalog across two dedicated NuGet packages:

- **`AaTurpin.Maui.MaterialIcons`** — .NET MAUI library with one-line `MauiAppBuilder` font registration (`.UseMaterialIconsAndSymbols()`, `.UseMaterialIcons()`, `.UseMaterialSymbols()`).
- **`AaTurpin.Wpf.MaterialIcons`** — WPF library with zero-setup `{x:Static}` `FontFamily` properties.

---

## Included Icon Sets

- **Google Material Icons** (`Icons.*` — 2,234 icons):
  - `IconStyle.Filled` *(default)* — `Icons.FontFamily` / `Icons.FontFamilyFilled`
  - `IconStyle.Outlined` — `Icons.FontFamilyOutlined`
  - `IconStyle.Rounded` — `Icons.FontFamilyRounded`
  - `IconStyle.Sharp` — `Icons.FontFamilySharp`
- **Google Material Symbols** (`Symbols.*` — 4,304 symbols):
  - `SymbolStyle.Outlined` *(default)* — `Symbols.FontFamily` / `Symbols.FontFamilyOutlined`
  - `SymbolStyle.Rounded` — `Symbols.FontFamilyRounded`
  - `SymbolStyle.Sharp` — `Symbols.FontFamilySharp`

---

## Package Guides

- [.NET MAUI Quick Start](AaTurpin.Maui.MaterialIcons/README.md)
- [WPF Quick Start](AaTurpin.Wpf.MaterialIcons/README.md)
