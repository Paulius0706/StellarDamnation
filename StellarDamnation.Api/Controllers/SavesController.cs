using Microsoft.AspNetCore.Mvc;
using StellarDamnation.Game;

namespace StellarDamnation.Api.Controllers;

public record SaveGameSummaryDto(string Name, DateTime CreatedAt, DateTime UpdatedAt, long SizeBytes);

[ApiController]
[Route("api/[controller]")]
public class SavesController : ControllerBase
{
    private readonly SaveGameStorage _storage;

    public SavesController()
    {
        _storage = SaveGameStorage.Instance;
    }

    [HttpGet]
    public ActionResult<IEnumerable<SaveGameSummaryDto>> GetAll()
    {
        var saves = _storage.GameSaves();
        var result = saves.Select(name =>
        {
            var filePath = Path.Combine(SaveGameStorage.GameSavesFolder, $"{name}{SaveGameStorage.SaveGameFileExtension}");
            var fileInfo = new FileInfo(filePath);
            return new SaveGameSummaryDto(name, fileInfo.CreationTimeUtc, fileInfo.LastWriteTimeUtc, fileInfo.Length);
        }).OrderByDescending(s => s.UpdatedAt).ToList();

        return result;
    }

    [HttpPost("{name}")]
    public IActionResult Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest("Save name is required.");

        try
        {
            _storage.NewGame(name);
            return CreatedAtAction(nameof(GetAll), new { name }, new { name });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("{name}")]
    public IActionResult Delete(string name)
    {
        try
        {
            // A save that is currently loaded has its SQLite file locked; close it first.
            if (_storage.IsGameLoaded(name))
                _storage.CloseGame();

            _storage.DeleteGame(name);
            return NoContent();
        }
        catch (FileNotFoundException)
        {
            return NotFound();
        }
        catch (IOException ex)
        {
            return Conflict($"Save '{name}' is in use and could not be deleted. {ex.Message}");
        }
    }
}