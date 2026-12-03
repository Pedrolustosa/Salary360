using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Settings;
using Salary360.Domain.Interfaces;

namespace Salary360.Infrastructure.Alerts;

public sealed class AlertEvaluationWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<AlertsSettings> settings,
    IHostEnvironment environment,
    TimeProvider time,
    ILogger<AlertEvaluationWorker> logger) : BackgroundService
{
    private static readonly SemaphoreSlim RunLock = new(1, 1);
    private static DateOnly? _lastCompletedUtcDate;

    private static readonly TimeSpan LoopDelay = TimeSpan.FromHours(1);

    internal static bool IsDue(DateTime nowUtc, int evaluationHourUtc, DateOnly? lastCompletedUtcDate)
        => nowUtc.Hour >= evaluationHourUtc && lastCompletedUtcDate != DateOnly.FromDateTime(nowUtc);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!settings.Value.Enabled || environment.IsEnvironment("Testing"))
        {
            logger.LogInformation("Alert evaluation worker is disabled for this host.");
            return;
        }

        logger.LogInformation("Alert evaluation worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await TryRunDailyEvaluationAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Unexpected error in the alert evaluation worker loop.");
            }

            try
            {
                await Task.Delay(LoopDelay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task TryRunDailyEvaluationAsync(CancellationToken stoppingToken)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        var evaluationHour = settings.Value.EvaluationHourUtc;

        if (!IsDue(now, evaluationHour, _lastCompletedUtcDate))
            return;

        if (!await RunLock.WaitAsync(TimeSpan.Zero, stoppingToken))
            return;

        try
        {
            if (_lastCompletedUtcDate == today)
                return;

            now = time.GetUtcNow().UtcDateTime;
            if (!IsDue(now, evaluationHour, _lastCompletedUtcDate))
                return;

            await RunEvaluationPassAsync(now, stoppingToken);
            _lastCompletedUtcDate = today;
        }
        finally
        {
            RunLock.Release();
        }
    }

    internal async Task RunEvaluationPassAsync(DateTime startedAtUtc, CancellationToken stoppingToken)
    {
        using var scope = scopeFactory.CreateScope();
        var userSource = scope.ServiceProvider.GetRequiredService<IAlertEvaluationUserSource>();
        var alertRepository = scope.ServiceProvider.GetRequiredService<IUserAlertRepository>();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<AlertsSettings>>().Value;

        var deadline = startedAtUtc.AddMinutes(options.MaxRunMinutes);
        var candidates = await userSource.ListCandidatesAsync(stoppingToken);

        logger.LogInformation(
            "Starting daily alert evaluation for {UserCount} users (batch size {BatchSize}).",
            candidates.Count,
            options.BatchSize);

        var cutoff = startedAtUtc.AddDays(-options.RetentionDays);
        var deleted = await alertRepository.DeleteOldClosedAsync(cutoff, stoppingToken);
        if (deleted > 0)
            logger.LogInformation("Deleted {Count} closed alerts older than retention.", deleted);

        var processed = 0;
        foreach (var batch in candidates.Chunk(options.BatchSize))
        {
            if (time.GetUtcNow().UtcDateTime > deadline)
            {
                logger.LogWarning(
                    "Daily alert evaluation stopped after {Processed} users: max run time exceeded.",
                    processed);
                break;
            }

            foreach (var candidate in batch)
            {
                if (time.GetUtcNow().UtcDateTime > deadline)
                    break;

                try
                {
                    await EvaluateUserAsync(candidate.UserId, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Alert evaluation failed for a user in the daily batch.");
                }

                processed++;
            }
        }

        logger.LogInformation("Daily alert evaluation finished. Users processed: {Processed}.", processed);
    }

    private async Task EvaluateUserAsync(Guid userId, CancellationToken stoppingToken)
    {
        using var scope = scopeFactory.CreateScope();
        var evaluator = scope.ServiceProvider.GetRequiredService<IAlertEvaluator>();
        var notifier = scope.ServiceProvider.GetRequiredService<IAlertNotifier>();
        var digest = scope.ServiceProvider.GetRequiredService<IAlertDigestSender>();
        var preferenceRepository = scope.ServiceProvider.GetRequiredService<IAlertPreferenceRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var result = await evaluator.EvaluateAsync(userId, stoppingToken);

        var preference = await preferenceRepository.GetByUserIdAsync(userId, stoppingToken);
        if (preference?.InAppEnabled == true && result.ToNotify.Count > 0)
            await notifier.NotifyAsync(userId, result.ToNotify, stoppingToken);

        await unitOfWork.SaveChangesAsync(stoppingToken);

        try
        {
            await digest.TrySendDailyDigestAsync(userId, stoppingToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Daily alert digest failed for a user in the batch.");
        }
    }
}