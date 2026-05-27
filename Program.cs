using System.Runtime.Serialization;
using Serilog;
using Microsoft.EntityFrameworkCore;
using Shortly.Application.Interfaces;
using Shortly.Infrastructure.Persistence;
using Shortly.Infrastructure.Seed;
using Shortly.Application.Services;

// The main entry point of the application, responsible for configuring ans running the web application.

// 1. Create a web application builder with the provided command-line arguments.
var builder = WebApplication.CreateBuilder(args);

// Add web services to the builder.
builder.Services.AddRazorPages();

// Add database context with SQLite provider.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDbContext") ??
        throw new InvalidOperationException("Connection string 'AppDbContext' not found."))
);

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ILinkService, LinkService>();

// Add Serilog
builder.Host.UseSerilog((hostingContext, services, configuration) =>
    configuration.ReadFrom.Configuration(hostingContext.Configuration)
);

// 2. Build the web application.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    // app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.MapGet("/r/{shortUrl}", async (string shortUrl, AppDbContext dbContext, ILogger<Program> logger) =>
{
    var link = await dbContext.Links.Include(l => l.User).FirstOrDefaultAsync(l => l.ShortUrl == shortUrl);
    if (link is null)
    {
        logger.LogWarning("Redirect failed: shortUrl {ShortUrl} not found.", shortUrl);
        return Results.NotFound($"No redirect found for '{shortUrl}'.");
    }

    link.IncrementClicks();
    await dbContext.SaveChangesAsync();
    return Results.Redirect(link.Url);
});

// 3. Create a scope to accerss the services for initialization tasks.
using (var scope = app.Services.CreateScope())
{
    // Get the required services for database initialization.
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Get the logger factory to create loggers for the seeding process.
    var logFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();

    // Create a logger for the Program class to log the seeding process.
    var log = logFactory.CreateLogger<Program>();

    log.LogDebug("Initializing..");

    // Initialize the system by applying migrations and seeding the database with default data.
    // Seed the database with initial data.
    await DbInitializer.Seed(dbContext, logFactory.CreateLogger<DbInitializer>());

    var userService = new UserService(dbContext, logFactory.CreateLogger<UserService>());

    foreach (var user in await userService.GetAllUsers())
    {
        log.LogInformation(" - {Email}", user.Email);
    }

    log.LogDebug("Initializing ok.");
}

app.Run();
