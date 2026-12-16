using DevCardResumeWithReact.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers with camelCase JSON, matching the React client's property names.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

// OpenAPI document (served at /openapi/v1.json in Development).
builder.Services.AddOpenApi();

// Seeded in-memory content. Replace with a database-backed implementation later without touching controllers.
builder.Services.AddSingleton<IPortfolioDataService, PortfolioDataService>();

// CORS for the React dev server (Vite on 5173, or the SPA proxy on 60415).
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:5173", "https://localhost:60415" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactClient", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("ReactClient");
app.UseAuthorization();

app.MapControllers();

// Serve the React app for any other route (client-side routing).
app.MapFallbackToFile("/index.html");

app.Run();
