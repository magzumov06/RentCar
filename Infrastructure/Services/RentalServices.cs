using System.Net;
using Dapper;
using Domain.DTOs.Rentals;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Responce;

namespace Infrastructure.Services;

public class RentalServices(Datacontex context) : IRentalServices
{
    public Responce<string> CreateRental(CreateRentalDto rental)
    {
        try
        {
            using var connect = context.GetConnection();
            int days = (rental.EndDate - rental.StartDate).Days + 1;
            decimal TotalCost=rental.TotalCost*days;
            const string query = @"
            insert into Rentals(CarId,CustomerId,StartDate,EndDate,TotalCost,CreatedDate,UpdatedDate)
            values(@CarId,@CustomerId,@StartDate,@EndDate,@TotalCost,@CreatedDate,@UpdatedDate);
";
            var effect = connect.Execute(query, new
            {
                CarId = rental.CarId,
                CustomerId = rental.CustomerId,
                StartDate = rental.StartDate,
                EndDate = rental.EndDate,
                TotalCost =TotalCost,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            });
            return effect > 0
                ? new Responce<string>(HttpStatusCode.Created, "Rental Created")
                : new Responce<string>(HttpStatusCode.BadRequest, "Rental not created");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError, "Internal server error");
        }
    }

    public Responce<List<GetRentalDto>> GetRentals()
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
            select * from Rentals";
            var res = connect.Query<Rentals>(query).ToList();
            List<GetRentalDto> rentals = new();
            foreach (var r in res)
            {
                var rental = new GetRentalDto()
                {
                    CarId = r.CarId,
                    CustomerId = r.CustomerId,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    TotalCost = r.TotalCost,
                    CreateDate = r.CreateDate,
                    UpdateDate = r.UpdateDate
                };
                rentals.Add(rental);
            }

            return rentals.Any()
                ? new Responce<List<GetRentalDto>>(rentals)
                : new Responce<List<GetRentalDto>>(HttpStatusCode.NotFound, "Rental not found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<List<GetRentalDto>>(HttpStatusCode.InternalServerError, "Internal server error");
        }
    }

    public Responce<GetRentalDto> GetRentalsById(int CustomerId)
    {
        try
        {

            using var connect = context.GetConnection();
            const string query = @"
            select * from Rentals where CustomerId = @CustomerId;";
            var r = connect.QueryFirst<Rentals>(query, new { Id = CustomerId });
            var rental = new GetRentalDto
            {
                Id = r.Id,
                CarId = r.CarId,
                CustomerId = r.CustomerId,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                CreateDate = r.CreateDate,
                UpdateDate = r.UpdateDate
            };
            return new Responce<GetRentalDto>(rental);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<GetRentalDto>(HttpStatusCode.InternalServerError, "Internal server error");
        }
    }
}