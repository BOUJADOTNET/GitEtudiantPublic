using GestionEtudiant.Interfaces;
using GestionEtudiant.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;

namespace GestionEtudiant.Extensions
{
    /// <summary>
    /// Extension methods for organizing service registrations in a clean, modular way
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Configures Entity Framework database context with connection pooling and optimizations
        /// </summary>
        public static IServiceCollection ConfigureDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContextPool<AppDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 3,
                            maxRetryDelay: TimeSpan.FromSeconds(30),
                            errorNumbersToAdd: null);
                        sqlOptions.CommandTimeout(120);
                    });
                
                // Enable sensitive data logging in development only
                if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                {
                    options.EnableSensitiveDataLogging();
                    options.EnableDetailedErrors();
                }
            });

            return services;
        }

        /// <summary>
        /// Registers repository pattern implementations using scoped lifetime for better performance
        /// </summary>
        public static IServiceCollection ConfigureRepositories(this IServiceCollection services)
        {
            // Using scoped instead of transient for better performance in web applications
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            return services;
        }

        /// <summary>
        /// Registers business service layer with proper dependency injection
        /// </summary>
        public static IServiceCollection ConfigureBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IService, ServiceImpl>();
            
            // Add additional services here as the application grows
            // services.AddScoped<IEmailService, EmailService>();
            // services.AddScoped<IReportingService, ReportingService>();
            
            return services;
        }

        /// <summary>
        /// Configures API documentation with enhanced Swagger/OpenAPI settings
        /// </summary>
        public static IServiceCollection ConfigureApiDocumentation(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Student Management API",
                    Version = "v1.0",
                    Description = "A comprehensive API for managing student academic data",
                    Contact = new OpenApiContact
                    {
                        Name = "Development Team",
                        Email = "dev@studentmanagement.com"
                    }
                });

                // Include XML comments if available
                var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }
            });

            return services;
        }

        /// <summary>
        /// Configures API controllers with modern options and JSON settings
        /// </summary>
        public static IServiceCollection ConfigureApiControllers(this IServiceCollection services)
        {
            services.AddControllers(options =>
            {
                // Add global filters if needed
                // options.Filters.Add<GlobalExceptionFilter>();
            })
            .ConfigureApiBehaviorOptions(options =>
            {
                // Customize validation error responses
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(e => e.Value?.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray()
                        );

                    return new BadRequestObjectResult(new { Errors = errors });
                };
            })
            .AddJsonOptions(options =>
            {
                // Configure JSON serialization
                options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.WriteIndented = true;
            });

            return services;
        }
    }
}