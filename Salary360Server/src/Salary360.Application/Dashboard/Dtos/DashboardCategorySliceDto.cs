using Salary360.Domain.Enums;

namespace Salary360.Application.Dashboard.Dtos;

public sealed record DashboardCategorySliceDto(
    Guid? CategoryId,
    string? Name,
    string? SystemKey,
    CategoryColor? ColorKey,
    CategoryIcon? IconKey,
    decimal Total,
    decimal PercentOfTotal,
    bool IsOther);