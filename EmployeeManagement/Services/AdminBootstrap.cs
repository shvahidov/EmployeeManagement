using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Services;

public static class AdminBootstrap
{
    /// <summary>
    /// Создаёт администратора из секции BootstrapAdmin, если он ещё
    /// не существует. Пароль никогда не перезаписывается у уже
    /// существующей учётной записи.
    /// </summary>
    public static async Task SeedAsync(
        IServiceProvider services,
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var email = configuration["BootstrapAdmin:Email"]
            ?.Trim()
            .ToLowerInvariant();

        var password = configuration["BootstrapAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
        {
            logger.LogWarning(
                "BootstrapAdmin:Email задан, но BootstrapAdmin:Password пуст "
                + "или короче 8 символов. Администратор не создан.");
            return;
        }

        try
        {
            await using var scope = services.CreateAsyncScope();

            var context = scope.ServiceProvider
                .GetRequiredService<IApplicationDbContext>();

            var passwordHasher = scope.ServiceProvider
                .GetRequiredService<IPasswordHasher<User>>();

            var user = await context.Users.FirstOrDefaultAsync(
                item => item.Email == email,
                cancellationToken);

            if (user is null)
            {
                user = new User
                {
                    Id = Guid.NewGuid(),
                    Email = email,
                    Role = UserRoles.Admin
                };

                user.PasswordHash = passwordHasher.HashPassword(
                    user,
                    password);

                context.Users.Add(user);
                await context.SaveChangesAsync(cancellationToken);

                if (logger.IsEnabled(LogLevel.Information))
                {
                    logger.LogInformation(
                        "Bootstrap-администратор {Email} создан.",
                        email);
                }

                return;
            }

            var changed = false;

            if (user.Role != UserRoles.Admin)
            {
                user.Role = UserRoles.Admin;
                changed = true;
            }

            if (string.IsNullOrEmpty(user.PasswordHash))
            {
                user.PasswordHash = passwordHasher.HashPassword(
                    user,
                    password);
                changed = true;
            }

            if (changed)
            {
                await context.SaveChangesAsync(cancellationToken);

                if (logger.IsEnabled(LogLevel.Information))
                {
                    logger.LogInformation(
                        "Учётная запись {Email} назначена bootstrap-администратором.",
                        email);
                }
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(
                exception,
                "Не удалось создать bootstrap-администратора.");
        }
    }
}
