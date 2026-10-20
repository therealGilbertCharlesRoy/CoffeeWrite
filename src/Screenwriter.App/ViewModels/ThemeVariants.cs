using Avalonia.Styling;

namespace Screenwriter.App.ViewModels;

public static class ThemeVariants
{
    public static readonly ThemeVariant CyberpunkDark = new("CyberpunkDark", ThemeVariant.Dark);

    public static bool IsCyberpunkDark(ThemeVariant? variant) => variant == CyberpunkDark;
}
