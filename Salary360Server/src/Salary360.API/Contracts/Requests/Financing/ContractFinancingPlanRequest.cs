namespace Salary360.API.Contracts.Requests.Financing;

public sealed record ContractFinancingPlanRequest(
    Guid ProposalId,
    int FirstInstallmentYear,
    int FirstInstallmentMonth);
