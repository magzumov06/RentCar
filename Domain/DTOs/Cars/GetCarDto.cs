namespace Domain.DTOs.Cars;

public class GetCarDto: UpdateCarDto
{
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
}