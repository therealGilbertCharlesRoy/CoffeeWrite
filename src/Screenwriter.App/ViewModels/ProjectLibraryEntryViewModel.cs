using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Screenwriter.Infrastructure.Projects;

namespace Screenwriter.App.ViewModels;

public partial class ProjectLibraryEntryViewModel : ObservableObject
{
    private readonly Action<ProjectLibraryEntryViewModel> _rename;
    private readonly Action<ProjectLibraryEntryViewModel> _archive;

    public ProjectLibraryEntryViewModel(LocalProjectEntry entry, Action<ProjectLibraryEntryViewModel> rename, Action<ProjectLibraryEntryViewModel> archive)
    {
        Path = entry.Path;
        Title = entry.Title;
        RenameText = entry.Title;
        LastModified = entry.LastModifiedUtc.ToLocalTime().ToString("g");
        IsArchived = entry.IsArchived;
        Exists = File.Exists(entry.Path);
        _rename = rename;
        _archive = archive;
    }

    public string Path { get; }
    public bool Exists { get; }
    public string LastModified { get; }
    public string Location => Path;
    public string AvailabilityText => Exists ? LastModified : "File not found at this location";
    public string ArchiveActionText => IsArchived ? "Restore" : "Archive";

    [ObservableProperty]
    public partial string Title { get; set; }

    [ObservableProperty]
    public partial string RenameText { get; set; }

    [ObservableProperty]
    public partial bool IsArchived { get; set; }

    [RelayCommand]
    private void Rename() => _rename(this);

    [RelayCommand]
    private void ToggleArchive() => _archive(this);

    partial void OnTitleChanged(string value) => RenameText = value;
}
