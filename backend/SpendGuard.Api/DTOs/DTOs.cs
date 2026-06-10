namespace SpendGuard.Api.DTOs;

// ── Limits ─────────────────────────────────────────────────────────────────
public record CreateLimitRequest(
    string Category,
    decimal LimitAmount,
    string Period
);

public record LimitResponse(
    int Id,
    string Category,
    decimal LimitAmount,
    string Period,
    DateTime CreatedAt
);

// ── Activities ─────────────────────────────────────────────────────────────
public record ActivityResponse(
    int Id,
    string Category,
    string Description,
    decimal Amount,
    DateTime Date
);

// ── Summary ────────────────────────────────────────────────────────────────
public record LimitSummaryResponse(
    int LimitId,
    string Category,
    decimal LimitAmount,
    string Period,
    decimal TotalUsage,
    int UsagePercent,
    string Status,           // "On Track" | "Warning" | "Exceeded"
    List<ActivityResponse> Activities
);

// ── Error ──────────────────────────────────────────────────────────────────
public record ErrorResponse(string Error);
