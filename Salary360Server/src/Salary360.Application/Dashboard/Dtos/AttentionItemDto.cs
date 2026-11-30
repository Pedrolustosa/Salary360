using Salary360.Application.Dashboard.Enums;

namespace Salary360.Application.Dashboard.Dtos;

public sealed record AttentionItemDto(
    string Code,
    AttentionSeverity Severity,
    int Order,
    IReadOnlyDictionary<string, object> Params,
    string? Module,
    string? LinkHint);