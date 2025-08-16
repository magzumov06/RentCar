using System.Net;
using Dapper;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Responce;

namespace Infrastructure.Services;

public class CarLocationServices(Datacontex context) : ICarLocationServices
{
    public Responce<string> CreateCarLocation(int CarId, int LocationId)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
        insert into CarLocations(CarId, LocationId)
        values(@CarId, @LocationId);
";
            var effect = connect.Execute(query, new
            {
                CarId = CarId,
                LocationId = LocationId
            });
            return effect>0
                ? new Responce<string>(HttpStatusCode.Created,"Car Location created")
                : new  Responce<string>(HttpStatusCode.BadRequest,"Car Location not created");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal server error);");
        }
    }

    public Responce<string> DeleteCarLocation(int CarId, int LocationId)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
            delete from CarLocations where CarId = @CarId and LocationId = @LocationId;
";
            var effect = connect.Execute(query, new
            {
                CarId = CarId,
                LocationId = LocationId
            });
            return effect>0
                ? new  Responce<string>(HttpStatusCode.NoContent,"Car Location was deleted")
                : new  Responce<string>(HttpStatusCode.BadRequest,"Car Location not deleted");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new  Responce<string>(HttpStatusCode.InternalServerError,"Internal server error);");
        }
    }

    public Responce<List<CarLocations>> GetCarLocations(int LocationId)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
        select * from CarLocations where LocationId = @LocationId;
";
            var res=connect.Query<CarLocations>(query).ToList();
            List<CarLocations> carLocations = new();
            foreach (var item in res)
            {
                var carlocation = new CarLocations()
                {
                    CarId = item.CarId,
                    LocationId = item.LocationId
                };
                carLocations.Add(carlocation);
            }
            return carLocations.Any()
                ? new Responce<List<CarLocations>>(carLocations)
                : new Responce<List<CarLocations>>(HttpStatusCode.NotFound,"Car Location not found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<List<CarLocations>>(HttpStatusCode.InternalServerError,"Internal server error");
        }
    }
}