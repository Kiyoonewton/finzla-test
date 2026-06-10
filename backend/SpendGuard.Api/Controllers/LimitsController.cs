using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpendGuard.Api.Data;
using SpendGuard.Api.DTOs;
using SpendGuard.Api.Models;

namespace SpendGuard.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class LimitsController(AppDbContext db) : ControllerBase
{
    private static readonly string[] ValidCategories =
    [
        "Food & Dining", "Transport", "Entertainment",
        "Shopping", "Utilities", "Health", "Other"
    ];

    private static readonly string[] ValidPeriods = ["monthly", "weekly"];

    /// <summary>Returns all category limits.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<LimitResponse>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var limits = await db.Limits
            .OrderBy(l => l.Category)
            .Select(l => new LimitResponse(l.Id, l.Category, l.LimitAmount, l.Period, l.CreatedAt))
            .ToListAsync();

        return Ok(limits);
    }

    /// <summary>Creates a new category limit.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(LimitResponse), 201)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 409)]
    public async Task<IActionResult> Create([FromBody] CreateLimitRequest req)
    {
        if (!ValidCategories.Contains(req.Category))
            return BadRequest(new ErrorResponse($"Invalid category. Must be one of: {string.Join(", ", ValidCategories)}"));

        if (req.LimitAmount <= 0)
            return BadRequest(new ErrorResponse("LimitAmount must be a positive number."));

        if (!ValidPeriods.Contains(req.Period))
            return BadRequest(new ErrorResponse("Period must be 'monthly' or 'weekly'."));

        bool exists = await db.Limits.AnyAsync(l => l.Category == req.Category);
        if (exists)
            return Conflict(new ErrorResponse($"A limit for '{req.Category}' already exists."));

        var limit = new CategoryLimit
        {
            Category    = req.Category,
            LimitAmount = req.LimitAmount,
            Period      = req.Period,
            CreatedAt   = DateTime.UtcNow
        };

        db.Limits.Add(limit);
        await db.SaveChangesAsync();

        var response = new LimitResponse(limit.Id, limit.Category, limit.LimitAmount, limit.Period, limit.CreatedAt);
        return CreatedAtAction(nameof(GetAll), new { id = limit.Id }, response);
    }
}
