using CarRentalSystem.Data.DatabaseContext;
using CarRentalSystem.WebMVC.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using static CarRentalSystem.WebMVC.Constants.WebConstants.Common;

namespace CarRentalSystem.WebMVC
{
    /// <summary>
    ///  Configures and runs the car rental web application.
    /// </summary>
    /// <remarks>
    ///  Registers the database context and SQL Server options, configures identity and MVC services,
    ///  and defines the HTTPS, routing, authorization, static asset, controller, and Razor Pages middleware
    ///  pipeline.
    /// </remarks>
    public class Program
    {
        public static async Task Main()
        {
            #region Application Building and IoC Container Configuration

            // Create a builder for the web application.
            // This builder will be used to configure services, middleware, and other application settings.
            var builder = WebApplication.CreateBuilder();

            // Retrieve the connection string for the database from the application's configuration.
            var connectionString = builder
                .Configuration
                .GetConnectionString(DefKey);

            if (connectionString is null)
            {
                WebMvcException.Throw(NoSuchConnectionKey);
            }

            // Configure the application's database context to use SQL Server with the specified connection string.
            builder.Services.AddDbContext<ApplicationDbContext>((options) =>
            {
                options.UseSqlServer(connectionString, (sqlOptions) =>
                {
                    // Prevent agains SQL injection attacks by using parameterized queries for collections.
                    sqlOptions.UseParameterizedCollectionMode(ParameterTranslationMode.MultipleParameters);
                });
            });

            // Add a developer exception filter for database-related exceptions,
            // which provides detailed error information during development.
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            // Configure the identity system for user authentication and authorization.
            builder.Services
                .AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddEntityFrameworkStores<ApplicationDbContext>();

            // Add support for controllers with views, enabling the MVC pattern in the application.
            builder.Services.AddControllersWithViews();

            //  Build the application using the configured services and settings.
            var app = builder.Build();

            #endregion
            #region HTTP Request Pipeline Configuration

            // Redirect HTTP requests to HTTPS to ensure secure communication between the client and server.
            app.UseHttpsRedirection();

            // Use routing middleware to route incoming HTTP requests to the appropriate controllers and actions.
            app.UseRouting();

            // Serve static files (e.g., CSS, JavaScript, images) from the wwwroot folder.
            app.MapStaticAssets();

            // Configure the application to use authentication and authorization middleware.
            app.UseAuthentication();
            app.UseAuthorization();

            // Map the routes with areas,
            // allowing the application to handle requests for different areas of the application.
            app.MapControllerRoute(
                "RouteWithAreas",
                "{area:exists}/{controller}/{action}/{id?}",
                new { controller = "Account", action = /*profile page*/"Index" },
                new { area = "[a-zA-Z0-9]+", id = "\\d+" }
            );

            // Map the default controller route, specifying the default controller and action to handle requests.
            app.MapControllerRoute(
                "DefaultRoute", 
                "{controller}/{action}/{id?}",
                new { controller = "Home", action = "Index" },
                new { id = @"\d+" }
            ).WithStaticAssets();

            // Map Razor Pages, enabling the use of Razor Pages in the application because of Identity system.
            app.MapRazorPages()
               .WithStaticAssets();

            #endregion
            #region Application Startup

            // Create the database(if not exists) and apply any pending migrations
            // to ensure the database schema is up to date.
            using (var scope = app.Services.CreateScope())
            {
                var context = scope
                    .ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                // Try to migrate the database asynchronously, with a timeout of 2 minutes to prevent
                // long-running migrations(freezed) from blocking the application startup.
                await context.Database.MigrateAsync(
                    new CancellationTokenSource(TimeSpan.FromMinutes(2)).Token
                );
            }

            // Run the application, starting the web server and listening for incoming HTTP requests.
            app.Run();

            #endregion
        }
    }
}