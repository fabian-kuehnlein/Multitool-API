using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Multitool.Domain.Interfaces.Authentication;
using Multitool.Domain.Interfaces.Calendar;
using Multitool.Domain.Interfaces.CustomTable;
using Multitool.Domain.Interfaces.Identity;
using Multitool.Domain.Interfaces.Kanban;
using Multitool.Domain.Interfaces.Shared;
using Multitool.Domain.Interfaces.Todo;
using Multitool.Domain.Interfaces.WorkTime;
using Multitool.Infrastructure.ApiClients;
using Multitool.Infrastructure.Authentication;
using Multitool.Infrastructure.Data;
using Multitool.Infrastructure.Repositories.Calendar;
using Multitool.Infrastructure.Repositories.CustomTable;
using Multitool.Infrastructure.Repositories.Identity;
using Multitool.Infrastructure.Repositories.Kanban;
using Multitool.Infrastructure.Repositories.Shared;
using Multitool.Infrastructure.Repositories.Todo;
using Multitool.Infrastructure.Repositories.WorkTime;

namespace Multitool.Infrastructure;

public static class Setup
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Database connection string is missing. Set DB_CONNECTION_STRING in environment variables.");

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<ICalendarRepository, CalendarRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICustomTableRepository, CustomTableRepository>();
        services.AddScoped<ITodoRepository, TodoRepository>();

        services.AddScoped<IWorkDayRepository, WorkDayRepository>();
        services.AddScoped<ISettingRepository, SettingRepository>();

        services.AddScoped<IBoardRepository, BoardRepository>();
        services.AddScoped<ICardRepository, CardRepository>();

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 10,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorCodesToAdd: null
                    );
                })
        );

        services.AddHttpClient<ICalendarApiClient, CalendarApiClient>(client =>
        {
            client.BaseAddress = new Uri("https://get.api-feiertage.de");
        });

        return services;
    }
}
