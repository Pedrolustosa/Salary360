using Salary360.Application.Dashboard.Enums;
using Salary360.Domain.Enums;

namespace Salary360.Application.Dashboard.Dtos;

public sealed record AttentionItemDto(
    string Code,
    AttentionSeverity Severity,
    int Order,
    IReadOnlyDictionary<string, object> Params,
    string ReferenceKey,
    AlertCategory Category,
    string? Module,
    string? LinkHint);