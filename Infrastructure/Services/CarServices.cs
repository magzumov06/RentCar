using System.Net;
using Dapper;
using Domain.DTOs.Cars;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Responce;

namespace Infrastructure.Services;

public class CarServices(Datacontex context ):ICarServices
{
    public Responce<string> CreateCar(CreateCarDto cars)
    {
        try
        {
            using var connect=context.GetConnection();
            const string query = @"
            insert into Cars(Model,Manufacturer,Year,PricePerDay,CreatedDate,UpdatedDate)
            values(@Model,@Manufacturer,@Year,@PricePerDay,@CreatedDate,@UpdatedDate);
";
            var effect = connect.Execute(query, new
            {
                Model = cars.Model,
                Manufacturer = cars.Manufacturer,
                Year = cars.Year,
                PricePerDay = cars.PricePerDay,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            });
            return effect>0
                ?new Responce<string>(HttpStatusCode.Created,"Car Created")
                :new Responce<string>(HttpStatusCode.BadRequest,"Car Not Created");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal server error);");
        }
    }

    public Responce<string> UpdateCar(UpdateCarDto cars)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
            update Cars set Model=@Model,Manufacturer=@Manufacturer,Year=@Year,PricePerDay=@PricePerDay,updatedDate=@updatedDate
            where id=@id;
 ";
            var effect = connect.Execute(query, new
            {
                Model = cars.Model,
                Manufacturer = cars.Manufacturer,
                Year = cars.Year,
                PricePerDay = cars.PricePerDay,
                updatedDate = DateTime.UtcNow,
                id = cars.Id
            });
            return effect>0
                ?new Responce<string>(HttpStatusCode.Created,"Car Updated")
                :new Responce<string>(HttpStatusCode.BadRequest,"Car Not Updated");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal server error);");
        }
    }

    public Responce<string> DeleteCar(int id)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
            delete from Cars where id=@Id;
";
            var effect = connect.Execute(query, new
            {
                Id = id
            });
            return effect>0
                ?new Responce<string>(HttpStatusCode.OK,"Car Deleted")
                :new Responce<string>(HttpStatusCode.BadRequest,"Car Not Deleted");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal server error);");
        }
    }

    public Responce<List<GetCarDto>> GetCars()
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
        select * from Cars
";
            var res=connect.Query<Cars>(query).ToList();
            List<GetCarDto> cars = new();
            foreach (var c in res)
            {
                var car = new GetCarDto()
                {
                    Id = c.Id,
                    Model = c.Model,
                    Manufacturer = c.Manufacturer,
                    Year = c.Year,
                    PricePerDay = c.PricePerDay,
                    UpdateDate = c.UpdateDate,
                    CreateDate = c.CreateDate
                };
                cars.Add(car);
            }

            return cars.Any()
                ?new Responce<List<GetCarDto>>(cars)
                :new Responce<List<GetCarDto>>(HttpStatusCode.NotFound,"No Cars Found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Responce<List<GetCarDto>>(HttpStatusCode.InternalServerError,"Internal server error");
        }
    }
    public Responce<GetCarDto> GetCarsById(int id)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
            select * from Cars where id=@Id;
";
            var c =connect.QueryFirst<Cars>(query, new { Id = id });
            var car = new GetCarDto()
            {
                Id = c.Id,
                Model = c.Model,
                Manufacturer = c.Manufacturer,
                Year = c.Year,
                PricePerDay = c.PricePerDay,
                UpdateDate = c.UpdateDate,
                CreateDate = c.CreateDate
            };
            return new Responce<GetCarDto>(car);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Responce<GetCarDto>(HttpStatusCode.InternalServerError,"Internal server error");
        }
    }
}