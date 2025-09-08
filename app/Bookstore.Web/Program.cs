
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity.SqlServer;
using WebOptimizer;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources from Web.config
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Configure connection strings
            // Using EntityFramework 6 (not Core)
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            if (!string.IsNullOrEmpty(connectionString))
            {
                System.Data.Entity.Database.SetInitializer<System.Data.Entity.DbContext>(null);
            }

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews(options =>
            {
                options.EnableEndpointRouting = true;
            });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options => {
                    // Configure MVC options if needed
                })
                .AddRazorRuntimeCompilation();

            // Add optimization services (replacement for BundleConfig)
            builder.Services.AddWebOptimizer(pipeline =>
            {
                // Configure bundles here if needed
            });

            // Add logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Add service configurations based on Web.config appSettings
            ConfigureServices(builder);

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.EnvironmentName == "Development" ||
                builder.Configuration["Environment"] == "Development")
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Use WebOptimizer (replacement for BundleConfig)
            app.UseWebOptimizer();

            app.UseRouting();

            app.UseAuthorization();

            // Register routes (replacement for RouteConfig)
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Register areas
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
            });

            // Global error handler
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "Unhandled exception");
                    throw;
                }
            });

            app.Run();
        }

        private static void ConfigureServices(WebApplicationBuilder builder)
        {
            // Configure services based on appSettings from Web.config
            var authService = builder.Configuration["Services/Authentication"] ?? "local";
            var dbService = builder.Configuration["Services/Database"] ?? "local";
            var fileService = builder.Configuration["Services/FileService"] ?? "local";
            var imageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
            var loggingService = builder.Configuration["Services/LoggingService"] ?? "local";

            // Add additional service configuration based on settings
            if (authService == "aws")
            {
                // Configure AWS authentication services
                // Using values from configuration
            }

            if (fileService == "aws")
            {
                // Configure AWS file services
                // Using values from configuration
            }

            // Configure client validation
            var clientValidationEnabled = builder.Configuration.GetValue<bool>("ClientValidationEnabled", true);
            if (clientValidationEnabled)
            {
                // Configure client validation
            }
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }
}
