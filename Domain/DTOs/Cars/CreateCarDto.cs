using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Cars;

public class CreateCarDto
{
    [Required]
    [StringLength(10, MinimumLength = 3)]
    public required string Model { get; set; }
    public  string? Manufacturer { get; set; }
    public required int Year { get; set; }
    public  decimal PricePerDay { get; set; }
}