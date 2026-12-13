using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventPlanner.Final.Controllers;

[ApiController]
[Authorize]
[Route("api/events/{eventId:int}/tasks")]
public class EventTasksController(EventTaskService tasks) : ControllerBase
{
    private int UserId =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<IActionResult> GetAll(int eventId)
    {
        var result = await tasks.GetForEvent(UserId, eventId);

        return result == null
            ? NotFound()
            : Ok(result.Select(TaskDto.From));
    }

    [HttpPost]
    public async Task<IActionResult> Create(int eventId, CreateTaskRequest request)
    {
        try
        {
            var task = await tasks.Create(UserId, eventId, request.Title);

            return task == null
                ? NotFound()
                : Created($"/api/events/{eventId}/tasks/{task.Id}", TaskDto.From(task));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{taskId:int}")]
    public async Task<IActionResult> Get(int eventId, int taskId)
    {
        var task = await tasks.Find(UserId, eventId, taskId);

        return task == null ? NotFound() : Ok(TaskDto.From(task));
    }

    [HttpPatch("{taskId:int}")]
    public async Task<IActionResult> Update(
        int eventId, int taskId, UpdateTaskRequest request)
    {
        if (request.IsCompleted == null)
            return BadRequest("Completion status is required.");

        var task = await tasks.SetCompleted(
            UserId, eventId, taskId, request.IsCompleted.Value);

        return task == null ? NotFound() : Ok(TaskDto.From(task));
    }

    [HttpDelete("{taskId:int}")]
    public async Task<IActionResult> Delete(int eventId, int taskId)
    {
        return await tasks.Delete(UserId, eventId, taskId)
            ? NoContent()
            : NotFound();
    }
}
