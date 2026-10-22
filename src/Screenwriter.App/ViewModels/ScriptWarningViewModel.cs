using CommunityToolkit.Mvvm.Input;

namespace Screenwriter.App.ViewModels;

public sealed partial class ScriptWarningViewModel(string text, int offset, Action<int> navigate)
{
    public string Text { get; } = text;
    [RelayCommand]
    private void Navigate() => navigate(offset);
}
