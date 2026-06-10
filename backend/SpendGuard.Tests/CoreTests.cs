using FluentAssertions;
using SpendGuard.Api.Models;
using Xunit;

namespace SpendGuard.Tests;

/// <summary>
/// Simple unit tests for core business logic: status calculation based on usage percentage.
/// </summary>
public class StatusCalculationTests
{
    private string CalculateStatus(decimal usage, decimal limit)
    {
        if (limit <= 0) return "On Track";

        var percent = (int)Math.Round(usage / limit * 100);
        return percent switch
        {
            > 100 => "Exceeded",
            >= 80 => "Warning",
            _     => "On Track"
        };
    }

    [Fact]
    public void OnTrack_WhenUsageIsBelow80Percent()
    {
        var status = CalculateStatus(usage: 50, limit: 100);
        status.Should().Be("On Track");
    }

    [Fact]
    public void Warning_WhenUsageIsBetween80And100Percent()
    {
        var status = CalculateStatus(usage: 90, limit: 100);
        status.Should().Be("Warning");
    }
}
