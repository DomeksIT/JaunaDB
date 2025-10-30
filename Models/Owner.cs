using System.ComponentModel.DataAnnotations;
namespace CarConsoleApp.Models;

public class Owner
{
    [Key]
    public int OwnerId { get; set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [Phone, MaxLength(20)]
    public string? Phone { get; set; }
    public List<Car> Cars { get; set; } = new();
}
