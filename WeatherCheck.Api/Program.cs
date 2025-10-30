using WeatherCheck.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuration for OpenWeather
builder.Services.AddHttpClient("OpenWeather", client =>
{
    client.BaseAddress = new Uri("https://api.openweathermap.org/");
});

// RequestCounter is registered as singleton so it persists across requests
// and can provide simple request counting for diagnostics/simulation.
builder.Services.AddSingleton<RequestCounter>();

// OpenWeatherService depends on IHttpClientFactory and should be scoped-per-request.
builder.Services.AddScoped<IOpenWeatherService, OpenWeatherService>();

// MVC controllers
builder.Services.AddControllers();

// Swagger/OpenAPI for API exploration and development-time docs
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Enable swagger UI in development only
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
