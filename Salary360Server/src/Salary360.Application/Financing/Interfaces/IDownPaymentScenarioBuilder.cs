using Salary360.Application.Financing.Dtos;

namespace Salary360.Application.Financing.Interfaces;

public interface IDownPaymentScenarioBuilder
{
    IReadOnlyList<DownPaymentScenarioPointDto> Build(DownPaymentScenarioRequestDto request);
}
