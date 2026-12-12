using Avalonia.Styling;

namespace Screenwriter.App.ViewModels;

public static class ThemeVariants
{
    public static readonly ThemeVariant Archive = new("Archive", ThemeVariant.Light);
    public static readonly ThemeVariant CyberpunkLight = new("CyberpunkLight", ThemeVariant.Light);
    public static readonly ThemeVariant CyberpunkDark = new("CyberpunkDark", ThemeVariant.Dark);

    public static bool IsArchive(ThemeVariant? variant) => variant == Archive;
    public static bool IsCyberpunkLight(ThemeVariant? variant) => variant == CyberpunkLight;
    public static bool IsCyberpunkDark(ThemeVariant? variant) => variant == CyberpunkDark;
    public static bool IsDark(ThemeVariant? variant) => variant == ThemeVariant.Dark || IsCyberpunkDark(variant);
    public static bool IsCyberpunk(ThemeVariant? variant) => IsCyberpunkLight(variant) || IsCyberpunkDark(variant);
}
