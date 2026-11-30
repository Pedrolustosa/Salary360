using Salary360.Application.Dashboard.Enums;

namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record AttentionItemResponse(
    string Code,
    AttentionSeverity Severity,
    int Order,
    IReadOnlyDictionary<string, object> Params,
    string? Module,
    string? LinkHint);