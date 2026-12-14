using EventEase.Data;
using Microsoft.EntityFrameworkCore;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Logging;

namespace EventEase
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //  DATABASE 
            // In development:  reads "DefaultConnection" from appsettings.json (LocalDB)
            // In production:   reads "DefaultConnection" from Azure App Service
            //                  Environment Variables (set via Configuration tab in Azure Portal)
            //                  This keeps the password OUT of source control.
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        // Retry logic — Azure SQL can have transient connection blips on cold start
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorNumbersToAdd: null);
                    }));

            // BLOB STORAGE 
            // In development:  falls back to UseDevelopmentStorage=true (Azurite)
            // In production:   reads from AzureStorage:BlobConnectionString in app settings
            builder.Services.AddSingleton(x =>
                new BlobServiceClient(
                    builder.Configuration["StorageConnection"]
                    ?? "UseDevelopmentStorage=true"));

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // RESILIENT STARTUP BLOCK 
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILogger<Program>>();

                // 1. Database Migration
                // UPDATED: Added retry loop for Azure SQL cold-start latency.
                // Azure SQL sometimes takes a few seconds to accept connections right after
                // the App Service starts — this retries up to 3 times before giving up.
                /* int migrationAttempts = 0;
                bool migrationSuccess = false;

                while (migrationAttempts < 3 && !migrationSuccess)
                {
                    try
                    {
                        migrationAttempts++;
                        var db = services.GetRequiredService<ApplicationDbContext>();
                        await db.Database.MigrateAsync();
                        migrationSuccess = true;
                        logger.LogInformation("Database migration succeeded on attempt {Attempt}.", migrationAttempts);
                    }
                    catch (Exception ex) when (migrationAttempts < 3)
                    {
                        logger.LogWarning(ex, "Migration attempt {Attempt} failed. Retrying in 5 seconds...", migrationAttempts);
                        await Task.Delay(TimeSpan.FromSeconds(5));
                    }
                    catch (Exception ex)
                    {
                        // All 3 attempts failed — crash intentionally.
                        // App is completely unusable without the database.
                        logger.LogError(ex, "Database migration failed after {Attempts} attempts.", migrationAttempts);
                        throw;
                    }
                } */

                // 2. Blob Container Initialisation (Graceful degradation)
                // This runs against Azure Blob Storage in production.
                // CreateIfNotExistsAsync is safe to call repeatedly — it does nothing if the
                // container already exists.
                try
                {
                    var blobService = services.GetRequiredService<BlobServiceClient>();
                    foreach (var container in new[] { "venue-images", "event-images" })
                    {
                        var client = blobService.GetBlobContainerClient(container);
                        await client.CreateIfNotExistsAsync(PublicAccessType.Blob);
                        logger.LogInformation("Blob container '{Container}' ready.", container);
                    }
                }
                catch (Exception ex)
                {
                    // Log but do NOT throw — app runs without images rather than crashing.
                    logger.LogWarning(ex, "Blob container init failed. Images will not be available.");
                }
            }

            // MIDDLEWARE PIPELINE
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}