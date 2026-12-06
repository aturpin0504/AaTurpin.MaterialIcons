# AaTurpin.Wpf.MaterialIcons

Complete **Google Material Icons** (2,234 icons) and **Google Material Symbols** (4,304 symbols) library for **WPF**, with strongly-typed `Icons` and `Symbols` constants and zero-setup `FontFamily` support.

> **Note on Material Symbols in WPF:** WPF's text engine does not expose variable font axes (`FILL`, `wght`, `GRAD`, `opsz`) in XAML, so `Symbols` renders at the default weight and unfilled state (`wght=400`, `FILL=0`) across `Outlined`, `Rounded`, and `Sharp`. Classic `Icons` supports all 4 static styles (`Filled`, `Outlined`, `Rounded`, `Sharp`).

---

## Quick Start

No startup registration is required—`Icons.FontFamily*` and `Symbols.FontFamily*` expose ready-to-use `System.Windows.Media.FontFamily` properties via `{x:Static}`.

### 1. Add the XAML Namespace

```xml
xmlns:mi="clr-namespace:AaTurpin.Wpf.MaterialIcons;assembly=AaTurpin.Wpf.MaterialIcons"
```

### 2. Use `mi:Icons` or `mi:Symbols` in XAML

```xml
<!-- Material Icons -->
<TextBlock Text="{x:Static mi:Icons.Settings}"
           FontFamily="{x:Static mi:Icons.FontFamily}"
           FontSize="24" />

<!-- Material Symbols -->
<TextBlock Text="{x:Static mi:Symbols.Home}"
           FontFamily="{x:Static mi:Symbols.FontFamilyOutlined}"
           FontSize="24" />
```

### 3. Available `FontFamily` Properties

- **`mi:Icons`**: `FontFamily` (`Filled` default), `FontFamilyFilled`, `FontFamilyOutlined`, `FontFamilyRounded`, `FontFamilySharp`
- **`mi:Symbols`**: `FontFamily` (`Outlined` default), `FontFamilyOutlined`, `FontFamilyRounded`, `FontFamilySharp`
