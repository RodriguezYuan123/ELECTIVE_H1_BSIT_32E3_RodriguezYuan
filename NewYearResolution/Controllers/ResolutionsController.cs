using Microsoft.AspNetCore.Mvc;
using NewYearResolution.Models;

[ApiController]
[Route("api/[controller]")]
public class ResolutionsController : ControllerBase
{
    private static List<Resolution> _resolutions = new List<Resolution>();
    private static int _nextId = 1;

    [HttpGet]
    public IActionResult GetAll([FromQuery] bool? isDone, [FromQuery] string? title)
    {
        var query = _resolutions.AsQueryable();

        if (isDone.HasValue)
            query = query.Where(r => r.IsDone == isDone.Value);

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(r => r.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

        return Ok(new { items = query.ToList() });
    }
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest(CreateError("BadRequest", "Validation failed.", "id must be greater than 0"));
        }

        var item = _resolutions.FirstOrDefault(r => r.Id == id);

        if (item == null)
        {
            return NotFound(CreateError("NotFound", "Resolution not found.", $"No item with id {id}"));
        }

        return Ok(item);
    }

    private object? CreateError(string v1, string v2, string v3)
    {
        throw new NotImplementedException();
    }

    [HttpPost]
    public IActionResult Create([FromBody] Resolution request)
    {
        // Validation: Title cannot be empty
        if (request == null || string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(CreateError("BadRequest", "Validation failed.", "title is required"));
        }

        var newEntry = new Resolution
        {
            Id = _nextId++,
            Title = request.Title.Trim(),
            IsDone = false,
            CreatedAt = DateTime.UtcNow // Returns "2025-12-15T12:05:00Z" format
        };

        _resolutions.Add(newEntry);

        // Return 201 Created with the object
        return CreatedAtAction(nameof(GetById), new { id = newEntry.Id }, newEntry);
    }
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Resolution body)
    {
        // 1. Validation: Check if IDs match and title is valid
        if (id <= 0 || body.Id == 0 || id != body.Id || string.IsNullOrWhiteSpace(body.Title))
        {
            return BadRequest(new
            {
                error = "BadRequest",
                message = "Route id does not match body id or validation failed.",
                details = new[] { $"route id: {id}", $"body id: {body.Id}", "title is required" }
            });
        }

        // 2. Find the existing item in our static list
        var existing = _resolutions.FirstOrDefault(r => r.Id == id);
        if (existing == null)
        {
            return NotFound(new { error = "NotFound", message = "Resolution not found." });
        }

        // 3. Update the data (ID must NOT change)
        existing.Title = body.Title;
        existing.IsDone = body.IsDone;
        existing.UpdatedAt = DateTime.UtcNow;

        return Ok(existing);
    }
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { error = "BadRequest", message = "Invalid ID" });
        }

        var item = _resolutions.FirstOrDefault(r => r.Id == id);
        if (item == null)
        {
            return NotFound(new { error = "NotFound", message = "Resolution not found." });
        }

        _resolutions.Remove(item);

        return NoContent(); // Returns Status 204
    }
}

