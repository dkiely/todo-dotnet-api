using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TodosController : ControllerBase
{
    private readonly ITodoService _service;

    public TodosController(ITodoService service) => _service = service;

    // ─────────────────────────────────────────────────────────────────────────
    // GET  /api/todos          — list all todos (optional ?completed= filter)
    // ─────────────────────────────────────────────────────────────────────────
    [HttpGet]
    [ProducesResponseType<IEnumerable<TodoItem>>(StatusCodes.Status200OK)]
    public IActionResult GetAll([FromQuery] bool? completed)
    {
        var todos = _service.GetAll();

        if (completed.HasValue)
            todos = todos.Where(t => t.IsCompleted == completed.Value);

        return Ok(todos);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GET  /api/todos/{id}     — get a single todo
    // ─────────────────────────────────────────────────────────────────────────
    [HttpGet("{id:int}")]
    [ProducesResponseType<TodoItem>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var todo = _service.GetById(id);
        return todo is not null ? Ok(todo) : NotFound(new { message = $"Todo {id} not found." });
    }

    // ─────────────────────────────────────────────────────────────────────────
    // POST /api/todos          — create a new todo
    // ─────────────────────────────────────────────────────────────────────────
    [HttpPost]
    [ProducesResponseType<TodoItem>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Create([FromBody] CreateTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest(new { message = "Title is required." });

        var created = _service.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // PUT  /api/todos/{id}     — replace / update a todo
    // ─────────────────────────────────────────────────────────────────────────
    [HttpPut("{id:int}")]
    [ProducesResponseType<TodoItem>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, [FromBody] UpdateTodoRequest request)
    {
        var updated = _service.Update(id, request);
        return updated is not null ? Ok(updated) : NotFound(new { message = $"Todo {id} not found." });
    }

    // ─────────────────────────────────────────────────────────────────────────
    // PATCH /api/todos/{id}/complete  — mark as complete (convenience endpoint)
    // ─────────────────────────────────────────────────────────────────────────
    [HttpPatch("{id:int}/complete")]
    [ProducesResponseType<TodoItem>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult MarkComplete(int id)
    {
        var updated = _service.Update(id, new UpdateTodoRequest { IsCompleted = true });
        return updated is not null ? Ok(updated) : NotFound(new { message = $"Todo {id} not found." });
    }

    // ─────────────────────────────────────────────────────────────────────────
    // DELETE /api/todos/{id}   — delete a todo
    // ─────────────────────────────────────────────────────────────────────────
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var deleted = _service.Delete(id);
        return deleted ? NoContent() : NotFound(new { message = $"Todo {id} not found." });
    }
}
