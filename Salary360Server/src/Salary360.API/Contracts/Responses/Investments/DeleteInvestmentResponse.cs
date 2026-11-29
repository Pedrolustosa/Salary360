namespace Salary360.API.Contracts.Responses.Investments;

public sealed record DeleteInvestmentResponse(Guid Id, int UnlinkedAllocationLines);
