
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using NLog;
using NLog.Extensions.Logging;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddControllersWithViews();

            // Configure connection strings
            builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");

            // Add configuration for app settings
            builder.Services.Configure<Dictionary<string, string>>(options =>
            {
                options["Environment"] = builder.Configuration["Environment"] ?? "Development";
                options["Services/Authentication"] = builder.Configuration["Services/Authentication"] ?? "local";
                options["Services/Database"] = builder.Configuration["Services/Database"] ?? "local";
                options["Services/FileService"] = builder.Configuration["Services/FileService"] ?? "local";
                options["Services/ImageValidationService"] = builder.Configuration["Services/ImageValidationService"] ?? "local";
                options["Services/LoggingService"] = builder.Configuration["Services/LoggingService"] ?? "local";
                options["Authentication/Cognito/LocalClientId"] = builder.Configuration["Authentication/Cognito/LocalClientId"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']";
                options["Authentication/Cognito/AppRunnerClientId"] = builder.Configuration["Authentication/Cognito/AppRunnerClientId"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']";
                options["Authentication/Cognito/MetadataAddress"] = builder.Configuration["Authentication/Cognito/MetadataAddress"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']";
                options["Authentication/Cognito/CognitoDomain"] = builder.Configuration["Authentication/Cognito/CognitoDomain"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']";
                options["Files/BucketName"] = builder.Configuration["Files/BucketName"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/FileService == 'aws']";
                options["Files/CloudFrontDomain"] = builder.Configuration["Files/CloudFrontDomain"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/FileService == 'aws']";
            });

            // Add NLog logging
            builder.Logging.ClearProviders();
            builder.Logging.AddNLog();

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // Global error handling middleware
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    var logger = LogManager.GetCurrentClassLogger();
                    logger.Error(ex);
                    throw;
                }
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}