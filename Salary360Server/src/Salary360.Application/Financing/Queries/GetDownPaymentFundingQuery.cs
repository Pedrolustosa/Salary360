using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Financing.Queries;

public sealed record GetDownPaymentFundingQuery(Guid PlanId) : IQuery<DownPaymentFundingDto>;
