using mvp.Data;
using mvp.Data.Repositories;
using mvp.Data.Repositories.Interface;
using mvp.Data.Entities.Events;
using mvp.Middleware;
using mvp.Services;
using mvp.Services.Interface;
using mvp.Services.EventHandlers;
using mvp.Utilities.Context;
using mvp.Utilities.DomainEvents;
using Microsoft.EntityFrameworkCore;

namespace mvp.Configurations;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        services.AddScoped<IRequestContext, RequestContext>();

        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        
        services.AddScoped<IDomainEventHandler<UserCreatedEvent>, UserCreatedEventHandler>();

        return services;
    }

    public static IServiceCollection AddMiddlewareServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<RequestResponseLoggingMiddleware>();
        
        return services;
    }

    public static WebApplication UseApplicationMiddleware(this WebApplication app)
    {
        app.UseMiddleware<GlobalExceptionHandler>();
        app.UseMiddleware<RequestResponseLoggingMiddleware>();

        return app;
    }
}