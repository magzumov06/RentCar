namespace Domain.DTOs.Location;

public class GetLocationDto:UpdateLocationDto
{
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
}