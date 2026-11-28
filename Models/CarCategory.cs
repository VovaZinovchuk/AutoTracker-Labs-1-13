
using System.ComponentModel.DataAnnotations;

namespace AutoTracker.Models;

public class CarCategory
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву категорії")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}


