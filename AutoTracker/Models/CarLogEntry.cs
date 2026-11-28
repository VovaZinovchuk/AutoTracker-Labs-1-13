
using System.ComponentModel.DataAnnotations;

namespace AutoTracker.Models;

public class CarLogEntry
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву запису")]
    [StringLength(200, ErrorMessage = "Назва не може перевищувати 200 символів")]
    public string Title { get; set; } = string.Empty;
    public string TitleSearch { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть дату запису")]
    public DateOnly? EntryDate { get; set; }

    [Range(0, int.MaxValue,
        ErrorMessage = "Пробіг не може бути від'ємним")]
    public int? Odometer { get; set; }

    [Range(0, int.MaxValue,
        ErrorMessage = "Попередній пробіг не може бути від'ємним")]
    public int? PreviousOdometer { get; set; }

    [Range(typeof(decimal), "0", "100000",
        ErrorMessage = "Кількість пального має бути від 0 до 100000 літрів")]
    public decimal? FuelLiters { get; set; }

    [Range(typeof(decimal), "0", "10000000",
        ErrorMessage = "Вартість має бути від 0 до 10000000 грн")]
    public decimal? TotalCost { get; set; }

    public FuelType? FuelType { get; set; }

    public int? CarCategoryId { get; set; }
    public CarCategory? CarCategory { get; set; }

    public int? VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

}

public enum FuelType
{
    Gasoline,
    Diesel,
    Gas,
    Electric
}
