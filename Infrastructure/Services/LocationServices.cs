using System.Net;
using Dapper;
using Domain.DTOs.Location;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Responce;

namespace Infrastructure.Services;

public class LocationServices(Datacontex context):ILocationServices
{
    public Responce<string> CreateLocation(CreateLocationDto location)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
        insert into Locations (City,Address,CreatedDate,UpdatedDate) 
        values (@City,@Address,@CreatedDate,@UpdatedDate);
";
            var effect = connect.Execute(query, new
            {
                City = location.City,
                Address = location.Address,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            });
            return effect>0
                ?new Responce<string>(HttpStatusCode.Created,"Location created")
                :new Responce<string>(HttpStatusCode.NotFound,"Location not created");

        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
           return new Responce<string>(HttpStatusCode.InternalServerError,"Internal server error");
        }
    }

    public Responce<string> UpdateLocation(UpdateLocationDto location)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
            update Locations set  City=@City,Address=@Address,UpdatedDate=@UpdatedDate where Id=@Id;
";
            var effect = connect.Execute(query, new
            {
                City = location.City,
                Address = location.Address,
                UpdatedDate = DateTime.UtcNow ,
                Id = location.Id
            });
            return effect>0
                ?new Responce<string>(HttpStatusCode.OK,"Location updated")
                :new Responce<string>(HttpStatusCode.BadGateway,"Location not updated");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal server error");
        }
    }

    public Responce<string> DeleteLocation(int id)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
            delete from Locations where Id=@Id;";
            var effect = connect.Execute(query, new
            {
                Id = id
            });
            return effect>0
                ?new Responce<string>(HttpStatusCode.OK,"Location deleted")
                :new Responce<string>(HttpStatusCode.BadRequest,"Location not deleted");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal server error");
        }
    }

    public Responce<List<GetLocationDto>> GetLocations()
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @" 
            select * from Locations
";
            var res=connect.Query<Locations>(query).ToList();
            List<GetLocationDto> locations = new();
            foreach (var l in res)
            {
                var location = new GetLocationDto()
                {
                    Id = l.Id,
                    City = l.City,
                    Address = l.Address,
                    CreateDate = l.CreateDate,
                    UpdateDate = l.UpdateDate
                };
                locations.Add(location);
            }

            return locations.Any()
                ? new Responce<List<GetLocationDto>>(locations)
                : new Responce<List<GetLocationDto>>(HttpStatusCode.NotFound,"Location not found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<List<GetLocationDto>>(HttpStatusCode.InternalServerError,"Internal server error");
        }
    }
    

    public Responce<GetLocationDto> GetLocationsById(int id)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
            select * from Locations where Id=@Id;";
            var l = connect.QueryFirst<Locations>(query, new { Id = id });
            var location = new GetLocationDto()
            {
                Id = l.Id,
                City = l.City,
                Address = l.Address,
                CreateDate = l.CreateDate,
                UpdateDate = l.UpdateDate
            };
            return new Responce<GetLocationDto>(location);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<GetLocationDto>(HttpStatusCode.InternalServerError,"Internal server error");
        }
    }
}