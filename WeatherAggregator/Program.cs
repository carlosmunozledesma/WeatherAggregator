using WeatherAggregator.Services;

var builder = WebApplication.CreateBuilder(args);

// Register the weather service for dependency injection
builder.Services.AddScoped<IWeatherService, WeatherService>();

// Add controller support (MVC API style)
builder.Services.AddControllers();

// Add Swagger for API documentation/testing
builder.Services.AddEndpointsApiExplorer();

var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
builder.Services.AddSwaggerGen(c =>
{
    c.IncludeXmlComments(xmlPath);
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Async Weather Aggregator API",
        Version = "v1",
        Description = "Aggregates weather data from multiple sources asynchronously.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Your Name",
            Email = "you@example.com"
        }
    });

    // Optional: show example for WeatherResult
    c.MapType<WeatherAggregator.Models.WeatherResult>(() =>
        new Microsoft.OpenApi.Models.OpenApiSchema
        {
            Type = "object",
            Properties =
            {
                ["sources"] = new Microsoft.OpenApi.Models.OpenApiSchema
                {
                    Type = "object",
                    Example = new Microsoft.OpenApi.Any.OpenApiObject
                    {
                        ["SourceA"] = new Microsoft.OpenApi.Any.OpenApiDouble(22.3),
                        ["SourceB"] = new Microsoft.OpenApi.Any.OpenApiDouble(21.9),
                        ["SourceC"] = new Microsoft.OpenApi.Any.OpenApiDouble(23.1),
                    }
                },
                ["average"] = new Microsoft.OpenApi.Models.OpenApiSchema
                {
                    Type = "number",
                    Format = "double",
                    Example = new Microsoft.OpenApi.Any.OpenApiDouble(22.4)
                }
            }
        });
});

var app = builder.Build();

// Enable Swagger UI in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Map controller routes (automatically scans Controllers folder)
app.MapControllers();

app.Run();

public partial class Program { }