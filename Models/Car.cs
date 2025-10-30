using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarConsoleApp.Models;

public class Car
{
    [Key]
    public int CarId { get; set; }
    [Required, MaxLength(50)]
    public string Brand { get; set; } = string.Empty;
    [Required, MaxLength(50)]
    public string Model { get; set; } = string.Empty;
    [Range(1886, 2100)]
    public int Year { get; set; }
    [ForeignKey(nameof(Owner))]
    public int OwnerId { get; set; }
    public Owner? Owner { get; set; }
    [ForeignKey(nameof(Dealer))]
    public int DealerId { get; set; }
    public Dealer? Dealer { get; set; }
}
