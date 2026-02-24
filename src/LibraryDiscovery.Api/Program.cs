using LibraryDiscovery.Application.Discovery;
using LibraryDiscovery.Application.Execution;
using LibraryDiscovery.Application.Ports;
using LibraryDiscovery.Application.Routing;
using LibraryDiscovery.Application.Scoring;
using LibraryDiscovery.Infrastructure.OpenLibrary;
using LibraryDiscovery.Infrastructure.Gemini;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Options OpenLibrary
builder.Services.AddOptions<OpenLibraryOptions>()
    .Bind(builder.Configuration.GetSection("OpenLibrary"))
    .Validate(o => !string.IsNullOrWhiteSpace(o.BaseUrl), "OpenLibrary:BaseUrl is required")
    .ValidateOnStart();

// Options Discovery
builder.Services.AddOptions<DiscoveryOptions>()
    .Bind(builder.Configuration.GetSection("Discovery"))
    .ValidateOnStart();

builder.Services.AddOptions<GeminiOptions>()
    .Bind(builder.Configuration.GetSection("Gemini"))
    .ValidateOnStart();

// HttpClient OpenLibrary
builder.Services.AddHttpClient<OpenLibraryClient>(c =>
{
    c.Timeout = TimeSpan.FromSeconds(3);
});

builder.Services.AddHttpClient<GeminiPlanner>(c =>
{
    c.Timeout = TimeSpan.FromMilliseconds(
        builder.Configuration.GetSection("Gemini").GetValue<int>("TimeoutMs", 8000));
});

builder.Services.AddScoped<IGenerativePlanner, GeminiPlanner>();

// Core DI
builder.Services.AddSingleton<IBlobParser, SimpleBlobParser>();
builder.Services.AddSingleton<IBookMatcher, SimpleBookMatcher>();

// Executors
builder.Services.AddScoped<IStepExecutor, SearchStepExecutor>();
builder.Services.AddScoped<IStepExecutor, WorkStepExecutor>();
builder.Services.AddScoped<IStepExecutor, AuthorStepExecutor>();

// Use case
builder.Services.AddScoped<IBookDiscoveryService, BookDiscoveryService>();
// Router
builder.Services.AddScoped<IDiscoveryRouter, GeminiDiscoveryRouter>();
// Port binding
builder.Services.AddScoped<IBookCatalogClient, OpenLibraryClient>();

// CORS (opcional)
builder.Services.AddCors(opt => opt.AddPolicy("dev", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseCors("dev");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();