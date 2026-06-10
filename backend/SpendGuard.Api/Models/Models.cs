namespace SpendGuard.Api.Models;

public class CategoryLimit
{
    public int Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal LimitAmount { get; set; }
    public string Period { get; set; } = "monthly"; // "monthly" | "weekly"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Activity
{
    public int Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
}
