using Salary360.Application.Investments.Enums;
using Salary360.Domain.Enums;

namespace Salary360.Application.Investments;

public static class InvestmentClassMap
{
    public static InvestmentClass For(InvestmentType type) => type switch
    {
        InvestmentType.Savings or InvestmentType.Treasury or InvestmentType.FixedIncome => InvestmentClass.FixedIncome,
        InvestmentType.Stocks or InvestmentType.RealEstateFunds or InvestmentType.Funds or InvestmentType.Crypto => InvestmentClass.VariableIncome,
        InvestmentType.Pension => InvestmentClass.Pension,
        _ => InvestmentClass.Other
    };

    public static IReadOnlyList<InvestmentType> TypesForClass(InvestmentClass investmentClass)
        => Enum.GetValues<InvestmentType>()
            .Where(type => For(type) == investmentClass)
            .ToList();
}
