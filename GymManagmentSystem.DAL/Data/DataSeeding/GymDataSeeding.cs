using GymManagmentSystem.DAL.Data.DBContexts;
using GymManagmentSystem.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Data.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDBContext _dbContext,string seedFolderPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await _dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>(seedFolderPath, "plans.json");
                    if (plans.Any())
                    {
                        _dbContext.Plans.AddRange(plans);
                        logger.LogInformation($"Seeded {plans.Count} plans.");
                    }
                    if (_dbContext.ChangeTracker.HasChanges())
                        await _dbContext.SaveChangesAsync(ct);
                    else
                        logger.LogInformation("Plans already seeded");
                }

                
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym data seeding failed.");
                throw;
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string fileName, string FolderPath)
        {

            var filePath = Path.Combine(FolderPath, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed data file not found: {filePath}");

            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
