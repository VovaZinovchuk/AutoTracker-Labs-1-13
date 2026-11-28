
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using AutoTracker.Data;
using AutoTracker.Components;
using AutoTracker.Api;
using AutoTracker.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Підключення Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Підключення SQLite
builder.Services.AddDbContextFactory<AutoTrackerContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("Default"));
});
// Підключення QuickGrid
builder.Services.AddQuickGridEntityFrameworkAdapter();

// Підключення OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();
var factory = app.Services
    .GetRequiredService<IDbContextFactory<AutoTrackerContext>>();

await using (var db = await factory.CreateDbContextAsync())
{
    await db.Database.MigrateAsync();
}

// Налаштування середовища
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Документація API
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Створення групи API
var api = app.MapGroup("/api");

// 1. Отримання всіх записів журналу
api.MapGet("/carlogentries",
    async Task<Ok<List<CarLogEntryDto>>>
    (IDbContextFactory<AutoTrackerContext> factory) =>
    {
        await using var db =
            await factory.CreateDbContextAsync();

        var data = await db.CarLogEntries
            .AsNoTracking()
            .Select(x => new CarLogEntryDto(
                x.Id,
                x.Title,
                x.Vehicle != null
                    ? x.Vehicle.Name : null,
                x.CarCategory != null
                    ? x.CarCategory.Name : null,
                x.EntryDate,
                x.TotalCost
            ))
            .ToListAsync();

        return TypedResults.Ok(data);
    });

// 2. Отримання одного запису за ID
api.MapGet("/carlogentries/{id:int}",
    async Task<Results<Ok<CarLogEntryDto>, NotFound>>
    (int id, IDbContextFactory<AutoTrackerContext> factory) =>
    {
        await using var db =
            await factory.CreateDbContextAsync();

        var entry = await db.CarLogEntries
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new CarLogEntryDto(
                x.Id,
                x.Title,
                x.Vehicle != null
                    ? x.Vehicle.Name : null,
                x.CarCategory != null
                    ? x.CarCategory.Name : null,
                x.EntryDate,
                x.TotalCost
            ))
            .FirstOrDefaultAsync();

        return entry is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(entry);
    });

// 3. Отримання зведення витрат
api.MapGet("/summary",
    async Task<Ok<List<SummaryRow>>>
    (IDbContextFactory<AutoTrackerContext> factory) =>
    {
        await using var db =
            await factory.CreateDbContextAsync();

        var data = await SummaryCalculator
            .ByCategoryAsync(db.CarLogEntries.AsNoTracking());

        return TypedResults.Ok(data);
    });

// Підключення компонентів Blazor
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Запуск застосунку
app.Run();

