using GymManagementSystem.Data;
using GymManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Extensions
{
    public static class ProgramExtenstions
    {
        public async static Task MigrateAndSeedAsync(this WebApplication app) 
        {
            //DataSeeding
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync());
            if (pending.Count() > 0)
            {
                logger.LogInformation($"Apply Pending Migrations with Count:{pending.Count()}");
                await dbContext.Database.MigrateAsync();
            }
            
            var folderSeedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            await GymDataSeeding.SeedAsync(dbContext, folderSeedPath, logger);

        }
    }
}
