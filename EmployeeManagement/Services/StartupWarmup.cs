using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Services;

/// <summary>
/// Прогревает EF-модель и пул подключений к БД в фоне после старта,
/// чтобы первый вход пользователя не ждал инициализацию.
/// </summary>
public sealed class StartupWarmup : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<StartupWarmup> _logger;

    public StartupWarmup(
        IServiceScopeFactory scopeFactory,
        ILogger<StartupWarmup> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Yield();

            await using var scope = _scopeFactory.CreateAsyncScope();
            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            await context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    user => user.Email == string.Empty,
                    stoppingToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogWarning(
                exception,
                "Не удалось прогреть подключение к базе данных при старте.");
        }
    }
}
