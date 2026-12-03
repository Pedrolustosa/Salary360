using NSubstitute;
using Salary360.Application.Alerts;
using Salary360.Application.Alerts.Commands;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Domain.Interfaces;

namespace Salary360.UnitTests.Application.Alerts;

public sealed class EvaluateMyAlertsCommandHandlerTests
{
  [Fact]
    public async Task HandleAsync_SkipsNotifier_WhenInAppDisabled()
    {
        var userId = Guid.NewGuid();
        var alert = UserAlert.Create(
            userId, "goal_behind", AlertCategory.Goals, AlertSeverity.Warning,
            "goal_behind:x", "{}", 2026, 11, DateTime.UtcNow);

        var evaluator = Substitute.For<IAlertEvaluator>();
        evaluator.EvaluateAsync(userId, Arg.Any<CancellationToken>())
            .Returns(new AlertEvaluationResult(0, 1, 0, [alert]));

        var preference = AlertPreference.CreateDefaults(userId, DateTime.UtcNow);
        preference.Update(false, false, AlertSeverity.Warning, AlertCategories.All, 3, "pt-BR", DateTime.UtcNow);

        var preferenceRepository = Substitute.For<IAlertPreferenceRepository>();
        preferenceRepository.GetByUserIdAsync(userId, Arg.Any<CancellationToken>()).Returns(preference);

        var notifier = Substitute.For<IAlertNotifier>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.GetUserId().Returns(userId);

        var handler = new EvaluateMyAlertsCommandHandler(
            evaluator, notifier, preferenceRepository, unitOfWork, currentUser);

        await handler.HandleAsync(new EvaluateMyAlertsCommand());

        await notifier.DidNotReceive().NotifyAsync(Arg.Any<Guid>(), Arg.Any<IReadOnlyList<UserAlert>>(), Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_Notifies_WhenInAppEnabled()
    {
        var userId = Guid.NewGuid();
        var alert = UserAlert.Create(
            userId, "goal_behind", AlertCategory.Goals, AlertSeverity.Warning,
            "goal_behind:x", "{}", 2026, 11, DateTime.UtcNow);

        var evaluator = Substitute.For<IAlertEvaluator>();
        evaluator.EvaluateAsync(userId, Arg.Any<CancellationToken>())
            .Returns(new AlertEvaluationResult(1, 0, 0, [alert]));

        var preference = AlertPreference.CreateDefaults(userId, DateTime.UtcNow);

        var preferenceRepository = Substitute.For<IAlertPreferenceRepository>();
        preferenceRepository.GetByUserIdAsync(userId, Arg.Any<CancellationToken>()).Returns(preference);

        var notifier = Substitute.For<IAlertNotifier>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.GetUserId().Returns(userId);

        var handler = new EvaluateMyAlertsCommandHandler(
            evaluator, notifier, preferenceRepository, unitOfWork, currentUser);

        await handler.HandleAsync(new EvaluateMyAlertsCommand());

        await notifier.Received(1).NotifyAsync(userId, Arg.Is<IReadOnlyList<UserAlert>>(items => items.Count == 1), Arg.Any<CancellationToken>());
    }
}