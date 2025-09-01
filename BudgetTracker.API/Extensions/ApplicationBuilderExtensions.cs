using BudgetTracker.API.Middleware;
using BudgetTracker.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.API.Extensions;

public static class ApplicationBuilderExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

        using var db = scope.ServiceProvider.GetRequiredService<BudgetTrackerContext>();
      
        db.Database.Migrate();
    }

    public static void UseCustomExceptionHandler(this IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}