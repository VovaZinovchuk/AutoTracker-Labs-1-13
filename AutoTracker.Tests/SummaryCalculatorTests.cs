using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using AutoTracker.Data;
using AutoTracker.Models;
using AutoTracker.Services;
using Xunit;

namespace AutoTracker.Tests;

public class SummaryCalculatorTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly AutoTrackerContext db;

    public SummaryCalculatorTests()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AutoTrackerContext>()
            .UseSqlite(connection)
            .Options;

        db = new AutoTrackerContext(options);
        db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    private CarLogEntry CreateEntry(
        string title,
        decimal cost,
        int month,
        CarCategory category)
    {
        return new CarLogEntry
        {
            Title = title,
            TitleSearch = title.ToLowerInvariant(),
            EntryDate = new DateOnly(2026, month, 1),
            TotalCost = cost,
            Odometer = 210000,
            CarCategory = category
        };
    }

    // Тест 1. Порожня база
    [Fact]
    public async Task ByCategoryForEmptySetReturnsNoRows()
    {
        var result = await SummaryCalculator
            .ByCategoryAsync(db.CarLogEntries);

        Assert.Empty(result);
    }

    // Тест 2. Однакова категорія
    [Fact]
    public async Task SameCategoryMergesIntoSingleRow()
    {
        var category = new CarCategory
        {
            Name = "Заправка"
        };

        db.CarLogEntries.AddRange(
            CreateEntry("Заправка 1", 1000m, 11, category),
            CreateEntry("Заправка 2", 1500m, 11, category)
        );

        await db.SaveChangesAsync();

        var result = await SummaryCalculator
            .ByCategoryAsync(db.CarLogEntries);

        var row = Assert.Single(result);

        Assert.Equal("Заправка", row.Name);
        Assert.Equal(2, row.Count);
        Assert.Equal(2500m, row.Total, 2);
    }

    // Тест 3. Правильність суми витрат
    [Fact]
    public async Task TotalReturnsCorrectSum()
    {
        var fuel = new CarCategory
        {
            Name = "Заправка"
        };

        var service = new CarCategory
        {
            Name = "Обслуговування"
        };

        db.CarLogEntries.AddRange(
            CreateEntry("Дизель", 1200m, 11, fuel),
            CreateEntry("Заміна масла", 2500m, 11, service),
            CreateEntry("Пальне", 800m, 11, fuel)
        );

        await db.SaveChangesAsync();

        var result = await SummaryCalculator
            .ByCategoryAsync(db.CarLogEntries);

        Assert.Equal(4500m, result.Sum(x => x.Total), 2);
        Assert.Equal(3, result.Sum(x => x.Count));
    }

    // Тест 4. Різні місяці
    [Fact]
    public async Task DifferentMonthsReturnDifferentRows()
    {
        var category = new CarCategory
        {
            Name = "Заправка"
        };

        db.CarLogEntries.AddRange(
            CreateEntry("Жовтень", 1000m, 10, category),
            CreateEntry("Листопад", 2000m, 11, category)
        );

        await db.SaveChangesAsync();

        var result = await SummaryCalculator
            .ByMonthAsync(db.CarLogEntries);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, x => x.Total == 1000m);
        Assert.Contains(result, x => x.Total == 2000m);
        Assert.All(result, x => Assert.Equal(1, x.Count));
    }

    // Тест 5. Один запис
    [Fact]
    public async Task SingleEntryReturnsOneRow()
    {
        var category = new CarCategory
        {
            Name = "Мийка"
        };

        db.CarLogEntries.Add(
            CreateEntry("Мийка автомобіля", 350m, 11, category)
        );

        await db.SaveChangesAsync();

        var result = await SummaryCalculator
            .ByCategoryAsync(db.CarLogEntries);

        var row = Assert.Single(result);

        Assert.Equal("Мийка", row.Name);
        Assert.Equal(1, row.Count);
        Assert.Equal(350m, row.Total, 2);
    }
}