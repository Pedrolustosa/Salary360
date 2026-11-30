namespace Salary360.Application.Dashboard.Dtos;

public sealed record DashboardAvailabilityDto(
    bool CanViewSalaries,
    bool CanViewExpenses,
    bool CanViewAllocations,
    bool CanViewGoals,
    bool CanViewFinancing,
    bool CanViewInvestments,
    bool HasSalary);