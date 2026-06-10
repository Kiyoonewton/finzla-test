using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpendGuard.Api.Data;
using SpendGuard.Api.DTOs;

namespace SpendGuard.Api.Controllers;

[ApiController]
[Route("limit-summary")]
public class LimitSummaryController(AppDbContext db) : ControllerBase
{
    /// <summary>
    /// Returns each category limit with total usage and a status:
    /// On Track (&lt;80%), Warning (80–100%), Exceeded (&gt;100%).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<LimitSummaryResponse>), 200)]
    public async Task<IActionResult> GetSummary()
    {
        var limits     = await db.Limits.ToListAsync();
        var activities = await db.Activities.ToListAsync();

        var summaries = limits.Select(limit =>
        {
            var matched    = activities.Where(a => a.Category == limit.Category).ToList();
            var totalUsage = matched.Sum(a => a.Amount);
            var percent    = limit.LimitAmount > 0
                ? (int)Math.Round(totalUsage / limit.LimitAmount * 100)
                : 0;

            var status = percent switch
            {
                > 100 => "Exceeded",
                >= 80 => "Warning",
                _     => "On Track"
            };

            var activityDtos = matched
                .OrderByDescending(a => a.Date)
                .Select(a => new ActivityResponse(a.Id, a.Category, a.Description, a.Amount, a.Date))
                .ToList();

            return new LimitSummaryResponse(
                LimitId:     limit.Id,
                Category:    limit.Category,
                LimitAmount: limit.LimitAmount,
                Period:      limit.Period,
                TotalUsage:  totalUsage,
                UsagePercent: percent,
                Status:      status,
                Activities:  activityDtos
            );
        })
        .OrderBy(s => s.Category)
        .ToList();

        return Ok(summaries);
    }
}
