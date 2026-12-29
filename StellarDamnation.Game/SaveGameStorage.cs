using Microsoft.EntityFrameworkCore;

namespace StellarDamnation.Game;

public class SaveGameStorage
{
    public static string LoadedGameName { get; private set; } = string.Empty;
    public static readonly string SaveGameFileExtension = ".db";
    public static string GameSavesFolder => Path.Combine(AppContext.BaseDirectory, "Saves");
    public static SaveGameStorage Instance { get; } = new SaveGameStorage();

    private GameSaveDbContext? _currentDb;
    private string? _currentSaveName;

    private SaveGameStorage()
    {
        Directory.CreateDirectory(GameSavesFolder);
    }

    public string[] GameSaves()
    {
        var files = Directory.GetFiles(GameSavesFolder, $"*{SaveGameFileExtension}");
        return files.Select(f => Path.GetFileNameWithoutExtension(f)).ToArray();
    }

    public void LoadGame(string name)
    {
        var filePath = Path.Combine(GameSavesFolder, $"{name}{SaveGameFileExtension}");
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Save game '{name}' not found.", filePath);

        CloseGame();

        var options = new DbContextOptionsBuilder<GameSaveDbContext>()
            .UseSqlite(BuildConnectionString(filePath))
            .Options;

        _currentDb = new GameSaveDbContext(options);
        _currentDb.Database.EnsureCreated();
        _currentSaveName = name;
        LoadedGameName = name;
    }

    public bool IsGameLoaded(string name) => _currentSaveName == name;

    public static string GetSaveFilePath(string name) =>
        Path.Combine(GameSavesFolder, $"{name}{SaveGameFileExtension}");

    public void NewGame(string name)
    {
        var filePath = Path.Combine(GameSavesFolder, $"{name}{SaveGameFileExtension}");
        if (File.Exists(filePath))
            throw new InvalidOperationException($"Save game '{name}' already exists.");

        CloseGame();

        var options = new DbContextOptionsBuilder<GameSaveDbContext>()
            .UseSqlite(BuildConnectionString(filePath))
            .Options;

        _currentDb = new GameSaveDbContext(options);
        _currentDb.Database.EnsureCreated();
        _currentSaveName = name;
        LoadedGameName = name;
    }

    public void SaveGame(string name)
    {
        if (_currentDb is null || _currentSaveName != name)
            throw new InvalidOperationException($"No game loaded or name mismatch. Current: {_currentSaveName ?? "none"}, requested: {name}");

        var save = _currentDb.Saves.FirstOrDefault(s => s.Name == name);
        if (save is null)
        {
            save = new GameSave
            {
                Name = name,
                Data = Array.Empty<byte>(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _currentDb.Saves.Add(save);
        }
        else
        {
            save.UpdatedAt = DateTime.UtcNow;
        }

        _currentDb.SaveChanges();
    }

    public void DeleteGame(string name)
    {
        var filePath = Path.Combine(GameSavesFolder, $"{name}{SaveGameFileExtension}");
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Save game '{name}' not found.", filePath);

        if (_currentSaveName == name)
            CloseGame();

        File.Delete(filePath);
        // SQLite leaves -wal/-shm sidecar files behind; remove them so the save is fully gone.
        foreach (var sidecar in new[] { "-wal", "-shm" })
        {
            var sidecarPath = filePath + sidecar;
            if (File.Exists(sidecarPath))
                File.Delete(sidecarPath);
        }
    }

    public void CloseGame()
    {
        _currentDb?.Dispose();
        _currentDb = null;
        _currentSaveName = null;
        LoadedGameName = string.Empty;
    }

    // Microsoft.Data.Sqlite pools connections per connection string and keeps the
    // underlying file handle open after Dispose(). Pooling=False makes Dispose()
    // actually close the file so it can be deleted.
    private static string BuildConnectionString(string filePath) =>
        $"Data Source={filePath};Pooling=False";
}
