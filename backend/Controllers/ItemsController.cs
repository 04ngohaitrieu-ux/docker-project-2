using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly TodoContext _context;
    private readonly ILogger<ItemsController> _logger;

    public ItemsController(TodoContext context, ILogger<ItemsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/items
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetItems()
    {
        _logger.LogInformation("Getting all items");
        return await _context.TodoItems.OrderByDescending(x => x.CreatedAt).ToListAsync();
    }

    // GET: api/items/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItem>> GetItem(int id)
    {
        var item = await _context.TodoItems.FindAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        return item;
    }

    // POST: api/items
    [HttpPost]
    public async Task<ActionResult<TodoItem>> PostItem(TodoItem item)
    {
        item.CreatedAt = DateTime.UtcNow;
        _context.TodoItems.Add(item);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetItem), new { id = item.Id }, item);
    }

    // PUT: api/items/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutItem(int id, TodoItem item)
    {
        if (id != item.Id)
        {
            return BadRequest();
        }

        _context.Entry(item).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ItemExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // DELETE: api/items/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var item = await _context.TodoItems.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        _context.TodoItems.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ItemExists(int id)
    {
        return _context.TodoItems.Any(e => e.Id == id);
    }
}
