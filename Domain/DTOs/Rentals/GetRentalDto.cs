namespace Domain.DTOs.Rentals;

public class GetRentalDto:UpdateRentalsDto
{
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
}