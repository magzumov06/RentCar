using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Location;

public class CreateLocationDto
{
    [Required]
    public required string City { get; set; }
    public required string Address { get; set; }
}