using API_Assignments.Contexts;
using API_Assignments.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace API_Assignments.DataSeeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, String FolderPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Clinics.AnyAsync())
                {
                    var clinics = LoadingFromJson<Clinic>(FolderPath, "clinics.json");
                    dbContext.Clinics.AddRange(clinics);

                    if (dbContext.ChangeTracker.HasChanges())
                    {
                        await dbContext.SaveChangesAsync(ct);
                        logger.LogInformation("Seeded clinics data.");
                    }
                    else
                    {
                        logger.LogInformation("No changes detected in clinics data.");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while seeding clinics data.");
            }
        }

        private static List<T> LoadingFromJson<T>(string folderPath, string fileName)
        {
            var fullPath = Path.Combine(folderPath, fileName);
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"File not found: {fullPath}");
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(fullPath), options) ?? [];
        }
    }
}
