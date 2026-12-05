using System.Reflection;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using Multitool.Application.Interfaces.Calendar;
using Multitool.Application.Interfaces.CustomTable;
using Multitool.Application.Interfaces.Identity;
using Multitool.Application.Interfaces.Kanban;
using Multitool.Application.Interfaces.Shared;
using Multitool.Application.Interfaces.Todo;
using Multitool.Application.Interfaces.WorkTime;
using Multitool.Application.Services.Calendar;
using Multitool.Application.Services.CustomTable;
using Multitool.Application.Services.Identity;
using Multitool.Application.Services.Kanban;
using Multitool.Application.Services.Shared;
using Multitool.Application.Services.Todo;
using Multitool.Application.Services.WorkTime;

namespace Multitool.Application;

public static class Setup
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(Assembly.GetExecutingAssembly());

        services.AddMapster();

        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IUserService, UserService>();

        services.AddScoped<IBoardAccessService, BoardAccessService>();
        services.AddScoped<IBoardService, BoardService>();
        services.AddScoped<ICardService, CardService>();
        services.AddScoped<IKanbanCategoryService, KanbanCategoryService>();

        services.AddScoped<ICalendarService, CalendarService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICustomTableService, CustomTableService>();
        services.AddScoped<ITodoService, TodoService>();
        services.AddScoped<IWorkTimePlannerService, WorkTimePlannerService>();
        services.AddScoped<ISettingsService, SettingsService>();

        return services;
    }
}
