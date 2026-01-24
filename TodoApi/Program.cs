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
    
    // Debug logging to help troubleshoot
    var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger("DatabaseSetup");
    
    if (builder.Environment.IsDevelopment())
    {
        // Use SQLite for local development
        logger.LogInformation("Using SQLite for local development: {ConnectionString}", connectionString);
        options.UseSqlite(connectionString);
    }
    else
    {
        // Use PostgreSQL for production (Render)
        var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
        if (!string.IsNullOrEmpty(databaseUrl))
        {
            // Convert PostgreSQL URL format to Npgsql connection string format
            connectionString = ConvertPostgreSqlUrlToConnectionString(databaseUrl);
        }
        
        logger.LogInformation("Using PostgreSQL for production. Connection string length: {Length}", connectionString?.Length ?? 0);
        
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("No database connection string found. Please set DATABASE_URL environment variable for production.");
        }
        
        options.UseNpgsql(connectionString);
    }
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
    
    // Development policy - very permissive for local development
    options.AddPolicy("Development", policy =>
    {
        policy.SetIsOriginAllowed(origin => true) // Allow any origin including file://
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
    
    // Production policy - more restrictive
    options.AddPolicy("Production", policy =>
    {
        policy.WithOrigins(
                  "https://todo-azure-app.onrender.com", // Your Render app URL
                  "http://localhost:5195",
                  "http://localhost:3000"
              )
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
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
    app.UseCors("Development");
}
else
{
    app.UseCors("Production");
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
