using EventGrid.Simulator.Core.Delivery;
using EventGrid.Simulator.Core.Interfaces;
using EventGrid.Simulator.Core.Services;
using EventGrid.Simulator.Storage;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "EventGrid Simulator API", Version = "v1" });
});

// Add Blazor
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddMudServices();

// Add HttpClient for Blazor components to call local APIs
builder.Services.AddScoped(sp =>
{
    var navigationManager = sp.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>();
    return new HttpClient { BaseAddress = new Uri(navigationManager.BaseUri) };
});

// Configuration
var configFilePath = builder.Configuration["ConfigFilePath"] ?? "data/simulator-config.json";
var azuriteConnectionString = builder.Configuration["AzuriteConnectionString"] ?? "UseDevelopmentStorage=true";
var autoCreateQueues = builder.Configuration.GetValue<bool>("AutoCreateQueues", true);

// Register configuration store
builder.Services.AddSingleton<IConfigurationStore>(sp =>
    new FileConfigurationStore(configFilePath));

// Register queue delivery provider
builder.Services.AddSingleton<IQueueDeliveryProvider>(sp =>
    new AzuriteQueueDeliveryProvider(
        azuriteConnectionString,
        autoCreateQueues,
        sp.GetRequiredService<ILogger<AzuriteQueueDeliveryProvider>>()));

// Register core services
builder.Services.AddSingleton<SubscriptionFilter>();
builder.Services.AddSingleton<IEventHistoryStore>(sp =>
    new InMemoryEventHistoryStore(maxEvents: 1000));
builder.Services.AddScoped<IDeliveryService, DeliveryService>();
builder.Services.AddScoped<IEventRouter, EventRouter>();
builder.Services.AddScoped<IEventPublisher, EventPublisher>();

// CORS for development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseStaticFiles();
app.UseRouting();

app.MapControllers();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
