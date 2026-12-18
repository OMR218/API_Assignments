using API_Assignments.Contexts;
using API_Assignments.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace API_Assignments
{
    public static class ProgramExtention
    {
        public static async Task<WebApplication> MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

            var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

            if (pendingMigrations.Count > 0)
            {
                logger.LogInformation($"Applying {pendingMigrations.Count} pending migrations.");
                await dbContext.Database.MigrateAsync();
            }
            
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");
            await ClinicDataSeeder.SeedAsync(dbContext, folderPath, logger);

            return app;
        }
    }
}
