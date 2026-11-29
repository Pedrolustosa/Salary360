using Salary360.Domain.Enums;

namespace Salary360.Application.Investments;

public static class InvestmentValidation
{
    public static bool IsValidType(InvestmentType type) => Enum.IsDefined(type);

    public static bool IsValidKind(MovementKind kind) => Enum.IsDefined(kind);

    public static bool IsValidColor(CategoryColor color) => Enum.IsDefined(color);

    public static bool IsValidIcon(CategoryIcon icon) => Enum.IsDefined(icon);
}
