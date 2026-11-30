namespace Salary360.Application.Dashboard.Dtos;

public sealed record DashboardExpensesByCategoryDto(IReadOnlyList<DashboardCategorySliceDto> Slices);