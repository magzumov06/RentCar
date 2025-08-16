namespace Domain.Entities;

public class Rentals:BaseEntities
{
    public int CarId{get;set;}
    public int CustomerId{get;set;}
    public DateTime StartDate{get;set;}
    public DateTime EndDate{get;set;}
    public decimal TotalCost{get;set;}
}