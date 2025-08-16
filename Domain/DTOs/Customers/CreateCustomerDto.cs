using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Customers;

public class CreateCustomerDto
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public required string FullName{get;set;}
    [Phone]
    [Required]
    [StringLength(13, MinimumLength = 9)]
    public required string Phone{get;set;}
    public string Email{get;set;}
}