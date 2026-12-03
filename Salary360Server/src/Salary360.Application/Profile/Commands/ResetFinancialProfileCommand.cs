using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Profile.Commands;

public sealed record ResetFinancialProfileCommand : ICommand<bool>;
