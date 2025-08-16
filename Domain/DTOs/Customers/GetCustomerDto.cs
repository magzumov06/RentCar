namespace Domain.DTOs.Customers;

public class GetCustomerDto:UpdateCustomerDto
{
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }    
}