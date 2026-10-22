using System.Text.Json;

namespace Screenwriter.Infrastructure.Projects;

public sealed class LocalProjectCatalog
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.General) { WriteIndented = true };
    private static string CatalogPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Draftroom", "Projects", "catalog.json");

    public IReadOnlyList<LocalProjectEntry> List()
    {
        try
        {
            if (!File.Exists(CatalogPath))
                return [];
            using var stream = File.OpenRead(CatalogPath);
            return JsonSerializer.Deserialize<List<LocalProjectEntry>>(stream, JsonOptions) ?? [];
        }
        catch (IOException) { return []; }
        catch (JsonException) { return []; }
        catch (UnauthorizedAccessException) { return []; }
    }

    public void Register(string path, string title)
    {
        var fullPath = Path.GetFullPath(path);
        var entries = List().ToList();
        var existing = entries.FindIndex(entry => string.Equals(entry.Path, fullPath, PathComparison));
        var previous = existing >= 0 ? entries[existing] : null;
        var entry = new LocalProjectEntry(fullPath, title, File.GetLastWriteTimeUtc(fullPath), previous?.IsArchived ?? false);
        if (existing >= 0)
            entries[existing] = entry;
        else
            entries.Add(entry);
        Write(entries);
    }

    public void Rename(string path, string title)
    {
        var entries = List().ToList();
        var index = entries.FindIndex(entry => string.Equals(entry.Path, Path.GetFullPath(path), PathComparison));
        if (index < 0)
            throw new InvalidOperationException("This project is not in the local library.");
        entries[index] = entries[index] with { Title = title };
        Write(entries);
    }

    public void SetArchived(string path, bool archived)
    {
        var entries = List().ToList();
        var index = entries.FindIndex(entry => string.Equals(entry.Path, Path.GetFullPath(path), PathComparison));
        if (index < 0)
            throw new InvalidOperationException("This project is not in the local library.");
        entries[index] = entries[index] with { IsArchived = archived };
        Write(entries);
    }

    public void Remove(string path)
    {
        var fullPath = Path.GetFullPath(path);
        Write(List().Where(entry => !string.Equals(entry.Path, fullPath, PathComparison)).ToList());
    }

    private static StringComparison PathComparison => OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    private static void Write(List<LocalProjectEntry> entries)
    {
        var directory = Path.GetDirectoryName(CatalogPath)!;
        Directory.CreateDirectory(directory);
        var temporaryPath = Path.Combine(directory, $"catalog.{Guid.NewGuid():N}.tmp");
        try
        {
            using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                JsonSerializer.Serialize(stream, entries, JsonOptions);
            File.Move(temporaryPath, CatalogPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }
}

public sealed record LocalProjectEntry(string Path, string Title, DateTime LastModifiedUtc, bool IsArchived);
