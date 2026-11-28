using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Interfaces.Persistence;

public interface IFinancingPlanRepository
{
    Task<FinancingPlan?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    Task<int> CountForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FinancingPlan>> ListForUserAsync(
        Guid userId,
        FinancingPlanStatus? status,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FinancingPlan>> ListContractedForUserAsync(
        Guid userId, CancellationToken cancellationToken = default);

    void Add(FinancingPlan plan);

    void AddProposal(FinancingProposal proposal);

    void AddExtraPayment(FinancingExtraPayment extraPayment);

    void AddCost(FinancingCost cost);

    void RemoveCost(FinancingCost cost);

    void Remove(FinancingPlan plan);
}
