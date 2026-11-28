
using System.ComponentModel.DataAnnotations;

namespace AutoTracker.Models;

public class Vehicle
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву автомобіля")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
