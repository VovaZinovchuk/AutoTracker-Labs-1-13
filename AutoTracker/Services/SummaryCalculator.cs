

using Microsoft.EntityFrameworkCore;
using AutoTracker.Models;

namespace AutoTracker.Services;

// Рядок статистики
public record SummaryRow(
    string Name,
    int Count,
    decimal Total
);

public static class SummaryCalculator
{
    // 1. Витрати за категоріями
    public static async Task<List<SummaryRow>> ByCategoryAsync(
        IQueryable<CarLogEntry> query)
    {
        // Групуємо за ідентифікатором категорії.
        // Для SQLite підсумовуємо через double.
        var raw = await query
            .GroupBy(x => x.CarCategoryId)
            .Select(g => new
            {
                CategoryId = g.Key,
                Count = g.Count(),
                Total = g.Sum(x => (double)(x.TotalCost ?? 0m))
            })
            .ToListAsync();

        // Отримуємо назви категорій окремим запитом.
        var categoryNames = await query
            .Select(x => new
            {
                x.CarCategoryId,
                Name = x.CarCategory != null
                    ? x.CarCategory.Name
                    : "Без категорії"
            })
            .Distinct()
            .ToListAsync();

        return raw
            .Select(g => new SummaryRow(
                categoryNames
                    .FirstOrDefault(c => c.CarCategoryId == g.CategoryId)
                    ?.Name ?? "Без категорії",
                g.Count,
                Convert.ToDecimal(g.Total)))
            .OrderByDescending(x => x.Total)
            .ToList();
    }

    // 2. Витрати за місяцями
    public static async Task<List<SummaryRow>> ByMonthAsync(
        IQueryable<CarLogEntry> query)
    {
        var raw = await query
            .Where(x => x.EntryDate.HasValue)
            .GroupBy(x => new
            {
                Year = x.EntryDate!.Value.Year,
                Month = x.EntryDate!.Value.Month
            })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                Total = g.Sum(x => (double)(x.TotalCost ?? 0m))
            })
            .ToListAsync();

        return raw
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .Select(x => new SummaryRow(
                $"{x.Month:D2}.{x.Year}",
                x.Count,
                Convert.ToDecimal(x.Total)))
            .ToList();
    }

    // 3. Загальний підсумок
    public static async Task<SummaryRow> TotalAsync(
        IQueryable<CarLogEntry> query)
    {
        int count = await query.CountAsync();

        double total = await query
            .SumAsync(x => (double)(x.TotalCost ?? 0m));

        return new SummaryRow(
            "Усього",
            count,
            Convert.ToDecimal(total)
        );
    }
}
