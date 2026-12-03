using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Salary360.Application.Alerts;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Settings;
using Salary360.Domain.Entities;
using Salary360.Domain.Interfaces;
using Salary360.Infrastructure.Alerts;

namespace Salary360.UnitTests.Infrastructure;

public sealed class AlertEvaluationWorkerTests
{
    [Fact]
    public void IsDue_RunsOncePerUtcDay_AtOrAfterConfiguredHour()
    {
        var today = new DateTime(2026, 12, 3, 11, 5, 0, DateTimeKind.Utc);
        var yesterday = DateOnly.FromDateTime(today).AddDays(-1);

        Assert.False(AlertEvaluationWorker.IsDue(today.AddHours(-1), 11, null));
        Assert.True(AlertEvaluationWorker.IsDue(today, 11, null));
        Assert.False(AlertEvaluationWorker.IsDue(today, 11, DateOnly.FromDateTime(today)));
        Assert.True(AlertEvaluationWorker.IsDue(today, 11, yesterday));
    }

    [Fact]
    public async Task Execute_WhenTesting_DoesNotOpenAScope()
    {
        var scopes = Substitute.For<IServiceScopeFactory>();
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Testing");
        var worker = Worker(scopes, environment, new AlertsSettings { Enabled = true });

        await worker.StartAsync(CancellationToken.None);
        await Task.Delay(50);
        await worker.StopAsync(CancellationToken.None);

        scopes.DidNotReceive().CreateScope();
    }

    [Fact]
    public async Task Execute_WhenDisabled_DoesNotOpenAScope()
    {
        var scopes = Substitute.For<IServiceScopeFactory>();
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Development");
        var worker = Worker(scopes, environment, new AlertsSettings { Enabled = false });

        await worker.StartAsync(CancellationToken.None);
        await Task.Delay(50);
        await worker.StopAsync(CancellationToken.None);

        scopes.DidNotReceive().CreateScope();
    }

    [Fact]
    public async Task RunEvaluationPass_ContinuesAfterUserFailure_AndStopsAtDeadline()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var third = Guid.NewGuid();
        var start = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        var clock = new QueueTimeProvider(
        [
            start,
            start,
            start,
            start.AddHours(1)
        ]);

        var evaluator = Substitute.For<IAlertEvaluator>();
        evaluator.EvaluateAsync(first, Arg.Any<CancellationToken>())
            .Returns<Task<AlertEvaluationResult>>(_ => throw new InvalidOperationException("boom"));
        evaluator.EvaluateAsync(second, Arg.Any<CancellationToken>())
            .Returns(new AlertEvaluationResult(0, 0, 0, Array.Empty<UserAlert>()));

        var preferences = Substitute.For<IAlertPreferenceRepository>();
        preferences.GetByUserIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((AlertPreference?)null);
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(1);
        var digest = Substitute.For<IAlertDigestSender>();
        digest.TrySendDailyDigestAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(false);

        var root = Scope(
            (typeof(IAlertEvaluationUserSource), Users(first, second, third)),
            (typeof(IUserAlertRepository), Repository()),
            (typeof(IOptions<AlertsSettings>), Options.Create(new AlertsSettings
            {
                BatchSize = 10,
                MaxRunMinutes = 0,
                RetentionDays = 90
            })));
        var userScope = Scope(
            (typeof(IAlertEvaluator), evaluator),
            (typeof(IAlertNotifier), Substitute.For<IAlertNotifier>()),
            (typeof(IAlertDigestSender), digest),
            (typeof(IAlertPreferenceRepository), preferences),
            (typeof(IUnitOfWork), unitOfWork));

        var opened = 0;
        var scopes = Substitute.For<IServiceScopeFactory>();
        scopes.CreateScope().Returns(_ =>
        {
            opened++;
            return opened == 1 ? root : userScope;
        });

        var worker = Worker(scopes, Development(), new AlertsSettings(), clock);
        await worker.RunEvaluationPassAsync(start.UtcDateTime, CancellationToken.None);

        await evaluator.Received(1).EvaluateAsync(first, Arg.Any<CancellationToken>());
        await evaluator.Received(1).EvaluateAsync(second, Arg.Any<CancellationToken>());
        await evaluator.DidNotReceive().EvaluateAsync(third, Arg.Any<CancellationToken>());
    }

    private static AlertEvaluationWorker Worker(
        IServiceScopeFactory scopes,
        IHostEnvironment environment,
        AlertsSettings settings,
        TimeProvider? time = null)
        => new(
            scopes,
            Options.Create(settings),
            environment,
            time ?? TimeProvider.System,
            NullLogger<AlertEvaluationWorker>.Instance);

    private static IHostEnvironment Development()
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Development");
        return environment;
    }

    private static IAlertEvaluationUserSource Users(params Guid[] ids)
    {
        var source = Substitute.For<IAlertEvaluationUserSource>();
        source.ListCandidatesAsync(Arg.Any<CancellationToken>())
            .Returns(ids.Select(id => new AlertEvaluationCandidate(id, "hidden")).ToList());
        return source;
    }

    private static IUserAlertRepository Repository()
    {
        var repository = Substitute.For<IUserAlertRepository>();
        repository.DeleteOldClosedAsync(Arg.Any<DateTime>(), Arg.Any<CancellationToken>()).Returns(0);
        return repository;
    }

    private static IServiceScope Scope(params (Type Type, object Service)[] services)
    {
        var provider = Substitute.For<IServiceProvider>();
        foreach (var (type, service) in services)
            provider.GetService(type).Returns(service);
        var scope = Substitute.For<IServiceScope>();
        scope.ServiceProvider.Returns(provider);
        return scope;
    }

    private sealed class QueueTimeProvider(IEnumerable<DateTimeOffset> times) : TimeProvider
    {
        private readonly Queue<DateTimeOffset> pending = new(times);
        private DateTimeOffset current = times.First();

        public override DateTimeOffset GetUtcNow()
        {
            if (pending.Count > 0)
                current = pending.Dequeue();
            return current;
        }
    }
}
