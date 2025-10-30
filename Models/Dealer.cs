using System.ComponentModel.DataAnnotations;

namespace CarConsoleApp.Models;

public class Dealer
{
    [Key]
    public int DealerId { get; set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(200)]
    public string? Address { get; set; }
    public List<Car> Cars { get; set; } = new();
}
