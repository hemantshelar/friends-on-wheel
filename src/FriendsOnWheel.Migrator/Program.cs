using FriendsOnWheel.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var basePath = AppContext.BaseDirectory;
var configuration = new ConfigurationBuilder()
    .SetBasePath(basePath)
    .AddJsonFile("appsettings.json", optional: true)
    .AddJsonFile("appsettings.Development.json", optional: true)
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .Build();

var connectionString = configuration.GetConnectionString("friendsdb")
    ?? configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'friendsdb' not configured.");

var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
optionsBuilder.UseSqlServer(connectionString);

await using var context = new AppDbContext(optionsBuilder.Options);
await context.Database.MigrateAsync();

Console.WriteLine("Database migrations applied successfully.");
