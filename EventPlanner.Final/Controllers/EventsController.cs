using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventPlanner.Final.Controllers;

[ApiController]
[Authorize]
[Route("api/events")]
public class EventsController(EventService events) : ControllerBase
{
    private int UserId =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? type)
    {
        var result = await events.GetForUser(UserId, type);
        return Ok(result.Select(EventDto.From));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await events.FindForUser(UserId, id);

        if (item != null)
            return Ok(EventDto.From(item));

        return await events.Exists(id) ? Forbid() : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create(EventRequest request)
    {
        try
        {
            var item = await events.Create(UserId, request);

            return CreatedAtAction(
                nameof(Get),
                new { id = item.Id },
                EventDto.From(item));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EventRequest request)
    {
        try
        {
            var item = await events.Update(UserId, id, request);

            return item == null
                ? NotFound()
                : Ok(EventDto.From(item));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await events.Delete(UserId, id);

        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var stats = await events.GetStatistics(UserId);

        return Ok(new
        {
            stats.Events,
            stats.Tasks,
            stats.CompletedTasks
        });
    }


}
