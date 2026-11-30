namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardAvailabilityResponse(
    bool CanViewSalaries,
    bool CanViewExpenses,
    bool CanViewAllocations,
    bool CanViewGoals,
    bool CanViewFinancing,
    bool CanViewInvestments,
    bool HasSalary);