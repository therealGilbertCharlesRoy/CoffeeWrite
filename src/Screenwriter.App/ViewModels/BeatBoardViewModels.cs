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
    private readonly Action<BeatGroupViewModel> _delete;

    public BeatGroupViewModel(BeatGroup data, bool canDelete, Action changed, Action<BeatGroupViewModel, int> move, Action<BeatGroupViewModel> delete)
    {
        Data = data;
        CanDelete = canDelete;
        _changed = changed;
        _move = move;
        _delete = delete;
        Title = data.Title;
        MoveUpCommand = new RelayCommand(() => _move(this, -1));
        MoveDownCommand = new RelayCommand(() => _move(this, 1));
        DeleteCommand = new RelayCommand(() => _delete(this), () => CanDelete);
    }

    public BeatGroup Data { get; }
    public ObservableCollection<BeatCardViewModel> Beats { get; } = [];
    public IRelayCommand MoveUpCommand { get; }
    public IRelayCommand MoveDownCommand { get; }
    public IRelayCommand DeleteCommand { get; }
    public bool CanDelete { get; }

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
    public ObservableCollection<BeatColorChoice> ColorChoices { get; } =
    [
        new("teal", "Sage", "#B9CCBA"),
        new("blue", "Blue", "#B8C8D8"),
        new("magenta", "Rose", "#E0C1BD"),
        new("violet", "Lavender", "#CDC4DD"),
        new("amber", "Amber", "#E4D1A6")
    ];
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
        get => ColorChoices.FirstOrDefault(choice => choice.Id == _selectedColorId);
        set => SelectedColorId = value?.Id;
    }
    public string? SelectedColorId
    {
        get => _selectedColorId;
        set
        {
            if (_selectedColorId == value)
                return;
            _selectedColorId = value;
            Data.Color = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ColorBrush));
            OnPropertyChanged(nameof(CardTextBrush));
            _changed();
        }
    }
    public IBrush ColorBrush => ColorChoices.FirstOrDefault(choice => choice.Id == _selectedColorId) is { } selected
        ? new SolidColorBrush(Color.Parse(selected.Hex))
        : Brushes.Transparent;
    public IBrush CardTextBrush => _selectedColorId is not null
        ? new SolidColorBrush(Color.Parse(ThemeVariants.IsDark(Application.Current?.ActualThemeVariant) ? "#FAFAFA" : "#202522"))
        : new SolidColorBrush(Color.Parse(ThemeVariants.IsDark(Application.Current?.ActualThemeVariant) ? "#F1F0FB" : "#191C1F"));
    public void RefreshCardTextTheme()
    {
        RefreshColorChoices();
        OnPropertyChanged(nameof(ColorBrush));
        OnPropertyChanged(nameof(CardTextBrush));
    }

    private void RefreshColorChoices()
    {
        var variant = Application.Current?.ActualThemeVariant;
        _selectedColorId ??= BeatColorChoice.Identify(Data.Color);
        var palette = ThemeVariants.IsCyberpunkDark(variant)
            ? new[] { ("Neon Teal", "#0D3B3B"), ("Electric Blue", "#172D5B"), ("Cyber Magenta", "#4A1744"), ("Neon Violet", "#30205A"), ("Holo Amber", "#49330F") }
            : ThemeVariants.IsArchive(variant)
                ? new[] { ("Sage", "#E1E8DF"), ("Blue", "#E0E6F0"), ("Rose", "#EBDFDF"), ("Lavender", "#E7E1ED"), ("Amber", "#EEE4CF") }
            : ThemeVariants.IsCyberpunkLight(variant)
                ? new[] { ("Mint", "#E3FBF4"), ("Blue", "#E8F1FF"), ("Coral", "#FFE6F0"), ("Violet", "#F1E8FC"), ("Yellow", "#FFF8DB") }
                : ThemeVariants.IsDark(variant)
                    ? new[] { ("Sage", "#17382F"), ("Blue", "#1C2B48"), ("Rose", "#411D2E"), ("Lavender", "#2D2346"), ("Amber", "#423314") }
                    : new[] { ("Mint", "#E3FBF4"), ("Blue", "#E8F1FF"), ("Coral", "#FFE6F0"), ("Violet", "#F1E8FC"), ("Yellow", "#FFF8DB") };
        for (var index = 0; index < ColorChoices.Count; index++)
        {
            ColorChoices[index].Title = palette[index].Item1;
            ColorChoices[index].Hex = palette[index].Item2;
        }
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
public sealed class BeatColorChoice(string id, string title, string hex) : ObservableObject
{
    public string Id { get; } = id;
    private string _title = title;
    public string Title { get => _title; set => SetProperty(ref _title, value); }
    private string _hex = hex;
    public string Hex { get => _hex; set => SetProperty(ref _hex, value); }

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
