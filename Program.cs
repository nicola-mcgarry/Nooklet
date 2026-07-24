using Nooklet.Components;
using Nooklet.Services;
using Nooklet.Models;
using System.Text.Json;
using Nooklet.Models.DIY;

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

app.MapGet("/dev/export-recipe-categories",
    async (DIYService diyService) =>
    {
        var recipes = await diyService.GetRecipesAsync();

        var export = recipes
            .Select(recipe => new RecipeCategoryMap
            {
                SerialId = recipe.SerialId,
                Name = recipe.Name,
                Categories = ["uncategorised"]
            })
            .OrderBy(recipe => recipe.SerialId)
            .ThenBy(recipe => recipe.Name)
            .ToList();

        var json = JsonSerializer.Serialize(
            export,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        return Results.File(
            System.Text.Encoding.UTF8.GetBytes(json),
            contentType: "application/json",
            fileDownloadName: "recipe-categories.json");
    });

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