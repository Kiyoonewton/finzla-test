using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpendGuard.Api.Data;
using SpendGuard.Api.DTOs;

namespace SpendGuard.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ActivitiesController(AppDbContext db) : ControllerBase
{
    /// <summary>Returns all activity records.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ActivityResponse>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var activities = await db.Activities
            .OrderByDescending(a => a.Date)
            .Select(a => new ActivityResponse(a.Id, a.Category, a.Description, a.Amount, a.Date))
            .ToListAsync();

        return Ok(activities);
    }
}
