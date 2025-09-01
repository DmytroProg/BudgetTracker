using BudgetTracker.Application.Abstractions.Clock;
using BudgetTracker.Domain.Abstractions;
using BudgetTracker.Domain.Budgets;
using BudgetTracker.Domain.Users;
using BudgetTracker.Infrastructure.Clock;
using BudgetTracker.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BudgetTracker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, 
                                                       IConfiguration configuration)
    {
        
        services.AddTransient<IDateTimeProvider, DateTimeProvider>();
        
        var connectionString = configuration.GetConnectionString("Database") ??
                               throw new ArgumentNullException(nameof(configuration));
        services.AddDbContext<BudgetTrackerContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBudgetRepository, BudgetRepository>();

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<BudgetTrackerContext>());
        services.AddScoped<IDbSetProvider>(sp => sp.GetRequiredService<BudgetTrackerContext>());
        
        return services;
    }
}