using Nooklet.Components;
using Nooklet.Services;
using Nooklet.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

var apiBaseUrl =
    builder.Configuration["AnimalCrossingApi:BaseUrl"]
    ?? throw new InvalidOperationException(
        "Nookipedia API BaseUrl is missing.");

var apiKey =
    builder.Configuration["AnimalCrossingApi:ApiKey"]
    ?? throw new InvalidOperationException(
        "Nookipedia API key is missing.");

var apiVersion =
    builder.Configuration["AnimalCrossingApi:Version"]
    ?? "1.7.0";

builder.Services.AddHttpClient<CritterService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);

    client.DefaultRequestHeaders.Add(
        "X-API-KEY",
        apiKey);

    client.DefaultRequestHeaders.Add(
        "Accept-Version",
        apiVersion);
});

builder.Services.AddHttpClient<CatalogueService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);

    client.DefaultRequestHeaders.Add(
        "X-API-KEY",
        apiKey);

    client.DefaultRequestHeaders.Add(
        "Accept-Version",
        apiVersion);
});

builder.Services.AddHttpClient<DIYService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);

    client.DefaultRequestHeaders.Add(
        "X-API-KEY",
        apiKey);

    client.DefaultRequestHeaders.Add(
        "Accept-Version",
        apiVersion);
});

builder.Services.AddHttpClient<IslandLifeService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);

    client.DefaultRequestHeaders.Add(
        "X-API-KEY",
        apiKey);

    client.DefaultRequestHeaders.Add(
        "Accept-Version",
        apiVersion);
});

builder.Services.AddHttpClient<MuseumService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);

    client.DefaultRequestHeaders.Add(
        "X-API-KEY",
        apiKey);

    client.DefaultRequestHeaders.Add(
        "Accept-Version",
        apiVersion);
});

builder.Services.AddScoped<SearchService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Error",
        createScopeForErrors: true);

    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();