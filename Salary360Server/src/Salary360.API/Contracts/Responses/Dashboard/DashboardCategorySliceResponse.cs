using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardCategorySliceResponse(
    Guid? CategoryId,
    string? Name,
    string? SystemKey,
    CategoryColor? ColorKey,
    CategoryIcon? IconKey,
    decimal Total,
    decimal PercentOfTotal,
    bool IsOther);