using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Screenwriter.Core.Story;

namespace Screenwriter.App.ViewModels;

public partial class BeatGroupViewModel : ObservableObject
{
    private readonly Action _changed;
    private readonly Action<BeatGroupViewModel, int> _move;

    public BeatGroupViewModel(BeatGroup data, Action changed, Action<BeatGroupViewModel, int> move)
    {
        Data = data;
        _changed = changed;
        _move = move;
        Title = data.Title;
        MoveUpCommand = new RelayCommand(() => _move(this, -1));
        MoveDownCommand = new RelayCommand(() => _move(this, 1));
    }

    public BeatGroup Data { get; }
    public ObservableCollection<BeatCardViewModel> Beats { get; } = [];
    public IRelayCommand MoveUpCommand { get; }
    public IRelayCommand MoveDownCommand { get; }

    [ObservableProperty]
    public partial string Title { get; set; }

    partial void OnTitleChanged(string value)
    {
        Data.Title = value;
        _changed();
    }
}

public partial class BeatCardViewModel : ObservableObject
{
    private readonly Action _changed;
    private readonly ObservableCollection<SceneLinkOption> _sceneOptions;
    private readonly Action<SceneReference> _navigate;
    private readonly Action<BeatCardViewModel, int> _move;
    private readonly ObservableCollection<BeatGroupChoice> _groupChoices;
    private readonly Action<BeatCardViewModel, Guid?> _moveToGroup;
    private BeatGroupChoice? _selectedGroup;
    private BeatColorChoice? _selectedColor;
    private string? _selectedColorId;
    private SceneLinkOption? _selectedScene;
    private readonly RelayCommand _navigateCommand;

    public BeatCardViewModel(BeatCard data, ObservableCollection<SceneLinkOption> sceneOptions, ObservableCollection<BeatGroupChoice> groupChoices, Action changed, Action<BeatCardViewModel> remove, Action<SceneReference> navigate, Action<BeatCardViewModel, int> move, Action<BeatCardViewModel, Guid?> moveToGroup, bool startEditing = false)
    {
        Data = data;
        _sceneOptions = sceneOptions;
        _navigate = navigate;
        _move = move;
        _groupChoices = groupChoices;
        _moveToGroup = moveToGroup;
        _changed = changed;
        IsEditing = startEditing;
        IsNewBeat = startEditing;
        RemoveCommand = new RelayCommand(() => remove(this));
        _navigateCommand = new RelayCommand(() => { if (Data.SceneLink is { } link) _navigate(link); }, () => Data.SceneLink is not null);
        MoveUpCommand = new RelayCommand(() => _move(this, -1));
        MoveDownCommand = new RelayCommand(() => _move(this, 1));
        EditCommand = new RelayCommand(() => IsEditing = true);
        FinishEditingCommand = new RelayCommand(FinishEditing, () => !string.IsNullOrWhiteSpace(Title));
        Title = data.Title;
        Notes = data.Notes;
        Label = data.Label ?? string.Empty;
        _selectedColorId = BeatColorChoice.Identify(data.Color);
        RefreshColorChoices();
        RefreshSelectedScene();
    }

    public BeatCard Data { get; }
    public IRelayCommand RemoveCommand { get; }
    public IRelayCommand NavigateCommand => _navigateCommand;
    public IRelayCommand MoveUpCommand { get; }
    public IRelayCommand MoveDownCommand { get; }
    public IRelayCommand EditCommand { get; }
    public IRelayCommand FinishEditingCommand { get; }
    public bool IsNewBeat { get; private set; }
    public string FinishEditingText => IsNewBeat ? "Create beat" : "Save changes";

    [ObservableProperty]
    public partial bool IsEditing { get; set; }

    public bool IsReadOnly => !IsEditing;

    partial void OnIsEditingChanged(bool value) => OnPropertyChanged(nameof(IsReadOnly));

    private void FinishEditing()
    {
        IsNewBeat = false;
        OnPropertyChanged(nameof(FinishEditingText));
        IsEditing = false;
        _changed();
    }
    public bool CanNavigateToScene => Data.SceneLink is not null;
    public string LinkedSceneTitle => _selectedScene?.Title ?? "No scene linked";
    public bool HasDescription => !string.IsNullOrWhiteSpace(Notes);
    public ObservableCollection<SceneLinkOption> SceneOptions => _sceneOptions;
    public ObservableCollection<BeatGroupChoice> GroupChoices => _groupChoices;
    public IReadOnlyList<BeatColorChoice> ColorChoices { get; private set; } = [];
    public BeatGroupChoice? SelectedGroup
    {
        get => _groupChoices.FirstOrDefault(option => option.Id == Data.GroupId);
        set
        {
        if (ReferenceEquals(_selectedGroup, value) || _selectedGroup?.Id == value?.Id)
            return;
        if (value?.Id == Data.GroupId)
        {
            _selectedGroup = value;
            return;
        }
            _selectedGroup = value;
            _moveToGroup(this, value?.Id);
            OnPropertyChanged();
        }
    }
    public void RefreshSelectedGroup() => OnPropertyChanged(nameof(SelectedGroup));
    public BeatColorChoice? SelectedColor
    {
        get => _selectedColor;
        set
        {
            if (_selectedColorId == value?.Id)
                return;
            _selectedColor = value;
            _selectedColorId = value?.Id;
            Data.Color = value?.Id;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ColorBrush));
            OnPropertyChanged(nameof(CardTextBrush));
            _changed();
        }
    }
    public IBrush ColorBrush => _selectedColor is null ? Brushes.Transparent : new SolidColorBrush(Color.Parse(_selectedColor.Hex));
    public IBrush CardTextBrush => _selectedColor is not null
        ? new SolidColorBrush(Color.Parse(ThemeVariants.IsCyberpunkDark(Application.Current?.ActualThemeVariant) ? "#F1F0FB" : "#202522"))
        : new SolidColorBrush(Color.Parse(Application.Current?.ActualThemeVariant == ThemeVariant.Light ? "#191C1F" : "#F1F0FB"));
    public void RefreshCardTextTheme()
    {
        RefreshColorChoices();
        OnPropertyChanged(nameof(ColorChoices));
        OnPropertyChanged(nameof(SelectedColor));
        OnPropertyChanged(nameof(ColorBrush));
        OnPropertyChanged(nameof(CardTextBrush));
    }

    private void RefreshColorChoices()
    {
        var cyberpunk = ThemeVariants.IsCyberpunkDark(Application.Current?.ActualThemeVariant);
        ColorChoices = cyberpunk
            ? [new("teal", "Neon Teal", "#0D3B3B"), new("blue", "Electric Blue", "#172D5B"), new("magenta", "Cyber Magenta", "#4A1744"), new("violet", "Neon Violet", "#30205A"), new("amber", "Holo Amber", "#49330F")]
            : [new("teal", "Sage", "#B9CCBA"), new("blue", "Blue", "#B8C8D8"), new("magenta", "Rose", "#E0C1BD"), new("violet", "Lavender", "#CDC4DD"), new("amber", "Amber", "#E4D1A6")];
        _selectedColorId ??= BeatColorChoice.Identify(Data.Color);
        _selectedColor = ColorChoices.FirstOrDefault(choice => choice.Id == _selectedColorId);
    }

    public SceneLinkOption? SelectedScene
    {
        get => _selectedScene;
        set
        {
            if (ReferenceEquals(_selectedScene, value))
                return;
            _selectedScene = value;
            Data.SceneLink = value is null ? null : new SceneReference { ScriptDocumentId = value.DocumentId, SceneId = value.SceneId, AnchorText = value.Title };
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanNavigateToScene));
            OnPropertyChanged(nameof(LinkedSceneTitle));
            _navigateCommand.NotifyCanExecuteChanged();
            _changed();
        }
    }

    public void RefreshSelectedScene()
    {
        var link = Data.SceneLink;
        var selected = link is null ? null : _sceneOptions.FirstOrDefault(option => option.DocumentId == link.ScriptDocumentId && option.SceneId == link.SceneId);
        if (ReferenceEquals(_selectedScene, selected))
            return;
        _selectedScene = selected;
        OnPropertyChanged(nameof(SelectedScene));
        OnPropertyChanged(nameof(CanNavigateToScene));
        OnPropertyChanged(nameof(LinkedSceneTitle));
        _navigateCommand.NotifyCanExecuteChanged();
    }

    [ObservableProperty]
    public partial string Title { get; set; }

    [ObservableProperty]
    public partial string Notes { get; set; }

    [ObservableProperty]
    public partial string Label { get; set; }

    partial void OnTitleChanged(string value)
    {
        Data.Title = value;
        FinishEditingCommand.NotifyCanExecuteChanged();
        _changed();
    }
    partial void OnNotesChanged(string value) { Data.Notes = value; OnPropertyChanged(nameof(HasDescription)); _changed(); }
    partial void OnLabelChanged(string value) { Data.Label = string.IsNullOrWhiteSpace(value) ? null : value; _changed(); }
}

public sealed record SceneLinkOption(Guid DocumentId, Guid SceneId, string Title);
public sealed class BeatGroupChoice(Guid id, string title) : ObservableObject
{
    public Guid Id { get; } = id;
    private string _title = title;
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }
}
public sealed record BeatColorChoice(string Id, string Title, string Hex)
{
    public static string? Identify(string? savedColor) => savedColor switch
    {
        "teal" or "#B9CCBA" or "#0D3B3B" => "teal",
        "blue" or "#B8C8D8" or "#172D5B" => "blue",
        "magenta" or "#E0C1BD" or "#4A1744" => "magenta",
        "violet" or "#CDC4DD" or "#30205A" => "violet",
        "amber" or "#E4D1A6" or "#49330F" => "amber",
        _ => null
    };
}
