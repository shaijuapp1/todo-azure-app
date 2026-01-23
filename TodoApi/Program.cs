using TodoApi.Services;
using TodoApi.Data;
using Microsoft.EntityFrameworkCore;

// Create builder with optimized configuration for containers
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = Directory.GetCurrentDirectory()
});

// Disable file watchers in production to avoid inotify limits
if (builder.Environment.IsProduction())
{
    builder.Configuration.Sources.Clear();
    builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);
    builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: false);
    builder.Configuration.AddEnvironmentVariables();
    builder.Configuration.AddCommandLine(args);
}

// Add services to the container
builder.Services.AddControllers();

// Add Entity Framework and Database Context
builder.Services.AddDbContext<TodoDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connectionString))
    {
        // Fallback to environment variable for Render deployment
        var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
        if (!string.IsNullOrEmpty(databaseUrl))
        {
            // Convert PostgreSQL URL format to Npgsql connection string format
            connectionString = ConvertPostgreSqlUrlToConnectionString(databaseUrl);
        }
    }
    
    // Debug logging to help troubleshoot
    var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger("DatabaseSetup");
    logger.LogInformation("Connection string from config: '{ConfigConnectionString}'", 
        builder.Configuration.GetConnectionString("DefaultConnection") ?? "NULL");
    logger.LogInformation("Connection string from environment: '{EnvConnectionString}'", 
        Environment.GetEnvironmentVariable("DATABASE_URL") ?? "NULL");
    logger.LogInformation("Final connection string length: {Length}", connectionString?.Length ?? 0);
    
    if (string.IsNullOrEmpty(connectionString))
    {
        throw new InvalidOperationException("No database connection string found. Please set CONNECTION_STRING or DATABASE_URL environment variable.");
    }
    
    options.UseNpgsql(connectionString);
});

// Register our Todo service - Use Database service instead of InMemory
builder.Services.AddScoped<ITodoService, DatabaseTodoService>();

// Add CORS support
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
    
    // Additional policy specifically for file:// URLs
    options.AddPolicy("AllowFileUrls", policy =>
    {
        policy.SetIsOriginAllowed(origin => true) // Allow any origin including file://
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
    
    // Production policy - more restrictive
    options.AddPolicy("Production", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy.SetIsOriginAllowed(origin => true)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        }
        else
        {
            policy.WithOrigins("https://your-domain.com") // Replace with your domain
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
    });
});

// Add Swagger/OpenAPI services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Todo API",
        Version = "v1",
        Description = "A simple ASP.NET Core Web API for managing Todo items",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Developer",
            Email = "developer@example.com"
        }
    });

    // Include XML documentation if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Todo API v1");
        options.RoutePrefix = string.Empty; // Make Swagger UI available at the root
        options.DisplayRequestDuration();
        options.EnableTryItOutByDefault();
    });
}

app.UseHttpsRedirection();

// Enable static files (for serving HTML, CSS, JS from wwwroot)
app.UseDefaultFiles(); // Serves index.html as default
app.UseStaticFiles();

// Enable CORS - use appropriate policy based on environment
if (app.Environment.IsDevelopment())
{
    app.UseCors("AllowFileUrls");
}
else
{
    app.UseCors("AllowAll"); // For production, you might want to be more restrictive
}

// Map controllers
app.MapControllers();

// Add a simple health check endpoint
app.MapGet("/health", () => new { Status = "Healthy", Timestamp = DateTime.UtcNow })
    .WithName("HealthCheck")
    .WithTags("Health");

// Ensure database is created and migrated
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        logger.LogInformation("Ensuring database is created...");
        await context.Database.EnsureCreatedAsync();
        logger.LogInformation("Database is ready!");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while creating the database.");
        throw;
    }
}

// Helper function to convert PostgreSQL URL to Npgsql connection string
static string ConvertPostgreSqlUrlToConnectionString(string databaseUrl)
{
    var uri = new Uri(databaseUrl);
    var connectionStringBuilder = new System.Text.StringBuilder();
    
    connectionStringBuilder.Append($"Host={uri.Host}");
    
    if (uri.Port != -1)
    {
        connectionStringBuilder.Append($";Port={uri.Port}");
    }
    
    connectionStringBuilder.Append($";Database={uri.LocalPath.Substring(1)}"); // Remove leading slash
    
    if (!string.IsNullOrEmpty(uri.UserInfo))
    {
        var userInfo = uri.UserInfo.Split(':');
        if (userInfo.Length > 0)
        {
            connectionStringBuilder.Append($";Username={userInfo[0]}");
        }
        if (userInfo.Length > 1)
        {
            connectionStringBuilder.Append($";Password={userInfo[1]}");
        }
    }
    
    connectionStringBuilder.Append(";SSL Mode=Require;Trust Server Certificate=true");
    
    return connectionStringBuilder.ToString();
}

app.Run();
