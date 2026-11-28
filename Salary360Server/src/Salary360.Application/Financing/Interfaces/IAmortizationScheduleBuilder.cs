using Salary360.Application.Financing.Dtos;

namespace Salary360.Application.Financing.Interfaces;

public interface IAmortizationScheduleBuilder
{
    AmortizationScheduleResultDto Build(AmortizationScheduleRequestDto request);
}
