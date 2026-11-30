using Salary360.Application.Financing.Dtos;

namespace Salary360.Application.Financing.Interfaces;

public interface IContractedFinancingSnapshotReader
{
    Task<ContractedFinancingSnapshotDto> GetAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default);
}