using Microsoft.EntityFrameworkCore;

namespace F1_Webservice;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        // Remove our import arguments before ASP.NET reads its own configuration arguments.
        var options = args.ToList();
        int importIndex = options.IndexOf("--import");
        int? importYear = null;
        if (importIndex >= 0)
        {
            if (importIndex + 1 >= options.Count || !int.TryParse(options[importIndex + 1], out int year)
                || year < 2023 || year > DateTime.UtcNow.Year)
            {
                Console.Error.WriteLine("Usage: dotnet run -- --import YEAR (2023 to current year)");
                return 1;
            }
            importYear = year;
            options.RemoveRange(importIndex, 2);
        }

        var builder = WebApplication.CreateBuilder(options.ToArray());
        var connectionString = builder.Configuration.GetConnectionString("F1");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.Error.WriteLine("Configure ConnectionStrings:F1 in appsettings.Development.json and use --environment Development.");
            return 1;
        }

        // Import mode saves the data and exits without starting the web server.
        if (importYear.HasValue)
        {
            try
            {
                using var api = new HttpClient { BaseAddress = new Uri("https://api.openf1.org/v1/"), Timeout = TimeSpan.FromSeconds(30) };
                await new ImportService(api, connectionString).ImportAsync(importYear.Value);
                return 0;
            }
            catch (Exception error)
            {
                Console.Error.WriteLine($"Import failed: {error.Message}");
                return 1;
            }
        }

        builder.Services.AddDbContext<F1DbContext>(options =>
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0))));
        builder.Services.AddScoped<DbManager>();
        builder.Services.AddControllers();
        var app = builder.Build();
        app.UseExceptionHandler(errors => errors.Run(async context =>
        {
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new { error = "Could not read MySQL. Check the service console and database connection." });
        }));
        app.MapControllers();
        await app.RunAsync();
        return 0;
    }
}
