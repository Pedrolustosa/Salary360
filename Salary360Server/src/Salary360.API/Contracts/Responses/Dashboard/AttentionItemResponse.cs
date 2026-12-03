using Salary360.Application.Dashboard.Enums;
using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record AttentionItemResponse(
    string Code,
    AttentionSeverity Severity,
    int Order,
    IReadOnlyDictionary<string, object> Params,
    string ReferenceKey,
    AlertCategory Category,
    string? Module,
    string? LinkHint);